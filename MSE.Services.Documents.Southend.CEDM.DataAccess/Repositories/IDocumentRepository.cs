namespace MSE.Services.Documents.Southend.CEDM.DataAccess.Repositories
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MSB.ACPM.Document.Data.Models;

    public interface IDocumentRepository
    {
        Task<tbl_CEDM_Document> GetByIdAsync(long documentReferenceId);

        Task<IReadOnlyList<tbl_CEDM_Document>> GetByHospitalNumberAsync(string hospitalNumber);

        Task<long> InsertAsync(tbl_CEDM_Document document);

        Task<bool> UpdateAsync(tbl_CEDM_Document document);
    }
}
