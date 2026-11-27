namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("tblRecordTypeApplication")]
    public partial class tblRecordTypeApplication
    {
        [Key]
        public int RecordTypeApplicationID { get; set; }

        public int RecordTypeID { get; set; }

        public short ApplicationID { get; set; }

        [StringLength(250)]
        public string ApplicationTypeValue { get; set; }

        public virtual tblRecordType tblRecordType { get; set; }
    }
}
