using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSE.Services.Documents.Southend.CEDPortal.Repository;
using MSE.Services.Documents.Southend.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MSE.Services.Documents.Southend.Services.Document.Providers
{
    public class CEDDocumentProvider : IDocumentProvider<Common.Model.Document>, IDisposable
    {
        private readonly DocumentRepositoryCED _docRepo;

        public CEDDocumentProvider(ILogging<ILog> logger)
        {
            _docRepo = new DocumentRepositoryCED();
        }

        public List<Common.Model.Document> GetDocumentsByPatient(MSB.Common.Model.Patient patient)
        {
            var documents = _docRepo.SearchByUnitNumber(patient.PatientUnitNumber).Select(r => new Common.Model.Document()
            {
                Id = r.RecordID.ToString(),
                Patient_NHS_Number = patient.NHSNumber,
                RecordDate = r.RecordDate,
                RecordType = r.tblRecordType.RecordTypeName,
                RecordTypeId = r.tblRecordType.RecordTypeID,
                Speciality = r.tblSpecialty.Name,
                StaffName = r.tblStaff.ShortName,
                Unit_Number = patient.PatientUnitNumber,
            }).ToList();


            foreach (string unitNumber in patient.OtherUnitNumbers)
            {
                var otherDocuments = _docRepo.SearchByUnitNumber(unitNumber).Select(r => new Common.Model.Document()
                {
                    Id = r.RecordID.ToString(),
                    Patient_NHS_Number = patient.NHSNumber,
                    RecordDate = r.RecordDate,
                    RecordType = r.tblRecordType.RecordTypeName,
                    RecordTypeId = r.tblRecordType.RecordTypeID,
                    Speciality = r.tblSpecialty.Name,
                    StaffName = r.tblStaff.ShortName,
                    Unit_Number = patient.PatientUnitNumber
                }).ToList();

                documents.AddRange(otherDocuments);
            }

            return documents;
        }

        public DocumentData GetDocumentByIdentifier(string identifier)
        {
            int id = int.Parse(identifier.ToUpper().Replace("CED_", ""));

            return _docRepo.GetDocumentById(id, 0);
        }

        public void Dispose()
        {
            _docRepo.Dispose();
        }
    }
}
