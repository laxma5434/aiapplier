using AIJobCopilot.Application.Commands.Auth;
using AIJobCopilot.Application.Interfaces;
using AIJobCopilot.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Xunit;

namespace AIJobCopilot.Tests.Application.Commands.Auth;

public sealed class AccountLockoutTests : IDisposable
{
    private readonly TestDbContext _testDb;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly LoginCommandHandler _handler;

    public AccountLockoutTests()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _testDb = new TestDbContext(options);

        _passwordHasher = Substitute.For<IPasswordHasher>();
        _passwordHasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(false);

        _tokenService = Substitute.For<IJwtTokenService>();
        _emailService = Substitute.For<IEmailService>();

        _handler = new LoginCommandHandler(_testDb, _passwordHasher, _tokenService, _emailService);
    }

    private User CreateTestUser() => new()
    {
        Id = Guid.NewGuid(),
        Email = "user@example.com",
        FullName = "Test User",
        PasswordHash = "hashed_password",
        EmailVerified = true,
        FailedLoginAttempts = 0,
        LastFailedLoginAt = null,
        LockoutEnd = null,
        CreatedAt = DateTimeOffset.UtcNow,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    [Fact]
    public async Task FiveFailedAttemptsWithin10Minutes_TriggersLockout()
    {
        // Arrange: user has 4 failed attempts within the sliding window
        var user = CreateTestUser();
        user.FailedLoginAttempts = 4;
        user.LastFailedLoginAt = DateTimeOffset.UtcNow.AddMinutes(-5); // 5 min ago, within window
        _testDb.Users.Add(user);
        await _testDb.SaveChangesAsync();

        var command = new LoginCommand { Email = "user@example.com", Password = "wrong_password" };

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*locked*");

        var updatedUser = await _testDb.Users.FirstAsync(u => u.Id == user.Id);
        updatedUser.FailedLoginAttempts.Should().Be(5);
        updatedUser.LockoutEnd.Should().NotBeNull();
        updatedUser.LockoutEnd.Should().BeCloseTo(DateTimeOffset.UtcNow.AddMinutes(15), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task FailuresOlderThan10Minutes_ResetsWindow()
    {
        // Arrange: user had 4 failed attempts, but last one was 11 min ago (outside window)
        var user = CreateTestUser();
        user.FailedLoginAttempts = 4;
        user.LastFailedLoginAt = DateTimeOffset.UtcNow.AddMinutes(-11); // Outside the 10-min window
        _testDb.Users.Add(user);
        await _testDb.SaveChangesAsync();

        var command = new LoginCommand { Email = "user@example.com", Password = "wrong_password" };

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert — should NOT lock out since window resets
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*Invalid email or password*");

        var updatedUser = await _testDb.Users.FirstAsync(u => u.Id == user.Id);
        updatedUser.FailedLoginAttempts.Should().Be(1); // Reset to 1 (current attempt)
        updatedUser.LockoutEnd.Should().BeNull();
    }

    [Fact]
    public async Task LockoutTriggered_SendsNotificationEmail()
    {
        // Arrange: user at 4 failed attempts within window
        var user = CreateTestUser();
        user.FailedLoginAttempts = 4;
        user.LastFailedLoginAt = DateTimeOffset.UtcNow.AddMinutes(-2);
        _testDb.Users.Add(user);
        await _testDb.SaveChangesAsync();

        var command = new LoginCommand { Email = "user@example.com", Password = "wrong_password" };

        // Act
        try
        {
            await _handler.Handle(command, CancellationToken.None);
        }
        catch (UnauthorizedAccessException)
        {
            // Expected
        }

        // Assert
        await _emailService.Received(1).SendLockoutNotificationEmailAsync(
            "user@example.com", "Test User", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoginDuringLockoutPeriod_FailsEvenWithCorrectPassword()
    {
        // Arrange: user is currently locked out
        _passwordHasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(true);

        var user = CreateTestUser();
        user.FailedLoginAttempts = 5;
        user.LockoutEnd = DateTimeOffset.UtcNow.AddMinutes(10); // Locked for 10 more minutes
        _testDb.Users.Add(user);
        await _testDb.SaveChangesAsync();

        var command = new LoginCommand { Email = "user@example.com", Password = "correct_password" };

        // Act
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*locked*");
    }

    public void Dispose()
    {
        _testDb.Dispose();
    }
}
