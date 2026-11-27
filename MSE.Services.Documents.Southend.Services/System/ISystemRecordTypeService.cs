using MSB.ACP.Portal.Data.Models;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.Services
{
    public interface ISystemRecordTypeService
    {
        ICollection<usp_seltblRecordType> GetRecordTypes(int applicationId, bool onlyVisible = true);
    }
}
