using CustomTaskFlow.Api.Enums;
using CustomTaskFlow.Api.Models;

namespace CustomTaskFlow.Api.Services
{
    public interface IPermissionProvider
    {
        IEnumerable<string> GetPermissions(UserRole role);
    }
}
