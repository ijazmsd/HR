using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Transfer;
using HR.API.Controllers.Base;
using HR.Shared.Request.UploadFile;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class FileUploadController : ApiBaseController
    {
        private readonly IAmazonS3 _s3Client;
        private readonly IConfiguration _configuration;
        public FileUploadController(IConfiguration configuration)
        {
            _configuration = configuration;
            _s3Client = new AmazonS3Client(new BasicAWSCredentials(_configuration["AWS:AccessKey"], _configuration["AWS:SecretKey"]), Amazon.RegionEndpoint.GetBySystemName(_configuration["AWS:Region"]));
        }

        [HttpPost("UploadFiles")]
        [AllowAnonymous]
        public async Task<IActionResult> UploadFiles([FromForm] UploadFileRequest uploadFileRequest)
        {
            try
            {
                var bucketName = _configuration["S3Bucket:BucketName"];

                if (uploadFileRequest.Files != null && uploadFileRequest.Files.Any())
                {
                    var allowedExtensions = new HashSet<string> { ".jpg", ".jpeg", ".png", ".pdf", ".doc", ".docx", ".xls", ".xlsx" };
                    var uploadedFilePaths = new List<string>();

                    foreach (var file in uploadFileRequest.Files)
                    {
                        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (!allowedExtensions.Contains(fileExtension))
                        {
                            return Ok(new { success = false, message = $"File extension {fileExtension} is not allowed." });
                        }

                        var fileName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{DateTime.Now:yyyyMMddHHmmssffff}{fileExtension}";
                        var basePath = Path.Combine(uploadFileRequest.FolderName, fileName).Replace("\\", "/");

                        using (var fileStream = file.OpenReadStream())
                        {
                            var uploadRequest = new TransferUtilityUploadRequest
                            {
                                InputStream = fileStream,
                                BucketName = bucketName,
                                Key = basePath,
                                CannedACL = S3CannedACL.PublicRead
                            };

                            var fileTransferUtility = new TransferUtility(_s3Client);
                            await fileTransferUtility.UploadAsync(uploadRequest);
                        }

                        var fileUrl = $"https://{bucketName}.s3.{_configuration["AWS:Region"]}.amazonaws.com/{basePath}";
                        uploadedFilePaths.Add(fileUrl);
                    }

                    return Ok(new { success = true, message = "Files uploaded successfully.", files = uploadedFilePaths });
                }
                else
                {
                    return Ok(new { success = false, message = "Please select documents to upload." });
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }
}

