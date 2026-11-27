using MSE.Services.Documents.Southend.CEDPortal.Models;
using MSE.Services.Documents.Southend.CEDPortal.Repository;
using MSE.Services.Documents.Southend.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace MSE.Services.Documents.Southend.Services.ReportIT
{
    public class CEDDocumentReportingService : IDocumentReportingService
    {
        private readonly ICurrentUserResolver _userResolver;
        private readonly ReportedDocumentRepository _reportedDocRepo;

        public CEDDocumentReportingService(
            ICurrentUserResolver userResolver)
        {
            _reportedDocRepo = new ReportedDocumentRepository();
            _userResolver = userResolver;
        }
        
        public List<ReportedDocument> GetReportedDocumentsForPatient(string patientUnitNumber)
        {
            return _reportedDocRepo.FindBy(r => 
                    r.PatientUnitNumber == patientUnitNumber && 
                    r.Active == true
                ).ToList();
        }
    }
}
