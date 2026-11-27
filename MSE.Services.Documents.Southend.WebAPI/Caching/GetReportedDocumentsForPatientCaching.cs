using Microsoft.Practices.Unity.InterceptionExtension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MSE.Services.Documents.Southend.WebAPI.Caching
{
    public class GetReportedDocumentsForPatientCaching : GenericCache, IInterceptionBehavior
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
            string cacheKey = "GetReportedDocumentsForPatient-{0}";
            var identifier = string.Format(cacheKey, string.Join("-", input.Arguments.OfType<string>().ToArray()).ToUpper());

            if (input.MethodBase.Name == "ReportDocument")
            {
                // When a document is reported clear the cache so that the new data loads.
                var unitIdentifier = string.Format(cacheKey, input.Arguments["patientUnitNumber"].ToString());
                if (IsInCache(unitIdentifier))
                    RemoveCache(unitIdentifier);
            }

            if (input.MethodBase.Name == "ResolveDocument")
            {
                RemoveCache(string.Format(cacheKey, input.Arguments["unitNumber"].ToString()));
            }

            if (input.MethodBase.Name == "GetReportedDocumentsForPatient")
            {
                if (IsInCache(identifier))
                {
                    return input.CreateMethodReturn(
                      FetchFromCache(identifier));
                }
            }

            IMethodReturn result = getNext()(input, getNext);

            if (input.MethodBase.Name == "GetReportedDocumentsForPatient")
            {
                AddToCache(identifier, result.ReturnValue);
            }

            return result;
        }
    }
    
}
