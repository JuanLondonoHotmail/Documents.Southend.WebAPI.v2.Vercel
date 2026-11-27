using MSE.Services.Documents.Southend.CEDPortal.Models;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.Services.ReportIT
{
    public interface IDocumentReportingService
    {
        List<ReportedDocument> GetReportedDocumentsForPatient(string patientUnitNumber);
    }
}
