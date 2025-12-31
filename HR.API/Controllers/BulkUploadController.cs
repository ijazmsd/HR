using HR.API.Controllers.Base;
using HR.Core.Interface.Repositories;
using HR.Shared.Common;
using HR.Shared.Extentions;
using HR.Shared.Request.BulkUpload;
using HR.Shared.Request.DownloadExcel;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.Data;

namespace HR.API.Controllers
{
    public class BulkUploadController : ApiBaseController
    {
        private readonly IBulkUploadRepository _bulkUploadRepository;
        public BulkUploadController(IBulkUploadRepository bulkUploadRepository)
        {
            _bulkUploadRepository = bulkUploadRepository;
        }

        [HttpPost("Import")]
        public async Task<ActionResult> Import([FromForm] UploadBulk uploadBulk)
        {
            if (string.IsNullOrWhiteSpace(uploadBulk.Feature))
            {
                return Ok(new SharedResponse(false, 400, $"Feature is required.", null));
            }

            if (uploadBulk.IsNull())
            {
                return Ok(new SharedResponse(false, 400, "Please select documents to upload.", null));
            }

            if (uploadBulk.File != null && uploadBulk.File.Length > 0)
            {
                if (!IsExcelFileValid(uploadBulk.File.OpenReadStream()))
                {
                    return Ok(new SharedResponse(false, 400, "Invalid Excel Format.", null));
                }

                using (var stream = uploadBulk.File.OpenReadStream())
                {
                    SharedResponse response = await _bulkUploadRepository.ProcessFile(stream, uploadBulk.Feature, UserId);
                    return Ok(response);
                }
            }
            else
            {
                return Ok(new SharedResponse(false, 400, "Please select documents to upload.", null));
            }
        }

        [HttpPost("ExportFormat")]
        public async Task<ActionResult> ExportFormat([FromForm] UploadBulk uploadBulk)
        {
            string FileName = Path.Combine(uploadBulk.Module + "ImportFormat_" + uploadBulk.Feature + "_", DateTime.Now.ToString("yyyyMMddhhmmss"), ".xlsx");
            FileName = FileName.Replace("\\", string.Empty);
            FileName = FileName.Replace(" ", string.Empty);
            DataTable dt = await _bulkUploadRepository.GetColumnsByFeature(uploadBulk.Feature);
            try
            {
                using (var package = new ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add(uploadBulk.Feature);

                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        var headercol = ws.Cells[1, i + 1];
                        headercol.Value = dt.Columns[i].ColumnName;
                        headercol.Style.Font.Bold = true;
                        headercol.Style.Font.Size = 11;
                    }

                    using (MemoryStream stream = new MemoryStream())
                    {
                        package.SaveAs(stream);
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", FileName);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost("DownloadExcelData")]
        public async Task<IActionResult> DownloadExcelData([FromForm] DownloadExcelRequest downloadExcelRequest)
        {
            string fileName = "";
            string timestamp = DateTime.Now.ToString("dd-MM-yyyy-ss");

            if (downloadExcelRequest.Feature.Equals(FeatureConstants.Employee))
            {
                fileName = $"Employees_{timestamp}.xlsx";
            }
            else if (downloadExcelRequest.Feature.Equals(FeatureConstants.Attendance))
            {
                fileName = $"Attendance_{timestamp}.xlsx";
            }
            else
            {
                fileName = $"Payroll_{timestamp}.xlsx";
            }

            DataTable dt = await _bulkUploadRepository.GetDataTableByFeatureForDownloadData(downloadExcelRequest, UserId);

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add(downloadExcelRequest.Feature);

                // Write header row
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    ws.Cells[1, i + 1].Value = dt.Columns[i].ColumnName;
                    ws.Cells[1, i + 1].Style.Font.Bold = true;
                    ws.Cells[1, i + 1].Style.Font.Size = 11;
                }

                // Write data rows
                for (int row = 0; row < dt.Rows.Count; row++)
                {
                    for (int col = 0; col < dt.Columns.Count; col++)
                    {
                        ws.Cells[row + 2, col + 1].Value = dt.Rows[row][col].ToString();
                        ws.Cells[row + 2, col + 1].Style.Font.Size = 10;
                    }
                }

                using (var stream = new MemoryStream())
                {
                    package.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        private bool IsExcelFileValid(Stream stream)
        {
            try
            {
                using (var package = new ExcelPackage(stream))
                {
                    return package.Workbook.Worksheets.Count > 0;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
