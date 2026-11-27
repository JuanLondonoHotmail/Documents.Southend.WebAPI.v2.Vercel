namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("tblSpecialty")]
    public partial class tblSpecialty
    {
        public tblSpecialty()
        {
            tblRecords = new HashSet<tblRecord>();
            tblSpecialtyAlias = new HashSet<tblSpecialtyAlia>();
        }

        [Key]
        public short SpecialtyID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public short NationalCode { get; set; }

        public virtual ICollection<tblRecord> tblRecords { get; set; }

        public virtual ICollection<tblSpecialtyAlia> tblSpecialtyAlias { get; set; }
    }
}
