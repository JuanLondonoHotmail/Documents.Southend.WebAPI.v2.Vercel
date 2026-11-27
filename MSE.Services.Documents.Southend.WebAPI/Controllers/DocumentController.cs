using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MSB.ACP.Portal.Data.Models;
using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSB.Services.Documents.API.Contracts;
using MSE.Services.Documents.Southend.Common.Model;
using MSE.Services.Documents.Southend.Converters;
using MSE.Services.Documents.Southend.Services;
using MSE.Services.Documents.Southend.Services.Document;
using MSE.Services.Documents.Southend.Services.ReportIT;
using MSE.Services.Documents.Southend.WebAPI.Attributes;

namespace MSE.Services.Documents.Southend.WebAPI.Controllers;

[ApiController]
[Route("api/document")]
[NoCaching]
public sealed class DocumentController : BaseApiController
{
    private const int CedApplicationId = 2;
    private readonly IPatientService _patientService;
    private readonly IDocumentService _documentService;
    private readonly ISystemRecordTypeService _systemRecordTypeService;
    private readonly IDocumentConverterAPI _documentConverter;
    private readonly IDocumentReportingService _documentReportingService;

    public DocumentController(
        IPatientService patientService,
        IDocumentService documentService,
        ISystemRecordTypeService systemRecordTypeService,
        ILogging<ILog> logger,
        IDocumentConverterAPI documentConverter,
        IDocumentReportingService documentReportingService)
        : base(logger)
    {
        _patientService = patientService;
        _documentService = documentService;
        _systemRecordTypeService = systemRecordTypeService;
        _documentConverter = documentConverter;
        _documentReportingService = documentReportingService;
    }

    [HttpGet("list/{unitNumber}")]
    [ProducesResponseType(typeof(DocumentList), 200)]
    public IActionResult GetList(
        [FromRoute, Required] string unitNumber,
        [FromQuery] string types = null,
        [FromQuery] int start = 0,
        [FromQuery] int length = 10,
        [FromQuery] string search = null)
    {
        try
        {
            var documents = new List<Document>();
            var patients = _patientService.GetPatientByIdentifier(unitNumber);
            if (patients.Count > 0)
                documents.AddRange(_documentService.GetDocumentsForPatient(patients[0]));

            var recordsTotal = documents.Count;
            if (!string.IsNullOrEmpty(types) && documents.Count > 0)
            {
                var portalRecordTypes = _systemRecordTypeService
                    .GetRecordTypes(CedApplicationId, false)
                    .Select(record => new usp_seltblRecordType
                    {
                        RecordTypeID = record.RecordTypeID,
                        ParentID = record.ParentID ?? 0
                    })
                    .ToList();

                if (!types.Split(',', StringSplitOptions.RemoveEmptyEntries).All(value => int.TryParse(value, out _)))
                    return BadRequest("The types query parameter must contain comma-separated integers.");

                var requestedRecordTypes = types.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList();
                var filteredRecordTypes = new List<int>();
                AddRecordTypesAndChildren(requestedRecordTypes, filteredRecordTypes, portalRecordTypes);
                documents = documents.Where(document => filteredRecordTypes.Contains(document.RecordTypeId)).ToList();
            }

            if (!string.IsNullOrEmpty(search) && documents.Count > 0)
            {
                var term = search.Trim();
                documents = documents
                    .Where(document => document.Speciality != null)
                    .Where(document => document.Speciality.Contains(term, StringComparison.OrdinalIgnoreCase)
                        || (document.RecordType?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)
                        || (document.StaffName?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();
            }

            var recordsFiltered = documents.Count;
            var filteredResults = documents
                .OrderByDescending(document => document.RecordDate)
                .Skip(Math.Max(start, 0))
                .Take(Math.Clamp(length, 0, 500))
                .Select(document => new DocumentMetaData
                {
                    Id = document.Id,
                    Speciality = document.Speciality,
                    StaffName = document.StaffName,
                    RecordDateTime = document.RecordDate ?? DateTime.Now,
                    RecordType = document.RecordType
                })
                .ToList();

            if (filteredResults.Count > 0)
                MarkReportedDocuments(unitNumber, filteredResults);

            var result = new DocumentList
            {
                recordsTotal = recordsTotal,
                recordsFiltered = recordsFiltered,
                data = filteredResults.ConvertAll(document => (IDocumentMetaData)document)
            };

            return Ok(result);
        }
        catch (Exception exception)
        {
            return CreateErrorResponse(exception);
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DocumentFileData), 200)]
    public IActionResult GetDocumentById([FromRoute, Required] string id)
    {
        try
        {
            var documentData = _documentService.GetDocumentById(id);
            var data = Convert.FromBase64String(documentData.fileData);

            if (!string.Equals(documentData.fileExtension, "PDF", StringComparison.OrdinalIgnoreCase))
            {
                var converted = _documentConverter.DocumentToPDF(data, documentData.fileExtension);
                if (converted.Key)
                {
                    data = converted.Value;
                    documentData.fileName = Path.ChangeExtension(documentData.fileName, ".pdf");
                    documentData.fileExtension = "PDF";
                }
            }

            return Ok(new DocumentFileData
            {
                fileExtension = documentData.fileExtension,
                fileName = documentData.fileName,
                fileDeleted = documentData.fileDeleted,
                fileData = data
            });
        }
        catch (Exception exception)
        {
            return CreateErrorResponse(exception);
        }
    }

    private static void AddRecordTypesAndChildren(
        IReadOnlyCollection<int> requestedTypes,
        ICollection<int> result,
        IReadOnlyCollection<usp_seltblRecordType> portalRecordTypes)
    {
        var matchedTypes = portalRecordTypes
            .Where(record => requestedTypes.Contains(record.RecordTypeID))
            .Select(record => record.RecordTypeID)
            .ToList();

        foreach (var recordType in matchedTypes)
        {
            if (!result.Contains(recordType))
                result.Add(recordType);
        }

        var childTypes = portalRecordTypes
            .Where(record => record.ParentID.HasValue && matchedTypes.Contains(record.ParentID.Value))
            .Select(record => record.RecordTypeID)
            .ToList();

        if (childTypes.Count > 0)
            AddRecordTypesAndChildren(childTypes, result, portalRecordTypes);
    }

    private void MarkReportedDocuments(string patientUnitNumber, List<DocumentMetaData> documents)
    {
        var reports = _documentReportingService.GetReportedDocumentsForPatient(patientUnitNumber)
            .Select(report => new
            {
                Id = $"{report.DocumentProvider}_{report.DocumentId}_{report.PatientUnitNumber}",
                report.ReasonForReporting
            })
            .ToDictionary(report => report.Id, report => report.ReasonForReporting);

        foreach (var document in documents)
        {
            if (reports.TryGetValue(document.Id, out var reason))
            {
                document.DocumentReported = true;
                document.DocumentReportedReason = reason;
            }
        }
    }
}
