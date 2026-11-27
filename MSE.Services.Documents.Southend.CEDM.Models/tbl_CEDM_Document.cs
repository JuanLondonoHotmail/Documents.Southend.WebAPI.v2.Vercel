namespace MSB.ACPM.Document.Data.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class tbl_CEDM_Document
    {
        [Key]
        public long DocumentReferenceID { get; set; }

        [Required]
        [StringLength(8)]
        public string HospitalNumber { get; set; }

        [StringLength(10)]
        public string NHSNumber { get; set; }

        [Required]
        [StringLength(35)]
        public string PatientSurname { get; set; }

        [StringLength(30)]
        public string PatientForename { get; set; }

        public DateTime DOB { get; set; }

        [Required]
        [StringLength(10)]
        public string Gender { get; set; }

        [StringLength(35)]
        public string SeniorCons_WinID { get; set; }

        public int? Department { get; set; }

        [StringLength(2)]
        public string Speciality_Clinic { get; set; }

        public DateTime DateofCreation { get; set; }

        [Required]
        [StringLength(25)]
        public string DocumentType { get; set; }

        public DateTime? ClinicDate { get; set; }

        [Column(TypeName = "xml")]
        public string DocumentXML { get; set; }

        [Required]
        [StringLength(50)]
        public string LetterCreator_WinID { get; set; }

        [Required]
        [StringLength(50)]
        public string Author_WinID { get; set; }

        [StringLength(1000)]
        public string SharePath { get; set; }

        [StringLength(80)]
        public string Filename { get; set; }

        public bool DictNotSig { get; set; }
    }
}
