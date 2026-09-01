using CustomTaskFlow.Api.Authorization;
using CustomTaskFlow.Api.Enums;

namespace CustomTaskFlow.Api.Services
{
    public class PermissionProvider : IPermissionProvider
    {
        
        public IEnumerable<string> GetPermissions(UserRole role)
        {
            if(role == UserRole.Admin)
            {
                return new[] 
                {
                 Permissions.UsersRead,
                 Permissions.UsersUpdate,
                 Permissions.UsersDelete,
                };
            }
            return Array.Empty<string>();

        }
    }
}
