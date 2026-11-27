using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    [Table("ReportedDocuments")]
    public class ReportedDocument
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual TermsAndConditions User { get; set; }

        [MaxLength(4)]
        public string HospitalCode { get; set; }

        [MaxLength(15)]
        public string PatientUnitNumber { get; set; }

        [MaxLength(5)]
        public string DocumentProvider { get; set; }

        public string DocumentId { get; set; }

        public string ReasonForReporting { get; set; }

        public DateTime Reported { get; set; }

        [NotMapped]
        public string ReportedDate { get { return Reported.ToString("dd-MMM-yyyy HH:mm"); } }

        public DateTime? Resolved { get; set; }

        public string ResolvedBy { get; set; }

        public bool Active { get; set; }
    }
}
