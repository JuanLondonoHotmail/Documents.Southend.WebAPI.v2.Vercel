using System.Web;
using System.Web.Mvc;

namespace MSE.Services.Documents.Southend.WebAPI
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
