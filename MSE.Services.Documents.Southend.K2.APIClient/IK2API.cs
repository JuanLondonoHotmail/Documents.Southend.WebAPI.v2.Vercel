using MSE.Services.Documents.Southend.Common.Model;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.K2.APIClient
{
    public interface IK2API
    {
        List<Document> DocumentsByPatientUnitNumber(string unitNumber);

        List<Document> DocumentsByStaffId(string staffId);

        DocumentData GetDocumentByReference(string reference);
    }
}
