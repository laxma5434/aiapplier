using System.Text.Json.Serialization;

namespace AIJobCopilot.WebAPI.Models;

/// <summary>
/// Standard error response returned by the API.
/// </summary>
public sealed class ErrorResponse
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("error")]
    public string Error { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("details")]
    public object[]? Details { get; set; }
}
