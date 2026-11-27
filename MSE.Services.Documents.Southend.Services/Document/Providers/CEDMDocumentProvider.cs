using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSE.Services.Documents.Southend.CEDM.Repository;
using MSE.Services.Documents.Southend.CEDPortal.Repository;
using MSE.Services.Documents.Southend.Common.Model;
using MSE.Services.Documents.Southend.Converters;
using MSE.Services.Documents.Southend.Security;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MSE.Services.Documents.Southend.Services.Document.Providers
{
    public class CEDMDocumentProvider : IDocumentProvider<Common.Model.Document>, IDisposable
    {
        private readonly DocumentRepositoryCED _cedDocRepo;
        private readonly DocumentRepositoryCEDM _docRepo;
        private readonly ILogging<ILog> _logger;
        private readonly ICurrentUserResolver _currentUserResolver;
        public CEDMDocumentProvider(
            IDocumentConverterAPI documentConverter, 
            ILogging<ILog> logger, 
            ICurrentUserResolver currentUserResolver)
        {
            _cedDocRepo = new DocumentRepositoryCED();
            _docRepo = new DocumentRepositoryCEDM(documentConverter);
            _currentUserResolver = currentUserResolver;
            _logger = logger;
        }
        public DocumentData GetDocumentByIdentifier(string identifier)
        {
            int id = int.Parse(identifier.ToUpper().Replace("CEDM_", ""));

            return _docRepo.GetDocumentById(id, 0);
        }

        /// <summary>
        /// Gets a list of documents by patient
        /// </summary>
        /// <param name="patient"></param>
        /// <returns></returns>
        public List<Common.Model.Document> GetDocumentsByPatient(MSB.Common.Model.Patient patient)
        {
            var cedmDocuments = _docRepo.SearchByUnitNumber(patient.PatientUnitNumber).ToList();

            foreach (string unitNumber in patient.OtherUnitNumbers)
            {
                var otherCedmDocuments = _docRepo.SearchByUnitNumber(unitNumber).ToList();

                cedmDocuments.AddRange(otherCedmDocuments);
            }


            List<Common.Model.Document> documents = new List<Common.Model.Document>();


            var specialityAlias = _cedDocRepo.SpecialityAlias();
            var staffAlias = _cedDocRepo.StaffAlias();
            var recordTypeAlias = _cedDocRepo.RecordTypeApplication();

            foreach (var document in cedmDocuments)
            {
                var speciality = "Unknown";
                var recordType = "Unknown";
                var recordTypeId = 0;
                var staffName = "Unknown";

                try
                {
                    if (document.Speciality_Clinic != null)
                    {
                        if (specialityAlias.Any(s => s.SpecialtyAliasTypeID == 6 && s.SpecialtyAliasValue.ToLower().Trim() == document.Speciality_Clinic.PadLeft(2, '0').ToLower().Trim()))
                            speciality = specialityAlias.Where(s => s.SpecialtyAliasTypeID == 6 && s.SpecialtyAliasValue.ToLower().Trim() == document.Speciality_Clinic.PadLeft(2, '0').ToLower().Trim()).FirstOrDefault().tblSpecialty.Name;
                    }

                    if (recordTypeAlias.Any(r => r.ApplicationTypeValue == document.DocumentType))
                    {
                        var type = recordTypeAlias.Where(r => r.ApplicationTypeValue == document.DocumentType).FirstOrDefault();
                        recordType = type.tblRecordType.RecordTypeName;
                        recordTypeId = type.tblRecordType.RecordTypeID;
                    }

                    if (staffAlias.Any(s => s.StaffAliasTypeID == 2 && s.StaffAliasValue.Trim().ToLower() == document.SeniorCons_WinID.Trim().ToLower()))
                        staffName = staffAlias.Where(s => s.StaffAliasTypeID == 2 && s.StaffAliasValue.Trim().ToLower() == document.SeniorCons_WinID.Trim().ToLower()).FirstOrDefault().tblStaff.ShortName;
                }
                catch (Exception ex)
                {
                    _logger.WriteLog("CEDM Document Provider - Error", ex.Message, _currentUserResolver.CurrentUser().Username, LogType.ERROR);
                }

                documents.Add(new Common.Model.Document()
                    {
                        Id = document.DocumentReferenceID.ToString(),
                        Patient_NHS_Number = patient.NHSNumber,
                        RecordDate = document.ClinicDate,
                        RecordType = recordType,
                        RecordTypeId = recordTypeId,
                        Speciality = speciality,
                        StaffName = staffName,
                        Unit_Number = patient.PatientUnitNumber
                    });

            }

            return documents;
        }

        public void Dispose()
        {
            _docRepo.Dispose();
        }

    }
}
