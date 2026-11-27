using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSE.Services.Documents.Southend.CEDPortal.Models;
using MSE.Services.Documents.Southend.CEDPortal.Repository;
using MSE.Services.Documents.Southend.CEDPortal.Repository.Generic;
using System.Collections.Generic;
using System.Linq;

namespace MSE.Services.Documents.Southend.Services
{
    public class PortalServiceProvidersService : IPortalServiceProvidersService
    {
        private readonly ILogging<ILog> _logger;
        private readonly IGenericRepository<ServiceProvider> _providerRepo;
        public PortalServiceProvidersService(ILogging<ILog> logger)
        {
            _logger = logger;
            _providerRepo = new ProviderRepository();
        }

        public ServiceProvider ById(int id)
        {
            return _providerRepo.FindBy(p => p.Id == id).FirstOrDefault();
        }

        public bool Create(string name, string desc, bool status, string note)
        {
            _providerRepo.Add(new ServiceProvider() { Name = name, Description = desc, Status = status, Note = note });
            _providerRepo.Save();
            return true;
        }

        public ICollection<ServiceProvider> GetAll()
        {
            return _providerRepo.GetAll().ToList();
        }

        public bool Remove(int id)
        {
            var provider = this.ById(id);
            _providerRepo.Delete(provider);
            _providerRepo.Save();
            return true;
        }

        public bool Toggle(int id, bool status, string note)
        {
            var provider = this.ById(id);
            provider.Status = status;
            provider.Note = note;
            _providerRepo.Save();
            return true;
        }

        public bool Update(int id, string name, string desc, bool status, string note)
        {
            var provider = this.ById(id);
            provider.Name = name;
            provider.Description = desc;
            provider.Status = status;
            provider.Note = note;
            _providerRepo.Save();
            return true;
        }

        public ICollection<ServiceProvider> WhereNameEqual(string param)
        {
            return _providerRepo.FindBy(p => p.Name == param).ToList();
        }

        public ICollection<ServiceProvider> WhereNameLike(string param)
        {
            return _providerRepo.FindBy(p => p.Name.Contains(param)).ToList();
        }
    }
}
