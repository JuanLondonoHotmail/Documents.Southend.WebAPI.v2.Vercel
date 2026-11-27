using System;
using System.ComponentModel.DataAnnotations;

namespace MSE.Services.Documents.Southend.Common.Model
{
    public class Document
    {
        public virtual string Id { get; set; }
        public string Patient_NHS_Number { get; set; }
        public DateTime? RecordDate { get; set; }
        public string RecordType { get; set; }
        [Required]
        public int RecordTypeId { get; set; }
        public string Speciality { get; set; }
        public int SpecialityId { get; set; }
        public string StaffName { get; set; }
        public string Unit_Number { get; set; }
    }
}
