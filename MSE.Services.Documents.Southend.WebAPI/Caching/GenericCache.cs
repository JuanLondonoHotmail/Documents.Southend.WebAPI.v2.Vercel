using Microsoft.Practices.Unity.InterceptionExtension;
using System;
using System.Linq;
using System.Text;
using System.Web;
using System.Threading.Tasks;
using System.Reflection;

namespace MSE.Services.Documents.Southend.WebAPI.Caching
{
    public abstract class GenericCache
    {
        public int AbsoluteExpirationMinutes { get; set; }

        public GenericCache()
        {
            AbsoluteExpirationMinutes = 5;
        }

        public GenericCache(int absoluteExpirationMinutes)
        {
            AbsoluteExpirationMinutes = absoluteExpirationMinutes;
        }

        public bool IsInCache(string key)
        {
            return HttpRuntime.Cache.Get(key) != null;
        }

        public object FetchFromCache(string key)
        {
            return HttpRuntime.Cache.Get(key);
        }

        public void AddToCache(string key, object item)
        {
            HttpRuntime.Cache.Add(key, item, null, DateTime.Now.AddMinutes(AbsoluteExpirationMinutes), System.Web.Caching.Cache.NoSlidingExpiration, System.Web.Caching.CacheItemPriority.Normal, null);
        }

        public void RemoveCache(string key)
        {
            HttpRuntime.Cache.Remove(key);
        }
    }
}
