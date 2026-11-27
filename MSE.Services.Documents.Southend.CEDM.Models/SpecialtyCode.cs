namespace MSB.ACPM.Document.Data.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public partial class SpecialtyCode
    {
        [Key]
        [StringLength(2)]
        public string Code { get; set; }

        [StringLength(25)]
        public string Description { get; set; }

        [StringLength(6)]
        public string ShortDescription { get; set; }

        [StringLength(3)]
        public string RegionalSpecialtyCode { get; set; }

        [StringLength(3)]
        public string NationalSpecialtyCode { get; set; }

        public DateTime? DateLastUpdate { get; set; }
    }
}
