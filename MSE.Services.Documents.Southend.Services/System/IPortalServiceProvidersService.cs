using MSE.Services.Documents.Southend.CEDPortal.Models;
using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.Services
{
    public interface IPortalServiceProvidersService
    {
        ICollection<ServiceProvider> GetAll();
        ServiceProvider ById(int id);
        ICollection<ServiceProvider> WhereNameLike(string param);
        ICollection<ServiceProvider> WhereNameEqual(string param);
        bool Update(int id, string name, string desc, bool status, string note);
        bool Toggle(int id, bool status, string note);
        bool Create(string name, string desc, bool status, string note);
        bool Remove(int id);
    }
}
