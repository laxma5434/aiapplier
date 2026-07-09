using AIJobCopilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIJobCopilot.Application.Interfaces;

/// <summary>
/// Abstraction for the application database context.
/// Allows command handlers in the Application layer to access entities
/// without a direct dependency on the Infrastructure layer.
/// </summary>
public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<EmailVerificationToken> EmailVerificationTokens { get; }
    DbSet<PasswordResetToken> PasswordResetTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
