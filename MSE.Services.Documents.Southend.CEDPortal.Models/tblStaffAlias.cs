namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System.ComponentModel.DataAnnotations;

    public partial class tblStaffAlias
    {
        [Key]
        public int StaffAliasID { get; set; }

        public short StaffID { get; set; }

        [Required]
        [StringLength(100)]
        public string StaffAliasValue { get; set; }

        public short StaffAliasTypeID { get; set; }

        public bool StaffAliasDeleted { get; set; }

        public virtual tblStaff tblStaff { get; set; }

        public virtual tblStaffAliasType tblStaffAliasType { get; set; }
    }
}
