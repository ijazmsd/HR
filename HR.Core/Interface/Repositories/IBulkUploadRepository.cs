using HR.Shared.Request.DownloadExcel;
using HR.Shared.Response.Shared;
using System.Data;
using System.Numerics;

namespace HR.Core.Interface.Repositories
{
    public interface IBulkUploadRepository
    {
        Task<SharedResponse> ProcessFile(Stream stream, string feature, int ImportedBy);
        DataTable GetDataTableFromSpreadsheet(Stream MyExcelStream, bool ReadOnly);
        Task<DataTable> GetColumnsByFeature(string feature);
        Task<DataTable> GetDataTableByFeatureForDownloadData(DownloadExcelRequest downloadExcelRequest, int userId);
    }
}
