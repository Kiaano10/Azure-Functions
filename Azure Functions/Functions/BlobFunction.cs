using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Net.Http.Headers;
using System.Net;
using ABCRetailWebApp.Services;

public class BlobFunction
{
    private readonly BlobStorageService _blobService;

    public BlobFunction(BlobStorageService blobService)
    {
        _blobService = blobService;
    }

    [Function("UploadBlob")]
    public async Task<HttpResponseData> UploadBlob(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "blob/upload")] HttpRequestData req)
    {
        // Check Content-Type header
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

        // Upload directly from the stream
        await _blobService.UploadAsync(section.Body, fileName);

        var respOk = req.CreateResponse(HttpStatusCode.OK);
        await respOk.WriteStringAsync($"File {fileName} uploaded successfully!");
        return respOk;
    }
}
