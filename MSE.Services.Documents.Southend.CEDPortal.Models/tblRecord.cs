namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("tblRecord")]
    public partial class tblRecord
    {
        [Key]
        [Column(Order = 0)]
        public long RecordID { get; set; }

        [Required]
        [StringLength(15)]
        public string PatientUnitNumber { get; set; }

        [StringLength(10)]
        public string NHSNumber { get; set; }

        [StringLength(2)]
        public string NHSTraceStatus { get; set; }

        public short SpecialtyID { get; set; }

        public short StaffID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime RecordDate { get; set; }

        public int RecordType { get; set; }

        public bool Deleted { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime LastUpdated { get; set; }

        public string ExternalReferenceID { get; set; }

        [StringLength(50)]
        public string OriginalSpecialtyValue { get; set; }

        [StringLength(50)]
        public string OriginalStaffValue { get; set; }

        [StringLength(15)]
        public string OriginalSpecialtyValueAliasTypeCode { get; set; }

        [StringLength(15)]
        public string OriginalStaffValueAliasTypeCode { get; set; }

        public virtual tblSpecialty tblSpecialty { get; set; }

        public virtual tblStaff tblStaff { get; set; }

        [ForeignKey("RecordType")]
        public virtual tblRecordType tblRecordType { get; set; }
        //public virtual ICollection<tblDocument> Documents { get; set; }
    }
}
