using SocialNetwork.Application.Abstractions;
using SocialNetwork.Application.Common.Exceptions;
using SocialNetwork.Domain.Users;

namespace SocialNetwork.Application.Users;

internal sealed class UserService(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    TimeProvider timeProvider) : IUserService
{
    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var all = await users.GetAllAsync(cancellationToken);
        return all.Select(UserResponse.From).ToList();
    }

    public async Task<UserResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await GetRequiredAsync(id, cancellationToken);
        return UserResponse.From(user);
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        await EnsureUniqueAsync(request.Username, request.Email, null, cancellationToken);

        var user = User.Create(
            request.Username,
            request.AccountName,
            request.Email,
            passwordHasher.Hash(request.Password),
            request.DateOfBirth,
            request.Gender,
            Now);

        users.Add(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return UserResponse.From(user);
    }

    public async Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await GetRequiredAsync(id, cancellationToken);
        await EnsureUniqueAsync(request.Username, request.Email, id, cancellationToken);

        user.UpdateProfile(
            request.Username,
            request.AccountName,
            request.Email,
            request.DateOfBirth,
            request.Gender,
            request.IsActive,
            Now);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return UserResponse.From(user);
    }

    public async Task ChangePasswordAsync(Guid id, ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await GetRequiredAsync(id, cancellationToken);

        user.ChangePassword(passwordHasher.Hash(request.NewPassword), Now);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await GetRequiredAsync(id, cancellationToken);

        users.Remove(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private DateTime Now => timeProvider.GetUtcNow().UtcDateTime;

    private async Task<User> GetRequiredAsync(Guid id, CancellationToken cancellationToken) =>
        await users.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException(nameof(User), id);

    private async Task EnsureUniqueAsync(string username, string email, Guid? exceptId, CancellationToken cancellationToken)
    {
        if (await users.IsUsernameTakenAsync(username.Trim(), exceptId, cancellationToken))
            throw new ConflictException($"Username '{username.Trim()}' is already taken.");

        if (await users.IsEmailTakenAsync(email.Trim().ToLowerInvariant(), exceptId, cancellationToken))
            throw new ConflictException($"Email '{email.Trim()}' is already registered.");
    }
}
