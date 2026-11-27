using MSB.Common.Model;
using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSB.Common.Services.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;

namespace MSE.Services.Documents.Southend.Services.PAS
{
    public abstract class PASWebAPI : IPASAPI
    {
        private readonly ILogging<ILog> _logger;
        private readonly string _apiBaseAddress;
        private readonly string _apiBaseRoute;
        private readonly string _pasServiceDomain;
        private readonly string _pasServiceAccount;
        private readonly string _pasServicePassword;

        protected PASWebAPI(
            ILogging<ILog> logger,
            string apiBaseAddress,
            string apiBaseRoute,
            string pasServiceDomain,
            string pasServiceAccount,
            string pasServicePassword)
        {
            _logger = logger;
            _apiBaseAddress = apiBaseAddress;
            _apiBaseRoute = apiBaseRoute;
            _pasServiceDomain = pasServiceDomain;
            _pasServiceAccount = pasServiceAccount;
            _pasServicePassword = pasServicePassword;
        }
        
        /// <summary>
        /// Finds a patient by identifier; this can be Unit Number or NHS Number
        /// </summary>
        /// <param name="identifier"></param>
        /// <returns></returns>
        public virtual List<Patient> GetPatientBy(string identifier)
        {
            identifier = identifier.Trim().Replace(" ", "");

            List<Patient> patients = new List<Patient>();
            

            string callingUrI = $"patient/unitnumber/{identifier}?";

            if (identifier.Length != 7)
            {
                callingUrI = $"patient/nhsnumber/{identifier}?";
            }

            if (_pasServiceDomain == "BASILDON")
            {
                callingUrI += $"ProviderCodes=RAJ&";
            }

            callingUrI += "ShallowLoad=false";
            

            var response = HttpClientCaller(callingUrI);


            if (response.IsSuccessStatusCode)
            {
                string rawDataString = response.Content.ReadAsStringAsync().Result;

                var token = Newtonsoft.Json.Linq.JToken.Parse(rawDataString);

                if (token is Newtonsoft.Json.Linq.JArray)
                {
                    patients = token.ToObject<List<Patient>>();// new JsonSerializer<List<Patient>>().Deserialize(rawDataString);
                }
                else
                {
                    var singlePatientResult = new JsonSerializer<Patient>().Deserialize(rawDataString);

                    patients.Add(singlePatientResult);
                }
            }

            return patients;
        }
        
        /// <summary>
        /// Used to call to the PAS Service; accepts calling url e.g. 'ward/list/all'
        /// </summary>
        /// <param name="callingUrl"></param>
        /// <returns></returns>
        private HttpResponseMessage HttpClientCaller(string callingUrl)
        {
            HttpResponseMessage response = null;
            using (HttpClientHandler hand = new HttpClientHandler())
            {
                System.Net.NetworkCredential cred = new System.Net.NetworkCredential();
                cred.Domain = _pasServiceDomain;
                cred.UserName = _pasServiceAccount;
                cred.Password = _pasServicePassword;
                hand.Credentials = cred;
                using (var client = new HttpClient(hand))
                {
                    client.BaseAddress = new Uri(_apiBaseAddress);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    try
                    {
                        response = client.GetAsync(_apiBaseRoute + callingUrl).Result;
                    }
                    catch (Exception e)
                    {
                        _logger.WriteLog("PASWebAPI - ERROR", string.Format("CallingURL: {0}, Error: {1}", callingUrl, "No connection to PAS service"), "PASWebAPI", LogType.ERROR);
                        return response;
                    }
                }
            }
            if (response == null || response.IsSuccessStatusCode == false)
            {

                if (response != null)
                {
                    _logger.WriteLog("PASWebAPI - ERROR", string.Format("CallingURL: {0}, Error: {1}", callingUrl, response.StatusCode.ToString() + " " + response.ReasonPhrase), "PASWebAPI", LogType.ERROR);
                }
                else
                {
                    _logger.WriteLog("PASWebAPI - ERROR", string.Format("CallingURL: {0}", callingUrl), "PASWebAPI", LogType.ERROR);
                }
            }

            return response;
        }
    }
}
