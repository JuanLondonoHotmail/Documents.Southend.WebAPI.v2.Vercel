using Microsoft.Practices.Unity.InterceptionExtension;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MSE.Services.Documents.Southend.WebAPI.Caching
{
    public class PatientCachingInterceptionBehavior : GenericCache, IInterceptionBehavior
    {
        public bool WillExecute
        {
            get
            {
                return true;
            }
        }
        
        public IEnumerable<Type> GetRequiredInterfaces()
        {
            return Type.EmptyTypes;
        }

        public IMethodReturn Invoke(IMethodInvocation input, GetNextInterceptionBehaviorDelegate getNext)
        {
            string interceptKey = "GetPatientBy";
            string cacheKeyFormat = "{0}-{1}";
            var identifier = string.Format(cacheKeyFormat, interceptKey, string.Join("-", input.Arguments.OfType<string>().ToArray()).ToUpper());

            if (input.MethodBase.Name == interceptKey)
            {
                if (IsInCache(identifier))
                {
                    return input.CreateMethodReturn(
                      FetchFromCache(identifier));
                }
            }

            IMethodReturn result = getNext()(input, getNext);

            if (input.MethodBase.Name == interceptKey)
            {
                if(result.ReturnValue!=null)
                    AddToCache(identifier, result.ReturnValue);
            }

            return result;
        }
    }
}
