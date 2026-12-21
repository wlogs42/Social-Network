using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Abstractions;

public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken);
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<User?> GetByLoginAsync(string login, CancellationToken cancellationToken);
    Task<bool> IsUsernameTakenAsync(string username, Guid? exceptId, CancellationToken cancellationToken);
    Task<bool> IsEmailTakenAsync(string email, Guid? exceptId, CancellationToken cancellationToken);
    Task<bool> HasValidSessionAsync(Guid id, Guid securityStamp, CancellationToken cancellationToken);
    void Add(User user);
    void Remove(User user);
}
