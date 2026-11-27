using MSB.ACP.Portal.Data.Models;
using MSE.Services.Documents.Southend.CEDPortal.Data;
using MSE.Services.Documents.Southend.CEDPortal.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace MSE.Services.Documents.Southend.CEDPortal.Repository
{
    /// <summary>
    /// Data access to Document record types
    /// </summary>
    public class RecordTypeRepository : Generic.GenericRepository<CEDDocuments, tblRecordType>
    {
        public RecordTypeRepository() : base()
        {
        }

        public RecordTypeRepository(DbContext context) : base(context)
        {
        }

        public ICollection<usp_seltblRecordType> USP_seltblRecordType(int applicationId, bool onlyVisible = true)
        {
            var recordTypes = Context.Database.SqlQuery<usp_seltblRecordType>("usp_seltblRecordType")
                .GroupBy(f => f.RecordTypeID)
                .Select(r => r.FirstOrDefault());

            if (onlyVisible)
                recordTypes = recordTypes.Where(r => r.Visible == true);

            return recordTypes.ToList();
        }
    }
}
