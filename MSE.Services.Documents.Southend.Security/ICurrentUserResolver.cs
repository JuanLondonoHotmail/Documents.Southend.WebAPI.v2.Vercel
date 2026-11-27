using System.Security.Principal;

namespace MSE.Services.Documents.Southend.Security
{
    public interface ICurrentUserResolver
    {
        LogUserPrincipal CurrentUser();
    }
}
