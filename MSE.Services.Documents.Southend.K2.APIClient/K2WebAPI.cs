using MSE.Services.Documents.Southend.Common.Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Script.Serialization;

namespace MSE.Services.Documents.Southend.K2.APIClient
{
    public class K2WebAPI : IK2API
    {
        private readonly string _apiBaseAddress;
        private readonly string _apiBaseRoute;

        public K2WebAPI(string apiBaseAddress, string apiBaseRoute)
        {
            _apiBaseAddress = apiBaseAddress;
            _apiBaseRoute = apiBaseRoute;
        }

        public List<Document> DocumentsByPatientUnitNumber(string unitNumber)
        {
            var documents = new List<Document>();
            
            using (HttpClientHandler hand = new HttpClientHandler())
            {
                using (var client = new HttpClient(hand))
                {
                    // Build client 
                    string CallingUrI = "patient/documents/unitnumber/" + unitNumber;

                    client.BaseAddress = new Uri(_apiBaseAddress);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = client.GetAsync(_apiBaseRoute + CallingUrI).Result;

                    JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();

                    if (response.IsSuccessStatusCode)
                    {
                        documents = jsonSerializer.Deserialize<List<Document>>(response.Content.ReadAsStringAsync().Result);
                    }
                    else
                    {
                        throw new Exception(response.ReasonPhrase);
                    }
                }
            }

            return documents;
        }

        public List<Document> DocumentsByStaffId(string staffId)
        {
            throw new NotImplementedException();
        }

        public DocumentData GetDocumentByReference(string reference)
        {
            var document = new DocumentData();
            using (HttpClientHandler hand = new HttpClientHandler())
            {
                using (var client = new HttpClient(hand))
                {
                    // Build client 
                    string CallingUrI = "document/reference/" + reference;


                    client.BaseAddress = new Uri(_apiBaseAddress);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = client.GetAsync(_apiBaseRoute + CallingUrI).Result;

                    JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();

                    if (response.IsSuccessStatusCode)
                    {
                        document = jsonSerializer.Deserialize<DocumentData>(response.Content.ReadAsStringAsync().Result);
                    }
                    else
                    {
                        throw new Exception(response.ReasonPhrase);
                    }
                }
            }

            return document;
        }
    }
}
