using MSB.ACP.Portal.Data.Models;
using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSE.Services.Documents.Southend.CEDPortal.Repository;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.Services
{
    public class SystemRecordTypeService : ISystemRecordTypeService
    {
        private readonly ILogging<ILog> _logger;
        private readonly RecordTypeRepository _recordTypeRepo;
        public SystemRecordTypeService(ILogging<ILog> logger)
        {
            _logger = logger;
            _recordTypeRepo = new RecordTypeRepository();
        }

        public ICollection<usp_seltblRecordType> GetRecordTypes(int applicationId, bool onlyVisible = true)
        {
            return _recordTypeRepo.USP_seltblRecordType(applicationId, onlyVisible);
        }
    }
}
