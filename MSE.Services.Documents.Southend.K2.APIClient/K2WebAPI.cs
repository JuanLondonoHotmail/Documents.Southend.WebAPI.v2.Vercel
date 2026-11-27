using MSE.Services.Documents.Southend.Common.Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MSE.Services.Documents.Southend.K2.APIClient
{
    public class K2WebAPI : IK2API
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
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

                    if (response.IsSuccessStatusCode)
                    {
                        documents = JsonSerializer.Deserialize<List<Document>>(response.Content.ReadAsStringAsync().Result, JsonOptions) ?? new List<Document>();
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

                    if (response.IsSuccessStatusCode)
                    {
                        document = JsonSerializer.Deserialize<DocumentData>(response.Content.ReadAsStringAsync().Result, JsonOptions) ?? new DocumentData();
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
