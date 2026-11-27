using MSE.Services.Documents.Southend.Common.Model;
using System;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.Services.Document.Providers
{
    public interface IDocumentProvider<T> : IDisposable where T : Common.Model.Document
    {
        List<T> GetDocumentsByPatient(MSB.Common.Model.Patient patient);

        DocumentData GetDocumentByIdentifier(string identifier);
    }
}
