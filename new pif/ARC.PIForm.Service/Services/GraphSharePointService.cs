using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using ARC.PIForm.Model.Entities;
using System.IO;
using System.Net;
using System.Web;
using System.Configuration;

namespace ARC.PIForm.Service.Services
{
   public class GraphSharePointService
    {
        private readonly string _baseUrl;

        public GraphSharePointService()
        {
            System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            _baseUrl = System.Configuration.ConfigurationManager.AppSettings["GraphApiBaseUrl"];
        }
        public void UploadDoc(string DocumentPath, HttpPostedFileBase file, string DocumentName)
        {

            string rootFolderName = ConfigurationManager.AppSettings["SharePointPIFRootFolder"];
            string SiteName = ConfigurationManager.AppSettings["SharePointRelativeURL"];
            var request = new FileRequest
            {
                SubFolderName = DocumentPath,
                FileName = DocumentName,
                RootFolderName = rootFolderName,
                SiteName = SiteName
            };
            MemoryStream memoryStream = new MemoryStream();
            file.InputStream.CopyTo(memoryStream);
            memoryStream.Position = 0;

            byte[] fileBytes = memoryStream.ToArray();

            var result = UploadFile(request, fileBytes);
        }
        public string UploadFile(FileRequest request, byte[] fileBytes)
        {
            try
            {
                string relativeUrl = "graphsharepoint/upload-file";

                var client = new HttpClient
                {
                    BaseAddress = new Uri(_baseUrl),
                    Timeout = TimeSpan.FromMinutes(5)
                };

                var form = new MultipartFormDataContent();

                form.Add(new StringContent(request.SubFolderName ?? ""), "SubFolderName");
                form.Add(new StringContent(request.FileName ?? ""), "FileName");
                form.Add(new StringContent(request.RootFolderName ?? ""), "RootFolderName");
                form.Add(new StringContent(request.SiteName ?? ""), "SiteName");

                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

                form.Add(fileContent, "files", request.FileName);

                var response = client.PostAsync(relativeUrl, form).Result;
                response.EnsureSuccessStatusCode();

                return response.Content.ReadAsStringAsync().Result;
            }
            catch (Exception ex)
            {
                // log ex here
                throw;
            }
        }
        public Stream DownloadDoc(string DocumentPath, string DocumentName)
        {

            string rootFolderName = ConfigurationManager.AppSettings["SharePointPIFRootFolder"];
            string SiteName = ConfigurationManager.AppSettings["SharePointRelativeURL"];
            var request = new FileRequest
            {
                SubFolderName = DocumentPath,
                FileName = DocumentName,
                RootFolderName = rootFolderName,
                SiteName = SiteName
            };

            var result = DownloadFile(request);
            return result;
        }
        public Stream DownloadFile(FileRequest request)
        {
            try
            {
                string relativeUrl = "graphsharepoint/download-file";

                var client = new HttpClient
                {
                    BaseAddress = new Uri(_baseUrl),
                    Timeout = TimeSpan.FromMinutes(5)
                };

                string jsonContent = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = client.PostAsync(relativeUrl, content).Result;
                response.EnsureSuccessStatusCode();

                var stream = response.Content.ReadAsStreamAsync().Result;
                return stream;
            }
            catch (Exception ex)
            {
                // TODO: log exception
                throw;
            }
        }

        public void DownloadZip(FileRequest request)
        {
            string url = _baseUrl + "/graphsharepoint/download-zip";
            // TODO: Yet to done this logic
        }
        public void DeleteFile(string DocumentName, string DocumentPath)
        {

            string rootFolderName = ConfigurationManager.AppSettings["SharePointPIFRootFolder"];
            string SiteName = ConfigurationManager.AppSettings["SharePointRelativeURL"];
            var request = new FileRequest
            {
                SubFolderName = DocumentPath,
                FileName = DocumentName,
                RootFolderName = rootFolderName,
                SiteName = SiteName
            };

            var result = DeleteFile(request);
        }
        public string DeleteFile(FileRequest request)
        {
            try
            {
                string relativeUrl = "graphsharepoint/Delete-file";

                var client = new HttpClient
                {
                    BaseAddress = new Uri(_baseUrl),
                    Timeout = TimeSpan.FromMinutes(5)
                };

                string jsonContent = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = client.PostAsync(relativeUrl, content).Result;
                response.EnsureSuccessStatusCode();

                var result = response.Content.ReadAsStringAsync().Result;
                return result;
            }
            catch (Exception ex)
            {
                // TODO: log exception
                throw;
            }
        }

    }
}
