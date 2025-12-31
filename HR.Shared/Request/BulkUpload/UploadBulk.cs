using Microsoft.AspNetCore.Http;

namespace HR.Shared.Request.BulkUpload
{
    public class UploadBulk
    {
        public string Module { get; set; }
        public string Feature { get; set; }
        public IFormFile? File { get; set; }
    }
}
