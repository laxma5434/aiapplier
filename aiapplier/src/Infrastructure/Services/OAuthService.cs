using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AIJobCopilot.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AIJobCopilot.Infrastructure.Services;

/// <summary>
/// Implements OAuth token validation for Google and GitHub providers.
/// </summary>
public sealed class OAuthService : IOAuthService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OAuthService> _logger;

    public OAuthService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<OAuthService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<OAuthUserInfo> ValidateGoogleTokenAsync(string idToken, CancellationToken ct)
    {
        // Validate Google ID token using Google's tokeninfo endpoint
        var response = await _httpClient.GetAsync(
            $"https://oauth2.googleapis.com/tokeninfo?id_token={Uri.EscapeDataString(idToken)}", ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Google token validation failed with status {StatusCode}", response.StatusCode);
            throw new UnauthorizedAccessException("Invalid Google ID token.");
        }

        var payload = await response.Content.ReadFromJsonAsync<GoogleTokenPayload>(ct)
            ?? throw new UnauthorizedAccessException("Failed to parse Google token response.");

        // Verify the audience matches our client ID
        var expectedClientId = _configuration["OAuth:Google:ClientId"];
        if (!string.IsNullOrEmpty(expectedClientId) && payload.Aud != expectedClientId)
        {
            _logger.LogWarning("Google token audience mismatch. Expected: {Expected}, Got: {Got}",
                expectedClientId, payload.Aud);
            throw new UnauthorizedAccessException("Invalid Google ID token audience.");
        }

        if (string.IsNullOrWhiteSpace(payload.Email))
        {
            throw new UnauthorizedAccessException("Google token does not contain an email address.");
        }

        return new OAuthUserInfo(
            Email: payload.Email,
            FullName: payload.Name ?? payload.Email,
            AvatarUrl: payload.Picture,
            ProviderId: payload.Sub);
    }

    public async Task<OAuthUserInfo> ValidateGitHubCodeAsync(string code, CancellationToken ct)
    {
        // Exchange authorization code for access token
        var clientId = _configuration["OAuth:GitHub:ClientId"]
            ?? throw new InvalidOperationException("GitHub OAuth ClientId is not configured.");
        var clientSecret = _configuration["OAuth:GitHub:ClientSecret"]
            ?? throw new InvalidOperationException("GitHub OAuth ClientSecret is not configured.");

        var tokenRequest = new Dictionary<string, string>
        {
            ["client_id"] = clientId,
            ["client_secret"] = clientSecret,
            ["code"] = code
        };

        var tokenRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://github.com/login/oauth/access_token")
        {
            Content = new FormUrlEncodedContent(tokenRequest)
        };
        tokenRequestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var tokenResponse = await _httpClient.SendAsync(tokenRequestMessage, ct);
        if (!tokenResponse.IsSuccessStatusCode)
        {
            _logger.LogWarning("GitHub token exchange failed with status {StatusCode}", tokenResponse.StatusCode);
            throw new UnauthorizedAccessException("Failed to exchange GitHub authorization code.");
        }

        var tokenResult = await tokenResponse.Content.ReadFromJsonAsync<GitHubTokenResponse>(ct)
            ?? throw new UnauthorizedAccessException("Failed to parse GitHub token response.");

        if (string.IsNullOrWhiteSpace(tokenResult.AccessToken))
        {
            _logger.LogWarning("GitHub token exchange returned no access token. Error: {Error}", tokenResult.Error);
            throw new UnauthorizedAccessException("GitHub authorization code is invalid or expired.");
        }

        // Get user profile from GitHub API
        var userRequest = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user");
        userRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenResult.AccessToken);
        userRequest.Headers.UserAgent.Add(new ProductInfoHeaderValue("AIJobCopilot", "1.0"));

        var userResponse = await _httpClient.SendAsync(userRequest, ct);
        if (!userResponse.IsSuccessStatusCode)
        {
            _logger.LogWarning("GitHub user API failed with status {StatusCode}", userResponse.StatusCode);
            throw new UnauthorizedAccessException("Failed to retrieve GitHub user profile.");
        }

        var githubUser = await userResponse.Content.ReadFromJsonAsync<GitHubUserResponse>(ct)
            ?? throw new UnauthorizedAccessException("Failed to parse GitHub user response.");

        // If email is not public, fetch from emails endpoint
        var email = githubUser.Email;
        if (string.IsNullOrWhiteSpace(email))
        {
            email = await GetPrimaryGitHubEmailAsync(tokenResult.AccessToken, ct);
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new UnauthorizedAccessException("Unable to retrieve email from GitHub. Please ensure your email is public or grant email scope.");
        }

        return new OAuthUserInfo(
            Email: email,
            FullName: githubUser.Name ?? githubUser.Login,
            AvatarUrl: githubUser.AvatarUrl,
            ProviderId: githubUser.Id.ToString());
    }

    private async Task<string?> GetPrimaryGitHubEmailAsync(string accessToken, CancellationToken ct)
    {
        var emailRequest = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user/emails");
        emailRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        emailRequest.Headers.UserAgent.Add(new ProductInfoHeaderValue("AIJobCopilot", "1.0"));

        var emailResponse = await _httpClient.SendAsync(emailRequest, ct);
        if (!emailResponse.IsSuccessStatusCode)
        {
            return null;
        }

        var emails = await emailResponse.Content.ReadFromJsonAsync<List<GitHubEmailResponse>>(ct);
        return emails?.FirstOrDefault(e => e.Primary && e.Verified)?.Email
            ?? emails?.FirstOrDefault(e => e.Verified)?.Email;
    }

    // DTOs for deserialization

    private sealed class GoogleTokenPayload
    {
        [JsonPropertyName("sub")]
        public string Sub { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("picture")]
        public string? Picture { get; set; }

        [JsonPropertyName("aud")]
        public string? Aud { get; set; }
    }

    private sealed class GitHubTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }

        [JsonPropertyName("token_type")]
        public string? TokenType { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }

        [JsonPropertyName("error_description")]
        public string? ErrorDescription { get; set; }
    }

    private sealed class GitHubUserResponse
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("login")]
        public string Login { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("avatar_url")]
        public string? AvatarUrl { get; set; }
    }

    private sealed class GitHubEmailResponse
    {
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("primary")]
        public bool Primary { get; set; }

        [JsonPropertyName("verified")]
        public bool Verified { get; set; }
    }
}
