using MSB.Common.Model;
using MSB.Common.Model.EForms;
using MSB.EForms.K2.Data;
using MSE.Services.Documents.Southend.Common.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MSE.Services.Documents.Southend.EForms.K2.Repository
{
    public class K2EFormRepository : IEFormsRepository<Document>
    {
        private readonly K2EFormsContext _context;
        public K2EFormRepository()
        {
            _context = new K2EFormsContext();
        }

        public DocumentData GetDocumentById(string id)
        {
            int Id = int.Parse(id);

            var pdfData = _context.Gen_PDF.AsNoTracking().Where(pdf => pdf.ID == Id).SingleOrDefault();

            var pdfByteArray = File.ReadAllBytes(pdfData.FilePath + "\\" + pdfData.FileName);

            return new DocumentData()
            {
                fileData = Convert.ToBase64String(pdfByteArray),
                fileExtension = "PDF",
                fileName = pdfData.FileName
            };

        }

        public DocumentData GetEFormById(string id)
        {
            return _context.CEDFormViews.AsNoTracking().Where(d => d.PatientRequestID.ToString() == id).Select(d => new DocumentData()
            {
                fileData = d.SpecificFormURL,
                fileExtension = "EForm",
                fileName = d.DisplayFormName,
                fileDeleted = false // Had to hardcode as there is no deleted flag.
            }).FirstOrDefault();

        }

        public ICollection<Document> GetDocumentsByPatient(Patient patient)
        {
            var documents = _context.Gen_PDF.AsNoTracking().Where(pdf => (pdf.UnitNumber == patient.PatientUnitNumber || patient.OtherUnitNumbers.Contains(pdf.UnitNumber) ) && pdf.Deleted == false);

            return documents.Select(d => new Document() {
                Id = d.ID.ToString(),
                Patient_NHS_Number = patient.NHSNumber,
                Unit_Number = patient.PatientUnitNumber,
                RecordDate = d.DateTimeCreated,
                RecordTypeId =  d.CEDRecTypeID.HasValue ? d.CEDRecTypeID.Value : 0,
                SpecialityId = d.CEDSpecID.HasValue ? d.CEDSpecID.Value : 0,
                RecordType = "",
                StaffName = d.CreatedByDisplayName
            }).ToList();
        }

        public ICollection<Document> GetUnCompletedFormsByPatient(Patient patient)
        {
            List<Document> documents = _context.CEDFormViews.AsNoTracking().Where(d => (d.UnitNumber == patient.PatientUnitNumber || patient.OtherUnitNumbers.Contains(d.UnitNumber)) && d.RequestStatusID == 2).Select(d => new Document()
            {
                Id = d.PatientRequestID.ToString(),
                Patient_NHS_Number = patient.NHSNumber,
                Unit_Number = patient.PatientUnitNumber,
                StaffName = d.CreatedByDisplayName,
                RecordDate = d.RequestDateTime,
                Speciality = d.CEDSpecName,
                RecordType = d.DisplayFormName,
                RecordTypeId = 0
            }).ToList();

            return documents;
        }

        public ICollection<Document> GetRequestedFormsByPatient(Patient patient)
        {
            List<Document> documents = _context.CEDFormViews.AsNoTracking().Where(d => (d.UnitNumber == patient.PatientUnitNumber || patient.OtherUnitNumbers.Contains(d.UnitNumber)) && d.RequestStageID == 1 &&  d.RequestStatusID < 3).Select(d => new Document()
            {
                Id = d.PatientRequestID.ToString(),
                Patient_NHS_Number = patient.NHSNumber,
                Unit_Number = patient.PatientUnitNumber,
                StaffName = d.CreatedByDisplayName,
                RecordDate = d.RequestDateTime,
                Speciality = d.CEDSpecName,
                RecordType = d.DisplayFormName,
                RecordTypeId = 0
            }).ToList();

            return documents;
        }



        public ICollection<EForm> GetEForms()
        {
            var items = new List<EForm>();

            var forms = _context.Form_Basic.AsNoTracking().Where(f => f.Active == true && f.FormURL != null).ToList();

            foreach (var form in forms)
            {
                items.Add(new EForm() { URL = form.FormURL, Name = form.DisplayFormName });
            }

            return items;
        }

        public ICollection<EForm> GetEForms(int[] recordTypes = null, int[] specialities = null)
        {
            var items = new List<EForm>();

            List<int> RecordTypes = new List<int>();
            List<int> SpecTypes = new List<int>();

            if (recordTypes != null)
            {
                RecordTypes.AddRange(recordTypes);
            }

            if (specialities != null)
            {
                SpecTypes.AddRange(specialities);
            }

            var forms = _context.Form_Basic.AsNoTracking().Where(f => f.Active == true && f.FormURL != null 
            && (f.CEDReqTypeID.HasValue && RecordTypes.Contains(f.CEDReqTypeID.Value))
             && (f.CEDSpecID.HasValue && SpecTypes.Contains(f.CEDSpecID.Value))
            ).ToList();

            foreach (var form in forms)
            {
                items.Add(new EForm() { URL = form.FormURL, Name = form.DisplayFormName });
            }

            return items;
        }

    }
}
