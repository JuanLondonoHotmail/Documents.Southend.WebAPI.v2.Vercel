using MSE.Services.Documents.Southend.CEDPortal.Data;
using MSE.Services.Documents.Southend.CEDPortal.Models;

namespace MSE.Services.Documents.Southend.CEDPortal.Repository
{
    /// <summary>
    /// Data Access to Document Providers
    /// </summary>
    public class ProviderRepository : Generic.GenericRepository<CEDContext, ServiceProvider>
    {

        public ProviderRepository() : base()
        {
        }

        public ProviderRepository(CEDContext context) : base(context)
        {
        }
    }
}
