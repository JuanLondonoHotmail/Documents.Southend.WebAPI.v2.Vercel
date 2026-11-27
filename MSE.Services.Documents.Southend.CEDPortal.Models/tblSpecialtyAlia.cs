namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class tblSpecialtyAlia
    {
        [Key]
        public int SpecialtyAliasID { get; set; }

        public short SpecialtyID { get; set; }

        [Required]
        [StringLength(100)]
        public string SpecialtyAliasValue { get; set; }

        public short SpecialtyAliasTypeID { get; set; }

        public bool SpecialtyAliasDeleted { get; set; }

        public virtual tblSpecialty tblSpecialty { get; set; }

        public virtual tblSpecialtyAliasType tblSpecialtyAliasType { get; set; }
    }
}
