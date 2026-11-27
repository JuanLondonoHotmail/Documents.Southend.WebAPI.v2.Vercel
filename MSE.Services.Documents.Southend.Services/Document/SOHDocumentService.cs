using MSE.Services.Documents.Southend.CEDPortal.Models;
using MSE.Services.Documents.Southend.Services.Document.Providers;
using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSE.Services.Documents.Southend.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using MSB.ACP.Portal.Data.Models;
using MSE.Services.Documents.Southend.IOC;
using MSE.Services.Documents.Southend.Common.Model;

namespace MSE.Services.Documents.Southend.Services.Document
{
    public class SOHDocumentService : IDocumentService, IDisposable
    {
        private readonly ICurrentUserResolver _currentUserResolver;
        private readonly ILogging<ILog> _logger;
        private readonly IPortalServiceProvidersService _providerService;

        private readonly ISpecialityTypeService _specialityService;
        private readonly ISystemRecordTypeService _recordTypeService;

        private ServiceProviderLocatorAdapter _container { get; set; }

        private readonly string _systemName;

        private List<usp_seltblRecordType> _recordTypes { get; set; }
        private List<usp_seltblRecordType> RecordTypes { get { return _recordTypes != null ? _recordTypes : _recordTypes = _recordTypeService.GetRecordTypes(1,false).ToList(); } }

        private List<tblSpecialty> _specialityTypes { get; set; }
        private List<tblSpecialty> SpecialityTypes { get { return _specialityTypes != null ? _specialityTypes : _specialityTypes = _specialityService.GetSpecialities().ToList(); } }


        public SOHDocumentService(
            ICurrentUserResolver userResolver, ILogging<ILog> logger, 
            IPortalServiceProvidersService systemProviderService, 
            ISystemResolver systemResolver, 
            IOCResolver containerResolver, 
            ISystemRecordTypeService recordTypeService, 
            ISpecialityTypeService specialityService)
        {
            _currentUserResolver = userResolver;
            _logger = logger;

            _providerService = systemProviderService;

            _specialityService = specialityService;
            _recordTypeService = recordTypeService;

            _systemName = systemResolver.GetSystemName();
            _container = new ServiceProviderLocatorAdapter(containerResolver.Resolve());

        }

        /// <summary>
        /// Returns a list of documents for a given patient
        /// </summary>
        /// <param name="patient"></param>
        /// <returns></returns>
        public List<Common.Model.Document> GetDocumentsForPatient(MSB.Common.Model.Patient patient)
        {
            var providers = _providerService.GetAll();

            var specialites = _specialityService.GetSpecialities();

            var recordTypes = _recordTypeService.GetRecordTypes(1,false);

            List<Common.Model.Document> documents = new List<Common.Model.Document>();

            List<string> _providers =  new List<string>() { "CED","CEDM","K2" };

            if (providers.Any(p => p.Name == "CED Document Provider" && p.Status == false))
                _providers.Remove("CED");

            if (providers.Any(p => p.Name == "K2 Document Provider" && p.Status == false))
                _providers.Remove("K2");

            if (providers.Any(p => p.Name == "CEDM Document Provider" && p.Status == false))
                _providers.Remove("CEDM");

            foreach (var _provider in _providers)
            {
                try
                {

                    var providerDocuments = _container.GetInstance<IDocumentProvider<Common.Model.Document>>(_provider).GetDocumentsByPatient(patient);

                    foreach (var document in providerDocuments)
                    {
                        document.Id = _provider + "_" + document.Id + "_" + patient.PatientUnitNumber;

                        if (string.IsNullOrEmpty(document.RecordType))
                        {
                            if (RecordTypes.Any(r => r.RecordTypeID == document.RecordTypeId))
                            {
                                document.RecordType = RecordTypes.Where(r => r.RecordTypeID == document.RecordTypeId).FirstOrDefault().RecordTypeName;
                            } else
                            {
                                document.RecordType = "Unknown";
                            }
                     
                        }

                        if (string.IsNullOrEmpty(document.Speciality))
                        {
                            if (SpecialityTypes.Any(s => s.SpecialtyID == document.SpecialityId))
                            {
                                document.Speciality = SpecialityTypes.Where(s => s.SpecialtyID == document.SpecialityId).FirstOrDefault().Name;
                            }
                            else
                            {
                                document.Speciality = "Unknown";
                            }
                        }
                    }


                    documents.AddRange(providerDocuments);
                }
                catch (Exception ex)
                {
                    _logger.WriteLog("Document Service - Failed to retrieve documents", _provider + " failed to return documents " + ex.Message, _currentUserResolver.CurrentUser().Username, MSB.Common.Services.Logging.Models.LogType.FATAL);
                }
            }

            return documents;
        }

        public DocumentData GetDocumentById(string id)
        {
            string[] identifier = id.Split('_');

            var documentData = new DocumentData();

            string _providerId = identifier[0].ToUpper().Trim();

            documentData = _container.GetInstance<IDocumentProvider<Common.Model.Document>>(_providerId).GetDocumentByIdentifier(identifier[1]);
            
            return documentData;
        }
        
        public void Dispose()
        {

        }
    }
}
