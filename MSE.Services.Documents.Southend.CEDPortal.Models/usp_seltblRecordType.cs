using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSB.ACP.Portal.Data.Models
{
    public class usp_seltblRecordType
    {
        public int RecordTypeID { get; set; }
        public string RecordTypeName { get; set; }
        public int? ParentID { get; set; }
        public short? ApplicationID { get; set; }
        public bool ManualUpload { get; set; }
        public bool Visible { get; set; }
    }
}
