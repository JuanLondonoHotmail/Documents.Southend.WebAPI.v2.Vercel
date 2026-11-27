using System.Security.Principal;
using System.Web;

namespace MSE.Services.Documents.Southend.Security
{
    /// <summary>
    /// Resolves the current logged in user.
    /// </summary>
    public class HttpCurrentUserResolver : ICurrentUserResolver
    {
        /// <summary>
        /// Get current logged in user.
        /// </summary>
        /// <returns>Current User</returns>
        public LogUserPrincipal CurrentUser()
        {
            if (HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated && HttpContext.Current.User is LogUserPrincipal)
            {
                return (LogUserPrincipal)HttpContext.Current.User;
            }
            else
            {
                return new LogUserPrincipal("UnknownUser", 0, new string[] { }, false, false, "", "", "", "DemoSystem");
            }
        }
    }
}
