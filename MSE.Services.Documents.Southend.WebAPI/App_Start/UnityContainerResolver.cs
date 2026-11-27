using Microsoft.Practices.Unity;
using MSE.Services.Documents.Southend.IOC;

namespace MSE.Services.Documents.Southend.WebAPI
{
    public class UnityContainerResolver : IOCResolver
    {
        public IUnityContainer Resolve()
        {
            return UnityConfig.GetConfiguredContainer();
        }
    }
}