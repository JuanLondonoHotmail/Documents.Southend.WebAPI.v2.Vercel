namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("tblFileShare")]
    public partial class tblFileShare
    {
        [Key]
        public short FileShareID { get; set; }

        [Required]
        [StringLength(50)]
        public string FileSharePath { get; set; }

        public bool Active { get; set; }
    }
}
