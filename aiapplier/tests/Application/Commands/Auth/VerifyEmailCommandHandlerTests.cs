using System.Security.Cryptography;
using System.Text;
using AIJobCopilot.Application.Commands.Auth;
using AIJobCopilot.Domain.Entities;
using AIJobCopilot.Domain.Exceptions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AIJobCopilot.Tests.Application.Commands.Auth;

public sealed class VerifyEmailCommandHandlerTests : IDisposable
{
    private readonly TestDbContext _testDb;
    private readonly VerifyEmailCommandHandler _handler;

    public VerifyEmailCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _testDb = new TestDbContext(options);
        _handler = new VerifyEmailCommandHandler(_testDb);
    }

    [Fact]
    public async Task Handle_ValidToken_ActivatesUserAccount()
    {
        var rawToken = "valid-test-token";
        var tokenHash = HashToken(rawToken);
        var user = SeedUserWithToken(tokenHash, DateTimeOffset.UtcNow.AddHours(24));
        await _testDb.SaveChangesAsync();

        var result = await _handler.Handle(new VerifyEmailCommand(rawToken), CancellationToken.None);

        result.Success.Should().BeTrue();
        result.Message.Should().Contain("verified successfully");

        var updatedUser = await _testDb.Users.FindAsync(user.Id);
        updatedUser!.EmailVerified.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ExpiredToken_ThrowsBusinessRuleException()
    {
        var rawToken = "expired-token";
        var tokenHash = HashToken(rawToken);
        SeedUserWithToken(tokenHash, DateTimeOffset.UtcNow.AddHours(-1));
        await _testDb.SaveChangesAsync();

        var act = async () => await _handler.Handle(new VerifyEmailCommand(rawToken), CancellationToken.None);

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*expired*");
    }

    [Fact]
    public async Task Handle_AlreadyUsedToken_ThrowsBusinessRuleException()
    {
        var rawToken = "used-token";
        var tokenHash = HashToken(rawToken);
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            FullName = "User",
            EmailVerified = true,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        _testDb.Users.Add(user);

        _testDb.EmailVerificationTokens.Add(new EmailVerificationToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = tokenHash,
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(23),
            UsedAt = DateTimeOffset.UtcNow.AddMinutes(-10),
            CreatedAt = DateTimeOffset.UtcNow.AddHours(-1)
        });
        await _testDb.SaveChangesAsync();

        var act = async () => await _handler.Handle(new VerifyEmailCommand(rawToken), CancellationToken.None);

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*already been used*");
    }

    [Fact]
    public async Task Handle_InvalidToken_ThrowsBusinessRuleException()
    {
        var act = async () => await _handler.Handle(new VerifyEmailCommand("nonexistent-token"), CancellationToken.None);

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*Invalid*");
    }

    [Fact]
    public async Task Handle_ValidToken_MarksTokenAsUsed()
    {
        var rawToken = "mark-used-token";
        var tokenHash = HashToken(rawToken);
        SeedUserWithToken(tokenHash, DateTimeOffset.UtcNow.AddHours(12));
        await _testDb.SaveChangesAsync();

        await _handler.Handle(new VerifyEmailCommand(rawToken), CancellationToken.None);

        var token = await _testDb.EmailVerificationTokens.FirstAsync();
        token.UsedAt.Should().NotBeNull();
        token.UsedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }

    private User SeedUserWithToken(string tokenHash, DateTimeOffset expiresAt)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "verify@example.com",
            FullName = "Verify User",
            EmailVerified = false,
            PasswordHash = "some_hash",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        _testDb.Users.Add(user);

        _testDb.EmailVerificationTokens.Add(new EmailVerificationToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
            CreatedAt = DateTimeOffset.UtcNow.AddHours(-1)
        });

        return user;
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }

    public void Dispose()
    {
        _testDb.Dispose();
    }
}
