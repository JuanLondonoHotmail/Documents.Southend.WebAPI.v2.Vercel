namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("tblDocument")]
    public partial class tblDocument
    {
        [Key]
        [Column(Order = 0)]
        public long DocumentID { get; set; }

        public long RecordID { get; set; }

        //[ForeignKey("RecordID")]
        //public virtual tblRecord Record { get; set; }

        [StringLength(100)]
        public string FileName { get; set; }

        [StringLength(254)]
        public string FilePath { get; set; }

        public short OrderNumber { get; set; }

        [Required]
        [StringLength(4)]
        public string FileExtension { get; set; }

        public bool Deleted { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ParentRecordDate { get; set; }

        public short? FileShareID { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime LastUpdated { get; set; }

        [ForeignKey("FileShareID")]
        public virtual tblFileShare FileShare { get; set; }
    }
}
