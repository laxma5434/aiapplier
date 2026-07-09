using AIJobCopilot.Application.Commands.Auth;
using AIJobCopilot.Application.Interfaces;
using AIJobCopilot.Domain.Entities;
using AIJobCopilot.Domain.Exceptions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Xunit;

namespace AIJobCopilot.Tests.Application.Commands.Auth;

public sealed class RegisterCommandHandlerTests : IDisposable
{
    private readonly IAppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IEmailService _emailService;
    private readonly RegisterCommandHandler _handler;
    private readonly DbContextOptions<TestDbContext> _options;
    private readonly TestDbContext _testDb;

    public RegisterCommandHandlerTests()
    {
        _options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _testDb = new TestDbContext(_options);
        _dbContext = _testDb;

        _passwordHasher = Substitute.For<IPasswordHasher>();
        _passwordHasher.Hash(Arg.Any<string>()).Returns("hashed_password");

        _tokenGenerator = Substitute.For<ITokenGenerator>();
        _tokenGenerator.GenerateEmailVerificationToken().Returns("test-verification-token");

        _emailService = Substitute.For<IEmailService>();

        _handler = new RegisterCommandHandler(_dbContext, _passwordHasher, _tokenGenerator, _emailService);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesUserAndSendsVerificationEmail()
    {
        var command = new RegisterCommand("test@example.com", "Password1!", "John Doe");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.UserId.Should().NotBeEmpty();
        result.Message.Should().Contain("Registration successful");

        var user = await _testDb.Users.FirstOrDefaultAsync(u => u.Email == "test@example.com");
        user.Should().NotBeNull();
        user!.FullName.Should().Be("John Doe");
        user.EmailVerified.Should().BeFalse();
        user.PasswordHash.Should().Be("hashed_password");

        _passwordHasher.Received(1).Hash("Password1!");
        _tokenGenerator.Received(1).GenerateEmailVerificationToken();
        await _emailService.Received(1).SendVerificationEmailAsync(
            "test@example.com", "John Doe", "test-verification-token", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ThrowsBusinessRuleException()
    {
        // Seed existing user
        _testDb.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Email = "existing@example.com",
            FullName = "Existing User",
            PasswordHash = "hash",
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        });
        await _testDb.SaveChangesAsync();

        var command = new RegisterCommand("existing@example.com", "Password1!", "Another User");

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*already exists*");
    }

    [Fact]
    public async Task Handle_ValidCommand_StoresVerificationTokenWith24HourExpiry()
    {
        var command = new RegisterCommand("new@example.com", "Password1!", "New User");

        await _handler.Handle(command, CancellationToken.None);

        var token = await _testDb.EmailVerificationTokens.FirstOrDefaultAsync();
        token.Should().NotBeNull();
        token!.ExpiresAt.Should().BeCloseTo(DateTimeOffset.UtcNow.AddHours(24), TimeSpan.FromSeconds(5));
        token.UsedAt.Should().BeNull();
        token.TokenHash.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Handle_ValidCommand_NormalizesEmail()
    {
        var command = new RegisterCommand("  Test@Example.COM  ", "Password1!", "User");

        await _handler.Handle(command, CancellationToken.None);

        var user = await _testDb.Users.FirstOrDefaultAsync();
        user!.Email.Should().Be("test@example.com");
    }

    public void Dispose()
    {
        _testDb.Dispose();
    }
}

/// <summary>
/// In-memory DbContext that implements IAppDbContext for testing.
/// Only models the entities needed for auth-related tests.
/// </summary>
public class TestDbContext : DbContext, IAppDbContext
{
    public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<EmailVerificationToken> EmailVerificationTokens => Set<EmailVerificationToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.HasMany(u => u.EmailVerificationTokens).WithOne(t => t.User).HasForeignKey(t => t.UserId);
            e.HasMany(u => u.RefreshTokens).WithOne(t => t.User).HasForeignKey(t => t.UserId);
            // Ignore navigation properties that pull in complex types (Vector/Pgvector)
            e.Ignore(u => u.Resumes);
            e.Ignore(u => u.Applications);
            e.Ignore(u => u.CoverLetters);
            e.Ignore(u => u.InterviewSessions);
            e.Ignore(u => u.Notifications);
            e.Ignore(u => u.ActivityLogs);
            e.Ignore(u => u.Settings);
            e.Ignore(u => u.UserSkills);
            e.Ignore(u => u.BookmarkedJobs);
            e.Ignore(u => u.PasswordResetTokens);
        });

        modelBuilder.Entity<EmailVerificationToken>(e =>
        {
            e.HasKey(t => t.Id);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.HasKey(t => t.Id);
        });

        modelBuilder.Entity<PasswordResetToken>(e =>
        {
            e.HasKey(t => t.Id);
        });
    }
}
