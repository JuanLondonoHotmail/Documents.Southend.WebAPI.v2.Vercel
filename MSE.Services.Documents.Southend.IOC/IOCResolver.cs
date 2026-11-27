using Microsoft.Practices.Unity;

namespace MSE.Services.Documents.Southend.IOC
{
    /// <summary>
    /// Resolve the current IOC Container
    /// </summary>
    public interface IOCResolver
    {
        IUnityContainer Resolve();
    }
}
