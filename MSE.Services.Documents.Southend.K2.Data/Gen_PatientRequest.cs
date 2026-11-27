namespace MSB.EForms.K2.Data
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Gen_PatientRequest
    {
        [Key]
        public int PatientRequestID { get; set; }

        public int FormID_FK { get; set; }

        public DateTime RequestDateTime { get; set; }

        [Required]
        [StringLength(50)]
        public string ReferenceNumber { get; set; }

        [Required]
        [StringLength(7)]
        public string UnitNumber { get; set; }

        public int? UrgencyID_FK { get; set; }

        [StringLength(10)]
        public string SN { get; set; }

        public virtual Form_Basic Form_Basic { get; set; }
    }
}
