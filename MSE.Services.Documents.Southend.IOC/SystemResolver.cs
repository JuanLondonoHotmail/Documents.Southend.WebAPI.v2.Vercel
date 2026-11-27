using MSE.Services.Documents.Southend.Security;

namespace MSE.Services.Documents.Southend.IOC
{
    /// <summary>
    /// Resolves the system (.i.e Hospital) the user is currently connected from.
    /// </summary>
    public class SystemResolver : ISystemResolver
    {
        private readonly ICurrentUserResolver _currentUserResolver;

        public SystemResolver(ICurrentUserResolver currentUserResolver)
        {
            _currentUserResolver = currentUserResolver;
        }

        public string GetSystemName()
        {
            return "CED";
        }
    }
}
