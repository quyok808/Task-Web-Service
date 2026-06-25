using Domain.Users;

namespace Domain.Auth
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken);
        Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
        Task AddUserAsync(User user, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
