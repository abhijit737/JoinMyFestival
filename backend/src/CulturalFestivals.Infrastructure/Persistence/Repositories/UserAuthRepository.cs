using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CulturalFestivals.Infrastructure.Persistence.Repositories;

public sealed class UserAuthRepository(ApplicationDbContext context) : IUserAuthRepository
{
    public async Task<User?> GetByEmailWithRoleAsync(string email, CancellationToken cancellationToken = default)
        => await context.Users
            .Include(u => u.Role)
            .Include(u => u.HostProfile)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task<User?> GetByIdWithProfilesAsync(Guid userId, CancellationToken cancellationToken = default)
        => await context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .Include(u => u.HostProfile)
            .Include(u => u.VisitorProfile)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task<RefreshToken?> GetRefreshTokenWithUserAsync(string tokenHash, CancellationToken cancellationToken = default)
        => await context.RefreshTokens
            .Include(t => t.User)
                .ThenInclude(u => u.Role)
            .Include(t => t.User)
                .ThenInclude(u => u.HostProfile)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    public async Task RevokeAllActiveRefreshTokensAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var activeTokens = await context.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        foreach (var token in activeTokens)
        {
            token.RevokedAt = now;
        }
    }
}
