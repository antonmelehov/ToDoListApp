using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace TodoListApp.WebApi.Data;

internal sealed class UsersLookupDbContext : DbContext, IUserAccountLookup
{
    private static readonly UpperInvariantLookupNormalizer EmailNormalizer = new();

    public UsersLookupDbContext(DbContextOptions<UsersLookupDbContext> options)
        : base(options)
    {
    }

    public async Task<string?> FindUniqueUserIdByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var normalizedEmail = EmailNormalizer.NormalizeEmail(email.Trim());

        var matchingIds = await this.Set<UserAccountRow>()
            .AsNoTracking()
            .Where(user => user.NormalizedEmail == normalizedEmail)
            .Select(user => user.Id)
            .Take(2)
            .ToListAsync(cancellationToken);

        return matchingIds.Count == 1 ? matchingIds[0] : null;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        _ = modelBuilder.Entity<UserAccountRow>(entity =>
        {
            _ = entity.ToTable(
                "AspNetUsers",
                table => table.ExcludeFromMigrations());

            _ = entity.HasKey(user => user.Id);
            _ = entity.Property(user => user.Id).HasMaxLength(450);
            _ = entity.Property(user => user.NormalizedEmail).HasMaxLength(256);
        });
    }

    private sealed class UserAccountRow
    {
        public string Id { get; set; } = string.Empty;

        public string? NormalizedEmail { get; set; }
    }
}
