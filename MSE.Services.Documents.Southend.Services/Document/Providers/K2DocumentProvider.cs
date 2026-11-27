using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSE.Services.Documents.Southend.Common.Model;
using MSE.Services.Documents.Southend.EForms.K2.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MSE.Services.Documents.Southend.Services.Document.Providers
{
    public class K2DocumentProvider : IDocumentProvider<Common.Model.Document>, IDisposable
    {
        private readonly ILogging<ILog> _logger;

        private readonly IEFormsRepository<Common.Model.Document> _eFormsRepository;

        public K2DocumentProvider(ILogging<ILog> logger, IEFormsRepository<Common.Model.Document> eFormsRepository)
        {
            _logger = logger;
            _eFormsRepository = eFormsRepository;
        }

        public DocumentData GetDocumentByIdentifier(string identifier)
        {
            return _eFormsRepository.GetDocumentById(identifier);
        }

        public List<Common.Model.Document> GetDocumentsByPatient(MSB.Common.Model.Patient patient)
        {
            var documents = _eFormsRepository.GetDocumentsByPatient(patient);

            return documents.ToList();
        }

        public void Dispose()
        {

        }
    }
}
