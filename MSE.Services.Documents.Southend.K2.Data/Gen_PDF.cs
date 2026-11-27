namespace MSB.EForms.K2.Data
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Gen_PDF
    {
        public int ID { get; set; }

        public int PatientRequestID_FK { get; set; }

        [Required]
        [StringLength(7)]
        public string UnitNumber { get; set; }

        [Required]
        public string FilePath { get; set; }

        [Required]
        public string FileName { get; set; }

        public DateTime DateTimeCreated { get; set; }

        public bool? Deleted { get; set; }

        public int? CEDRecTypeID { get; set; }

        public int? CEDSpecID { get; set; }

        public string CreatedByDisplayName { get; set; }
    }
}
