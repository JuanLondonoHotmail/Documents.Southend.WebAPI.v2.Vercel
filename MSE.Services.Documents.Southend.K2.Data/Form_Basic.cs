namespace MSB.EForms.K2.Data
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Form_Basic
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Form_Basic()
        {
            Gen_PatientRequest = new HashSet<Gen_PatientRequest>();
        }

        [Key]
        public int FormID { get; set; }

        [Required]
        [StringLength(150)]
        public string DisplayFormName { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        [Required]
        [StringLength(2)]
        public string FormCode { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DateCreated { get; set; }

        public bool? Active { get; set; }

        public string CEDSpecName { get; set; }

        public string CEDReqType { get; set; }

        public string OriginalFormName { get; set; }

        public string FormURL { get; set; }

        public int? TimeOutInterval { get; set; }

        [StringLength(3)]
        public string SpecAbrv { get; set; }

        public int? CEDReqTypeID { get; set; }

        public int? CEDSpecID { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Gen_PatientRequest> Gen_PatientRequest { get; set; }
    }
}
