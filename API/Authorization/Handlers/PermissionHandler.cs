using API.Authorization.Requirements;
using Application.Authorization;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace API.Authorization.Handlers
{
    public class PermissionHandler
    : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IUserPermissionService _permissionService;

        public PermissionHandler(
            IUserPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            var userId = context.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId is null)
            {
                return;
            }

            var hasPermission =
                await _permissionService.HasPermissionAsync(
                    Guid.Parse(userId),
                    requirement.Permission);

            if (hasPermission)
            {
                context.Succeed(requirement);
            }
        }
    }
}
