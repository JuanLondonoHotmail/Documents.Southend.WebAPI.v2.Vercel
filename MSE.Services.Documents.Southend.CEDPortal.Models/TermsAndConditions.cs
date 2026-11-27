using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MSE.Services.Documents.Southend.CEDPortal.Models
{
    [Table("TermsAndConditions")]
    public class TermsAndConditions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public Guid AdGUID { get; set; }
        public string Username { get; set; }
        public bool AcceptedTandC { get; set; }
        public DateTime? AcceptedDate { get; set; }
        public bool CompletedTraining { get; set; }
        public DateTime? CompletedTrainingDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        public string Domain { get; set; }
    }
}
