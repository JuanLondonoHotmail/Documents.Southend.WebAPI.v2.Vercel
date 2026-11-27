using MSE.Services.Documents.Southend.CEDPortal.Models;
using MSE.Services.Documents.Southend.CEDPortal.Repository;
using System.Collections.Generic;
using System.Linq;

namespace MSE.Services.Documents.Southend.Services
{
    public class SpecialityTypeService : ISpecialityTypeService
    {
        private readonly SpecialityRepository _specialityRepository;

        public SpecialityTypeService()
        {
            _specialityRepository = new SpecialityRepository();
        }

        public ICollection<tblSpecialty> GetSpecialities()
        {
            return _specialityRepository.GetAll().ToList();
        }
    }
}
