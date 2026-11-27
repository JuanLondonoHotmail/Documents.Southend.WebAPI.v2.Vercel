using MSB.Common.Model;
using MSB.Common.Model.EForms;
using MSE.Services.Documents.Southend.Common.Model;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.EForms.K2.Repository
{
    public interface IEFormsRepository<D> where D : Document
    {
        DocumentData GetDocumentById(string id);

        ICollection<D> GetDocumentsByPatient(Patient patient);

        ICollection<EForm> GetEForms();

        ICollection<EForm> GetEForms(int[] recordTypes = null, int[] specialities = null);
    }
}
