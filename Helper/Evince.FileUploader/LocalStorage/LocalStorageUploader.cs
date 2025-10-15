using Evince.Utility;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Evince.FileUploader.LocalStorage
{
    public class LocalStorageUploader : IFileUploader
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppSettings _appSettings;

        public LocalStorageUploader(IWebHostEnvironment env, IOptionsSnapshot<AppSettings> appSettings)
        {
            this._env = env;
            this._appSettings = appSettings.Value;
        }
        public string GetFileUrl(string filePath)
        {
            return $"{_appSettings.SiteURL}/{filePath}".Replace("\\", "/");
        }

        public Task<Response> RemoveFileAsync(string objectName, string bucketName = null)
        {
            throw new NotImplementedException();
        }

        public async Task<Response> UploadAsync(IFormFile file, string bucketName)
        {
            var response = new Response();
            try
            {
                bucketName= $"{bucketName}/{DateTime.UtcNow.Year}/{DateTime.UtcNow.Month}";
                var fullPath  = $"{_env.WebRootPath}/{bucketName}";

                if (!Directory.Exists(fullPath))
                    Directory.CreateDirectory(fullPath);

                string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                string documentName = Path.GetFileName(file.FileName);
                fileName = Regex.Replace(fileName, "[^a-zA-Z0-9]", "");
                string documentPath = string.Format("{0}_{1}{2}", Guid.NewGuid().ToString().Replace("-", ""), fileName, Path.GetExtension(file.FileName));

                using (var stream = new FileStream(Path.Combine(fullPath, documentPath), FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                response.Data = new ReponseFileData()
                {
                    FileName = documentPath,
                    Path = bucketName,
                };
                response.Status = true;
                response.Message = "Successfully uploaded " + file.FileName;

            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        public Task<Response> UploadByteArrayAsync(byte[] byteArray, string bucketName, string fileName, string contentType)
        {
            throw new NotImplementedException();
        }
    }
}
