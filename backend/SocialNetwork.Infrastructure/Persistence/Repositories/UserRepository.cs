using Microsoft.EntityFrameworkCore;
using SocialNetwork.Application.Abstractions;
using SocialNetwork.Domain.Users;

namespace SocialNetwork.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(SocialNetworkDbContext context) : IUserRepository
{
    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Users
            .AsNoTracking()
            .OrderBy(u => u.Username)
            .ToListAsync(cancellationToken);

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<bool> IsUsernameTakenAsync(string username, Guid? exceptId, CancellationToken cancellationToken) =>
        context.Users.AnyAsync(u => u.Username == username && u.Id != exceptId, cancellationToken);

    public Task<bool> IsEmailTakenAsync(string email, Guid? exceptId, CancellationToken cancellationToken) =>
        context.Users.AnyAsync(u => u.Email == email && u.Id != exceptId, cancellationToken);

    public void Add(User user) => context.Users.Add(user);

    public void Remove(User user) => context.Users.Remove(user);
}
