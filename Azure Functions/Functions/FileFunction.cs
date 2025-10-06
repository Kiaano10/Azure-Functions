using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using ABCRetailWebApp.Services;
using System.Net;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Net.Http.Headers;

namespace ABCRetailFunctions
{
    public class FileFunction
    {
        private readonly FileStorageService _fileService;

        public FileFunction(FileStorageService fileService)
        {
            _fileService = fileService;
        }

        [Function("UploadContract")]
        public async Task<HttpResponseData> UploadContract(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "file/upload")] HttpRequestData req)
        {
            if (!req.Headers.TryGetValues("Content-Type", out var contentTypeValues))
            {
                var respBad = req.CreateResponse(HttpStatusCode.BadRequest);
                await respBad.WriteStringAsync("Missing Content-Type header.");
                return respBad;
            }

            var contentType = contentTypeValues.First();
            var mediaType = MediaTypeHeaderValue.Parse(contentType);

            if (!mediaType.MediaType.Equals("multipart/form-data", StringComparison.OrdinalIgnoreCase))
            {
                var respBad = req.CreateResponse(HttpStatusCode.BadRequest);
                await respBad.WriteStringAsync("Content-Type must be multipart/form-data.");
                return respBad;
            }

            var boundary = HeaderUtilities.RemoveQuotes(mediaType.Boundary).Value;
            var reader = new MultipartReader(boundary, req.Body);
            var section = await reader.ReadNextSectionAsync();

            if (section == null)
            {
                var respBad = req.CreateResponse(HttpStatusCode.BadRequest);
                await respBad.WriteStringAsync("No file data found in request.");
                return respBad;
            }

            var contentDisposition = ContentDispositionHeaderValue.Parse(section.ContentDisposition);
            var fileName = contentDisposition.FileName.Value.Trim('"');

            await _fileService.UploadFileAsync(section.Body, fileName);

            var respOk = req.CreateResponse(HttpStatusCode.OK);
            await respOk.WriteStringAsync($"Contract {fileName} uploaded successfully!");
            return respOk;
        }
    }
}
