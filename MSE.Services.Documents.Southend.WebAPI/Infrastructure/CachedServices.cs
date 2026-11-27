using System;
using System.Collections.Generic;
using Microsoft.Extensions.Caching.Memory;
using MSB.Common.Model;
using MSE.Services.Documents.Southend.CEDPortal.Models;
using MSE.Services.Documents.Southend.Services;
using MSE.Services.Documents.Southend.Services.ReportIT;

namespace MSE.Services.Documents.Southend.WebAPI.Infrastructure;

internal sealed class CachedPatientService : IPatientService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    private readonly IPatientService _inner;
    private readonly IMemoryCache _cache;

    public CachedPatientService(IPatientService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public List<Patient> GetPatientByIdentifier(string identifier)
    {
        var key = $"patient:{identifier.Trim().ToUpperInvariant()}";
        return _cache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            return _inner.GetPatientByIdentifier(identifier);
        }) ?? new List<Patient>();
    }
}

internal sealed class CachedDocumentReportingService : IDocumentReportingService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    private readonly IDocumentReportingService _inner;
    private readonly IMemoryCache _cache;

    public CachedDocumentReportingService(IDocumentReportingService inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public List<ReportedDocument> GetReportedDocumentsForPatient(string patientUnitNumber)
    {
        var key = $"reported-documents:{patientUnitNumber.Trim().ToUpperInvariant()}";
        return _cache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            return _inner.GetReportedDocumentsForPatient(patientUnitNumber);
        }) ?? new List<ReportedDocument>();
    }
}
