namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("tblRecordType")]
    public partial class tblRecordType
    {
        public tblRecordType()
        {
            tblRecordTypeApplications = new HashSet<tblRecordTypeApplication>();
        }

        [Key]
        public int RecordTypeID { get; set; }

        [Required]
        [StringLength(255)]
        public string RecordTypeName { get; set; }

        public int? ParentID { get; set; }

        public bool Visible { get; set; }

        public bool ManualUpload { get; set; }

        public virtual ICollection<tblRecordTypeApplication> tblRecordTypeApplications { get; set; }
    }
}
