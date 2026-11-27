namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("tblStaffAliasType")]
    public partial class tblStaffAliasType
    {
        public tblStaffAliasType()
        {
            tblStaffAlias = new HashSet<tblStaffAlias>();
        }

        [Key]
        public short StaffAliasTypeID { get; set; }

        [Required]
        [StringLength(15)]
        public string StaffAliasTypeCode { get; set; }

        [Required]
        [StringLength(100)]
        public string StaffAliasTypeDescription { get; set; }

        public virtual ICollection<tblStaffAlias> tblStaffAlias { get; set; }
    }
}
