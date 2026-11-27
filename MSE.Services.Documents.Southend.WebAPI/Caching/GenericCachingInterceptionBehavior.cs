using Microsoft.Practices.Unity.InterceptionExtension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSE.Services.Documents.Southend.WebAPI.Caching
{
   public class GenericCachingInterceptionBehavior : GenericCache, IInterceptionBehavior
    {
        #region ctors

        public GenericCachingInterceptionBehavior()
            : base(5)
        {
        }

        public GenericCachingInterceptionBehavior(int absoluteTimeoutInMinutes)
            : base(absoluteTimeoutInMinutes)
        {
        }

        #endregion

        #region IInterceptionBehavior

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

        public virtual IMethodReturn Invoke(
            IMethodInvocation input, 
            GetNextInterceptionBehaviorDelegate getNext)
        {
            string interceptKey = input.MethodBase.Name;

            return InvokeAndCacheUsingAllArgs(input, getNext, interceptKey);
        }

        #endregion

        public virtual IMethodReturn InvokeAndCacheUsingAllArgs(
            IMethodInvocation input,
            GetNextInterceptionBehaviorDelegate getNext,
            string interceptKey)
        {
            string arguments = ArgsInSequenceAsString("-", input.Arguments);
            var identifier = $"{interceptKey}-{arguments}";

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
                if (result.ReturnValue != null)
                {
                    // NOTE: Currently caches the async task, not the result (if applicable)
                    object cacheValue = result.ReturnValue;

                    //var method = input.MethodBase as MethodInfo
                    if (cacheValue is Task res)
                    {
                        // if async - check that the result is not null before caching Task for return
                        var resultProperty = res.GetType()?.GetProperty("Result");
                        var taskResult = resultProperty?.GetValue(res);

                        if (taskResult == null)
                            cacheValue = null;

                        //res.ContinueWith(_ => Console.WriteLine("After async result"));
                    }

                    if (cacheValue != null)
                        AddToCache(identifier, cacheValue);
                }
            }

            return result;
        }

        #region ArgumentAsString

        public string ArgsInSequenceAsString(
            string separator,
            IParameterCollection arguments)
        {
            StringBuilder value = new StringBuilder();

            for (int i = 0; i < arguments.Count; i++)
            {
                var arg = arguments[i];

                if (i > 0)
                {
                    value.Append(separator);
                }

                if (arg != null)
                {
                    if (arg.GetType().IsGenericType && GetType().GetGenericTypeDefinition() == typeof(Nullable<>))
                    {
                        // TODO: handle other generic types as DEFAULT
                        if (arg.GetType().GetGenericArguments()[0] == typeof(DateTime))
                        {
                            var castArg = arg as DateTime?;

                            if (castArg != null && castArg.HasValue)
                            {
                                value.AppendFormat("{0:yyyyMMddTHHmmss}", castArg.Value);
                            }
                        }
                    }
                    else
                    {
                        switch (arg.GetType().FullName)
                        {
                            case "System.DateTime":
                                {
                                    value.AppendFormat("{0:yyyyMMddTHHmmss}", arg);

                                    break;
                                }

                            default:
                                {
                                    value.Append(arg);

                                    break;
                                }
                        }
                    }
                }
            }

            return value.ToString().ToUpper();
        }

        public string StringArgsAsString(
            string separator,
            IParameterCollection arguments)
        {
            string value = string.Join(separator, arguments.OfType<string>()).ToUpper();

            return value;
        }

        #endregion
    }
}
