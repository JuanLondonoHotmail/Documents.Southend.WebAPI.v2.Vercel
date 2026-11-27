namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("tblSpecialtyAliasType")]
    public partial class tblSpecialtyAliasType
    {
        public tblSpecialtyAliasType()
        {
            tblSpecialtyAlias = new HashSet<tblSpecialtyAlia>();
        }

        [Key]
        public short SpecialtyAliasTypeID { get; set; }

        [Required]
        [StringLength(15)]
        public string SpecialtyAliasTypeCode { get; set; }

        [Required]
        [StringLength(100)]
        public string SpecialtyAliasTypeDescription { get; set; }

        public virtual ICollection<tblSpecialtyAlia> tblSpecialtyAlias { get; set; }
    }
}
