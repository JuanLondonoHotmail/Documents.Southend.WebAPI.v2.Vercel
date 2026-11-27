using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using System;
using System.Configuration;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;

namespace MSE.Services.Documents.Southend.Converters
{
    public class DocumentConverterAPI2 : IDocumentConverterAPI
    {
        private readonly string _apiBaseAddress;
        private readonly string _apiBaseRoute;

        private readonly ILogging<ILog> _log;

        public DocumentConverterAPI2(ILogging<ILog> logger, string apiBaseAddress, string apiBaseRoute)
        {
            _log = logger;
            _apiBaseAddress = apiBaseAddress;
            _apiBaseRoute = apiBaseRoute;
        }

        public KeyValuePair<bool, byte[]> AppendDocumentToPDF(byte[] document, string fileExtension, byte[] pdf)
        {
            using (var client = new HttpClient())
            {
                using (var content =
                    new MultipartFormDataContent())
                {
                    content.Add(new StreamContent(new MemoryStream(document)), "files[]", "document." + fileExtension);
                    content.Add(new StreamContent(new MemoryStream(pdf)), "files[]", "document.pdf");

                    var message = client.PostAsync(_apiBaseAddress + _apiBaseRoute + "DocumentAppendToPDF?extension=" + fileExtension, content).Result;

                    if (message.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var filedata = message.Content.ReadAsByteArrayAsync().Result;

                        return new KeyValuePair<bool, byte[]>(true, filedata);
                    }

                    throw new Exception(message.ToString());
                }
            }
        }

        public KeyValuePair<bool, byte[]> DocumentOverlay(byte[] document, byte[] overlay)
        {
            using (var client = new HttpClient())
            {
                using (var content =
                    new MultipartFormDataContent())
                {
                    content.Add(new StreamContent(new MemoryStream(document)), "files[]", "document1.pdf");
                    content.Add(new StreamContent(new MemoryStream(overlay)), "files[]", "document2.pdf");

                    string url = _apiBaseAddress + _apiBaseRoute + "DocumentOverlay";


                    var message = client.PostAsync(url, content).Result;

                    if (message.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var filedata = message.Content.ReadAsByteArrayAsync().Result;

                        return new KeyValuePair<bool, byte[]>(true, filedata);
                    }

                    throw new Exception(message.ToString());
                }
            }
        }

        public KeyValuePair<bool, byte[]> DocumentThumbnail(byte[] document, string id)
        {
            using (var client = new HttpClient())
            {
                using (var content =
                    new MultipartFormDataContent())
                {
                    content.Add(new StreamContent(new MemoryStream(document)), "file", "document.pdf");

                    var message = client.PostAsync(_apiBaseAddress + "documentconverter/Thumbnail/" + "PDFToThumbnail?id=" + id, content).Result;

                    if (message.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var filedata = message.Content.ReadAsByteArrayAsync().Result;

                        return new KeyValuePair<bool, byte[]>(true, filedata);
                    }

                    throw new Exception(message.ToString());
                }
            }

            //return new KeyValuePair<bool, byte[]>(false, Array.Empty<byte>());
        }

        public KeyValuePair<bool, byte[]> DocumentToPDF(byte[] document, string fileExtension)
        {
            fileExtension = fileExtension.Replace(".", "").Trim().ToUpper();

            if (fileExtension != "PDF")
            {
                using (var client = new HttpClient())
                {
                    using (var content =
                        new MultipartFormDataContent())
                    {
                        var apiKey = System.Configuration.ConfigurationManager.AppSettings["ConverterAPIKey"]?.ToString();
                        var apiValue = System.Configuration.ConfigurationManager.AppSettings["ConverterAPIValue"]?.ToString();
                        client.DefaultRequestHeaders.Add(apiKey, apiValue);
                        content.Add(new StreamContent(new MemoryStream(document)), "file", "document." + fileExtension);
                        var message = client.PostAsync(_apiBaseAddress + _apiBaseRoute + "converttopdfsouthendacp?extension=" + fileExtension, content).Result;

                        if (message.StatusCode == System.Net.HttpStatusCode.OK) 
                        {
                            var filedata = message.Content.ReadAsByteArrayAsync().Result;

                            return new KeyValuePair<bool, byte[]>(true, filedata);
                        }

                        //string failedDIR = "c:\\FailedDocuments\\";
                        //if (!Directory.Exists(failedDIR))
                        //{
                        //    Directory.CreateDirectory(failedDIR);
                        //}
                        //var filePath = failedDIR + Guid.NewGuid() + "." + fileExtension;
                        //if (!File.Exists(filePath))
                        //{
                        //    File.WriteAllBytes(filePath, document);
                        //}

                        throw new Exception(message.ToString());
                    }
                }
            }
            else
            {
                return new KeyValuePair<bool, byte[]>(true, document);
            }
        }

        public KeyValuePair<bool, byte[]> DocumentToPDF(byte[] document, string fileExtension, bool track, string uniqueReference)
        {
            using (var client = new HttpClient())
            {
                using (var content =
                    new MultipartFormDataContent())
                {
                    content.Add(new StreamContent(new MemoryStream(document)), "file", "document." + fileExtension);

                    string uri = $"{_apiBaseAddress}{_apiBaseRoute}DocumentToPDF?extension={fileExtension}&uniqueReference={uniqueReference}";
                    var message = client.PostAsync(uri, content).Result;

                    if (message.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var filedata = message.Content.ReadAsByteArrayAsync().Result;

                        return new KeyValuePair<bool, byte[]>(true, filedata);
                    }

                    throw new Exception(message.ToString());
                }
            }
        }
    }
}
