using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Upload;

namespace apitest2.Service
{
    public class GoogleDriveUploaderService
    {
        private readonly DriveService _driveService;
        private readonly string root;
        private readonly string localFilePath;
        private readonly string driveFolderId = "1e1kVdwyctET1Iua7Yq9kP3PUgzE-4mXc";

    public GoogleDriveUploaderService()
        {
            var builder = WebApplication.CreateBuilder();
            var app = builder.Build();
            IWebHostEnvironment env = app.Services.GetRequiredService<IWebHostEnvironment>();
            root = env.ContentRootPath;
            localFilePath = root + "/Media/";

            GoogleCredential credential = CredentialFactory
                .FromFile<ServiceAccountCredential>(root + "/ApiKey/ytcollector-485818-c7a5ab006d96.json")
                .ToGoogleCredential()
                .CreateScoped(DriveService.Scope.Drive);

            _driveService = new DriveService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "SongManager"
            });
        }

        public async void UploadFile(string filePath)
        {
            var uploadTask = UploadFileAsync(filePath);
            await uploadTask;
        }

        private async Task<string> UploadFileAsync(string filePath)
        {
            var fileMetadata = new Google.Apis.Drive.v3.Data.File
            {
                Name = Path.GetFileName(filePath),
                Parents = [ driveFolderId ]
            };
            if (System.IO.File.Exists(localFilePath + fileMetadata.Name)) {
            await using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read);
            
            var request = _driveService.Files.Create(
                fileMetadata,
                stream,
                GetMimeType(localFilePath));
            
            request.Fields = "id";

            var result = await request.UploadAsync();

            if (result.Status != UploadStatus.Completed)
            {
                throw new Exception(
                    $"Upload failed: {result.Exception?.Message}");
            }

            return request.ResponseBody.Id;
            }
            else {
                throw new Exception();
                 }
        }
     private static string GetMimeType(string filePath)
        {
            return Path.GetExtension(filePath).ToLowerInvariant() switch
            {
                ".txt" => "text/plain",
                ".pdf" => "application/pdf",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".csv" => "text/csv",
                ".json" => "application/json",
                ".zip" => "application/zip",
                _ => "application/octet-stream"
            };
        }
    }
}
