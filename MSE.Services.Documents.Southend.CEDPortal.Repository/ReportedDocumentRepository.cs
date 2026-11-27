using MSE.Services.Documents.Southend.CEDPortal.Data;
using MSE.Services.Documents.Southend.CEDPortal.Models;
using System.Data.Entity;

namespace MSE.Services.Documents.Southend.CEDPortal.Repository
{
    /// <summary>
    /// Data access to reported document data
    /// </summary>
    public class ReportedDocumentRepository : Generic.GenericRepository<CEDContext, ReportedDocument>
    {
        public ReportedDocumentRepository() : base()
        {
        }

        public ReportedDocumentRepository(DbContext context) : base(context)
        {
        }
    }
}
