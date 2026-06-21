using Application.Authorization;
using Infrastructure.Persistence;

namespace Infrastructure.Authorization
{
    public class UserPermissionService
        : IUserPermissionService
    {
        private readonly AppDbContext _dbContext;

        public UserPermissionService(
            AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<bool> HasPermissionAsync(Guid userId, string permission)
        {
            throw new NotImplementedException();
        }

        // TODO: Implement the HasPermissionAsync method to check if a user has a specific permission.
        //public async Task<bool> HasPermissionAsync(
        //    Guid userId,
        //    string permission)
        //{
        //    return await _dbContext.UserRoles
        //        .Where(x => x.UserId == userId)
        //        .SelectMany(x => x.Role.RolePermissions)
        //        .AnyAsync(x =>
        //            x.Permission.Code == permission);
        //}
    }
}
