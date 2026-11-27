using MSE.Services.Documents.Southend.Common.Model;
using System;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.Services.Document
{
    public interface IDocumentService
    {
        List<Common.Model.Document> GetDocumentsForPatient(MSB.Common.Model.Patient patient);

        DocumentData GetDocumentById(string id);
    }
}
