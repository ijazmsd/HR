using Microsoft.AspNetCore.Http;

namespace HR.Shared.Request.UploadFile
{
    public class UploadFileRequest
    {
        public IEnumerable<IFormFile>? Files { get; set; }
        public string? FolderName { get; set; }
    }
}
