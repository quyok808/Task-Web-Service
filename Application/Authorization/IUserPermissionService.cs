namespace Application.Authorization
{
    public interface IUserPermissionService
    {
        Task<bool> HasPermissionAsync(Guid userId, string permission);
    }
}
