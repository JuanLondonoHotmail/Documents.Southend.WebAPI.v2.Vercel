using MSE.Services.Documents.Southend.CEDPortal.Data;
using MSE.Services.Documents.Southend.CEDPortal.Models;
using System.Data.Entity;

namespace MSE.Services.Documents.Southend.CEDPortal.Repository
{
    public class SpecialityRepository : Generic.GenericRepository<CEDDocuments, tblSpecialty>
    {
        public SpecialityRepository() : base()
        {
        }

        public SpecialityRepository(DbContext context) : base(context)
        {
        }
    }
}
