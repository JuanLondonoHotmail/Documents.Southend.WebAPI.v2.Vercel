namespace MSB.EForms.K2.Data
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CEDFormView")]
    public partial class CEDFormView
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PatientRequestID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(150)]
        public string DisplayFormName { get; set; }

        public string CEDReqType { get; set; }

        public string CEDSpecName { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime RequestDateTime { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string ReferenceNumber { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(7)]
        public string UnitNumber { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string RequestStage { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RequestStageID { get; set; }

        [Key]
        [Column(Order = 7, TypeName = "text")]
        public string RequestStatus { get; set; }

        [Key]
        [Column(Order = 8)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RequestStatusID { get; set; }

        [StringLength(50)]
        public string Urgency { get; set; }

        public int? UrgencyID { get; set; }

        [Key]
        [Column(Order = 9)]
        public string CreatedByDisplayName { get; set; }

        public string RequestComment { get; set; }

        public string SpecificFormURL { get; set; }
    }
}
