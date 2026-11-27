namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("tblStaff")]
    public partial class tblStaff
    {
        public tblStaff()
        {
            tblRecords = new HashSet<tblRecord>();
            tblStaffAlias = new HashSet<tblStaffAlias>();
        }

        [Key]
        public short StaffID { get; set; }

        [Required]
        [StringLength(50)]
        public string ShortName { get; set; }

        [Required]
        [StringLength(100)]
        public string Surname { get; set; }

        [Required]
        [StringLength(100)]
        public string Forename { get; set; }

        public Guid? ADGUID { get; set; }

        public bool Deleted { get; set; }

        public bool SpecialSystemUser { get; set; }

        public DateTime? LastADSyncUpdate { get; set; }

        public bool DoNotAutoSync { get; set; }

        public virtual ICollection<tblRecord> tblRecords { get; set; }

        public virtual ICollection<tblStaffAlias> tblStaffAlias { get; set; }
    }
}
