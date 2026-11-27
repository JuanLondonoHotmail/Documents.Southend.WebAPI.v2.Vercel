using MSE.Services.Documents.Southend.CEDPortal.Models;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.Services
{
    public interface ISpecialityTypeService
    {
        ICollection<tblSpecialty> GetSpecialities();
    }
}
