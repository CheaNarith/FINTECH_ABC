// using DotNetEnv;
// using Google.Apis.Auth.OAuth2;
// using Google.Apis.Auth.OAuth2.Flows;
// using Google.Apis.Auth.OAuth2.Responses;
// using Google.Apis.Drive.v3;
// using Google.Apis.Services;
// using Google.Apis.Upload;

// namespace FINTECH_PROJECT.Services
// {
//     public class GoogleDriveService
//     {
//         private readonly DriveService _driveService;

//         //! Don't remove this comment
//         // public GoogleDriveService(string jsonCredentials)
//         // {
//         //     GoogleCredential credential = GoogleCredential.FromJson(jsonCredentials).CreateScoped([DriveService.ScopeConstants.DriveFile]);
//         //     _driveService = new DriveService(new BaseClientService.Initializer
//         //     {
//         //         HttpClientInitializer = credential
//         //     });
//         // }
//         //! Dont' remove this comment

//         public GoogleDriveService(string refreshToken)
//         {
//             var clientId = Env.GetString("ClientId");
//             var clientSecret = Env.GetString("ClientSecret");

//             var token = new TokenResponse { RefreshToken = refreshToken };
//             var secrets = new ClientSecrets
//             {
//                 ClientId = clientId,
//                 ClientSecret = clientSecret
//             };

//             var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer { ClientSecrets = secrets });
//             var credential = new UserCredential(flow, "user", token);
//             _driveService = new DriveService(new BaseClientService.Initializer
//             {
//                 HttpClientInitializer = credential,
//                 ApplicationName = "Drive API App"
//             });
//         }

//         public async Task<string> DeleteFileAsync(string? fileId)
//         {
//             if (string.IsNullOrEmpty(fileId)) return "";
//             try
//             {
//                 var request = _driveService.Files.Delete(fileId);
//                 return await request.ExecuteAsync();
//             }
//             catch { }
//             return "";
//         }

//         public async Task<byte[]> DownloadFileAsync(string? fileId)
//         {
//             if (string.IsNullOrEmpty(fileId)) return [];
//             var request = _driveService.Files.Get(fileId);
//             using var ms = new MemoryStream();
//             await request.DownloadAsync(ms);
//             return ms.ToArray();
//         }

//         public async Task<string> ReplaceFileAsync(string? oldFileId, string folderId, IFormFile file, string? fileName = null)
//         {
//             await DeleteFileAsync(oldFileId);
//             return await UploadFileAsync(folderId, file, fileName);
//         }

//         public async Task<string> UploadFileAsync(string folderId, IFormFile file, string? fileName = null)
//         {
//             var fileMetadata = new Google.Apis.Drive.v3.Data.File
//             {
//                 Name = fileName ?? file.FileName,
//                 Parents = [folderId]
//             };

//             using var ms = new MemoryStream();
//             await file.CopyToAsync(ms);

//             var request = _driveService.Files.Create(fileMetadata, ms, file.ContentType);
//             request.Fields = "id";

//             var response = await request.UploadAsync(CancellationToken.None);
//             if (response.Status == UploadStatus.Failed)
//             {
//                 throw new Exception(response.Exception.Message);
//             }
//             return request.ResponseBody.Id;
//         }
//     }
// }