using Microsoft.AspNetCore.Authorization;

namespace API.Authorization.Attributes
{
    public class PermissionAttribute : AuthorizeAttribute
    {
        public PermissionAttribute(string permission)
        {
            Policy = permission;
        }
    }
}

//Dùng [Permission("users.delete")]
