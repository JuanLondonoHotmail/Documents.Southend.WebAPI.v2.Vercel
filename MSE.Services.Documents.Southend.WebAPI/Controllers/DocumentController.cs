using MSB.ACP.Portal.Data.Models;
using MSE.Services.Documents.Southend.Services.Document;
using MSE.Services.Documents.Southend.Services.ReportIT;
using MSE.Services.Documents.Southend.Services;
using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSE.Services.Documents.Southend.WebAPI.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using MSE.Services.Documents.Southend.Converters;
using MSB.Services.Documents.API.Contracts;
using System.Web.Http;
using System.Net.Http;
using System.Net;
using MSE.Services.Documents.Southend.Common.Model;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace MSE.Services.Documents.Southend.WebAPI.Controllers
{
    [NoCaching]
    [RoutePrefix("api/document")]
    public class DocumentController : BaseApiController
    {
        protected readonly IPatientService _patientService;
        protected readonly IDocumentService _documentService;
        protected readonly ISystemRecordTypeService _systemRecordTypeService;
        private readonly IDocumentConverterAPI _documentConverter;
        private readonly IDocumentReportingService _documentReportingService;
        private const int _CEDAPPLICATIONID = 2;


        public DocumentController(
            IPatientService patientService,
            IDocumentService documentService,
            ISystemRecordTypeService systemRecordTypeService,
            ILogging<ILog> logger,
            IDocumentConverterAPI documentConverter,
            IDocumentReportingService documentReportingService)
        {
            _patientService = patientService;
            _documentService = documentService;
            _systemRecordTypeService = systemRecordTypeService;
            _documentConverter = documentConverter;
            _documentReportingService = documentReportingService;
        }

        private void recordTypeFinder(List<int> recTypes, ref List<int> filteredList, List<usp_seltblRecordType> portalRecords)
        {
            var staticRecTypes = recTypes;

            var recordTypes = portalRecords.Where(r => recTypes.Contains(r.RecordTypeID)).Select(r => r.RecordTypeID).ToList();
            foreach (var r in recordTypes)
            {
                if (!filteredList.Contains(r))
                    filteredList.Add(r);
            }

            var children = portalRecords.Where(r => recordTypes.Contains(r.ParentID.Value)).Select(r => r.RecordTypeID).ToList();

            if (children.Count > 0)
                recordTypeFinder(children, ref filteredList, portalRecords);
        }

        /// <summary>
        /// Gets all documents for a patient
        /// </summary>
        /// <param name="unitNumber"></param>
        /// <param name="types"></param>
        /// <param name="start"></param>
        /// <param name="length"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        [NoCaching]
        [HttpGet()]
        [Route("list/{unitNumber}")]
        public HttpResponseMessage GetList(
            [Required]string unitNumber,
            string types = null,
            int start = 0,
            int length = 10,
            string search = null)
        {
            HttpResponseMessage httpResponse = null;

            try
            {
                List<Document> documents = new List<Document>();

                var patients = _patientService.GetPatientByIdentifier(unitNumber);

                if (patients.Count > 0)
                {
                    documents.AddRange(_documentService.GetDocumentsForPatient(patients[0]));
                }

                var recordsTotal = documents.Count();

                if (!string.IsNullOrEmpty(types) && documents?.Count() > 0)
                {
                    var portalRecordTypes = _systemRecordTypeService.GetRecordTypes(_CEDAPPLICATIONID, false).Select(r => new usp_seltblRecordType() { RecordTypeID = r.RecordTypeID, ParentID = r.ParentID.HasValue ? r.ParentID.Value : 0 }).ToList();
                    List<int> _recordTypes = types.Split(',').Select(t => int.Parse(t)).ToList();

                    List<int> _finalRecordTypes = new List<int>();

                    recordTypeFinder(_recordTypes, ref _finalRecordTypes, portalRecordTypes);

                    documents = documents.Where(d => _finalRecordTypes.Contains(d.RecordTypeId)).ToList();
                }

                if (!string.IsNullOrEmpty(search) && documents?.Count() > 0)
                {
                    search = search?.ToLower();

                    documents = documents.Where(d => d.Speciality != null)
                                         .Where(d => d.Speciality.ToLower().Contains(search)
                                                  || d.RecordType.ToLower().Contains(search)
                                                  || (!string.IsNullOrEmpty(d.StaffName) && d.StaffName.ToLower().Contains(search)))
                                         .ToList();
                }

                var recordsFiltered = documents.Count();

                var filteredDocuments = documents.OrderByDescending(r => r.RecordDate).Skip(start).Take(length).ToList();

                var filteredResults = filteredDocuments.Select(d => new DocumentMetaData()
                {
                    Id = d.Id,
                    Speciality = d.Speciality,
                    StaffName = d.StaffName,
                    RecordDateTime = (d.RecordDate.HasValue) ? d.RecordDate.Value : DateTime.Now,
                    RecordType = d.RecordType
                }).ToList();

                if (filteredResults?.Count > 0)
                {
                    CheckForReportedDocuments(unitNumber, ref filteredResults);
                }

                var contract = new DocumentList()
                {
                    recordsTotal = recordsTotal,
                    recordsFiltered = recordsFiltered,
                    data = filteredResults.ConvertAll(d => (IDocumentMetaData)d)
                };

                //if (response == null || response.data.Count == 0)
                //    httpResponse = Request.CreateResponse(HttpStatusCode.NotFound);
                //else
                httpResponse = Request.CreateResponse(HttpStatusCode.OK, contract);
            }
            catch (Exception ex)
            {
                HttpResponseMessage msg = GenerateErrorResponse(ex);

                throw new HttpResponseException(msg);
            }

            return httpResponse;
        }

        private void CheckForReportedDocuments(
            string patientUnitNumber,
            ref List<DocumentMetaData> documents)
        {
            var reportedDocuments = _documentReportingService.GetReportedDocumentsForPatient(patientUnitNumber).Select(r => new { id = r.DocumentProvider + "_" + r.DocumentId + "_" + r.PatientUnitNumber, Reason = r.ReasonForReporting }).ToList();

            foreach (var doc in documents)
            {
                if (reportedDocuments.Any(r => r.id == doc.Id))
                {
                    doc.DocumentReported = true;
                    doc.DocumentReportedReason = reportedDocuments.Where(r => r.id == doc.Id).FirstOrDefault().Reason;
                }
            }
        }

        [HttpGet()]
        [Route("{id}")]
        public HttpResponseMessage GetDocumentById(string id)
        {
            HttpResponseMessage httpResponse = null;

            try
            {
                var documentData = _documentService.GetDocumentById(id);

                var data = Convert.FromBase64String(documentData.fileData);

                if (!documentData.fileExtension.ToUpper().Contains("PDF"))
                {
                    var output = _documentConverter.DocumentToPDF(data, documentData.fileExtension);

                    if (output.Key)
                    {
                        data = output.Value;

                        documentData.fileName = Path.ChangeExtension(documentData.fileName, ".pdf");
                        documentData.fileExtension = "PDF";
                    }
                }

                var contract = new DocumentFileData()
                {
                    fileExtension = documentData.fileExtension,
                    fileName = documentData.fileName,
                    fileDeleted = documentData.fileDeleted,
                    fileData = data
                };

                httpResponse = Request.CreateResponse(HttpStatusCode.OK, contract);
            }
            catch (Exception ex)
            {
                HttpResponseMessage msg = GenerateErrorResponse(ex);

                throw new HttpResponseException(msg);
            }

            return httpResponse;
        }
    }
}