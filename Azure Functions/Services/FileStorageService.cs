using Azure.Storage.Files.Shares;
using Azure;
using Azure.Storage.Files.Shares.Models;
using Microsoft.AspNetCore.Http;

namespace ABCRetailWebApp.Services
{
    public class FileStorageService
    {
        private readonly ShareDirectoryClient _directoryClient;

        public FileStorageService(string connectionString, string shareName)
        {
            // Create the share client
            var share = new ShareClient(connectionString, shareName);
            share.CreateIfNotExists();

            // Get the root directory client
            _directoryClient = share.GetRootDirectoryClient();
        }

        // Upload file from Stream
        public async Task UploadFileAsync(Stream fileStream, string fileName)
        {
            var fileClient = _directoryClient.GetFileClient(fileName);
            await fileClient.CreateAsync(fileStream.Length);
            await fileClient.UploadRangeAsync(new HttpRange(0, fileStream.Length), fileStream);
        }

        // List all files
        public List<string> GetAllFiles()
        {
            return _directoryClient
                .GetFilesAndDirectories()
                .Select(f => f.Name)
                .ToList();
        }
    }

}