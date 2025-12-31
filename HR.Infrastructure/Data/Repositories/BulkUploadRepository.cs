using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Shared.Common;
using HR.Shared.Extentions;
using HR.Shared.Request.DownloadExcel;
using HR.Shared.Response.Attendance;
using HR.Shared.Response.Employee;
using HR.Shared.Response.Payroll;
using HR.Shared.Response.Shared;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Data;

namespace HR.Infrastructure.Data.Repositories
{
    public class BulkUploadRepository : IBulkUploadRepository
    {
        private readonly HRDbContext _dbContext;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IPayrollRepository _payRollRepository;
        private readonly IPayrollDetailRepository _payDetailRepository;
        private readonly IAttendanceRepository _attendanceRepository;

        public BulkUploadRepository(HRDbContext dbContext, IEmployeeRepository employeeRepository,
            IPayrollRepository payRollRepository,
            IPayrollDetailRepository payDetailRepository,
            IAttendanceRepository attendanceRepository)
        {
            _dbContext = dbContext;
            _employeeRepository = employeeRepository;
            _payRollRepository = payRollRepository;
            _payDetailRepository = payDetailRepository;
            _attendanceRepository = attendanceRepository;
        }

        public async Task<DataTable> GetDataTableByFeatureForDownloadData(DownloadExcelRequest downloadExcelRequest, int userId)
        {
            DataTable dt = new DataTable();

            if (downloadExcelRequest.Feature.Equals(FeatureConstants.Employee))
            {
                var query = (from emp in _dbContext.Employees
                             join d in _dbContext.Departments on emp.DepartmentId equals d.Id into deptJoin
                             from dept in deptJoin.DefaultIfEmpty()
                             join empt in _dbContext.EmploymentTypes on emp.EmploymentTypeId equals empt.Id into emptJoin
                             from empt in emptJoin.DefaultIfEmpty()
                             join g in _dbContext.Genders on emp.GenderId equals g.Id into genderJoin
                             from gender in genderJoin.DefaultIfEmpty()
                             join n in _dbContext.Nationalities on emp.NationalityId equals n.Id into nationalityJoin
                             from nationality in nationalityJoin.DefaultIfEmpty()
                             where emp.ModuleId == downloadExcelRequest.ModuleId && emp.CreatedBy == userId
                             select new EmployeeResponse
                             {
                                 FirstName = emp.FirstName,
                                 LastName = emp.LastName,
                                 FullName = emp.FirstName + " " + emp.LastName,
                                 Email = emp.Email,
                                 Address = emp.Address,
                                 DateofBirth = emp.DateofBirth,
                                 JoinedDate = emp.JoinedDate,
                                 EmployeeId = emp.EmployeeId,
                                 Position = emp.Position,
                                 Region = emp.Region,
                                 IsActive = emp.IsActive,
                                 EmployeeType = empt.EmployeeType,
                                 GenderName = gender.GenderName,
                                 NationalityName = nationality.NationalityName
                             });

                dt = ConvertToDataTable(await query.ToListAsync());
            }
            else if (downloadExcelRequest.Feature.Equals(FeatureConstants.Attendance))
            {
                var query = (from emp in _dbContext.Employees
                             join att in _dbContext.Attendances on Convert.ToInt32(emp.EmployeeId) equals att.EmployeeID
                             where (emp.ModuleId == downloadExcelRequest.ModuleId && att.CreatedBy == userId)
                               && (emp.IsActive == true)
                             select new AttendanceResponse
                             {
                                 ID = att.ID,
                                 FullName = emp.FirstName + " " + emp.LastName,
                                 AttendanceDate = att.Date,
                                 AttendanceStatus = att.AttendanceStatus,
                                 ClockIn = att.ClockIn,
                                 ClockOut = att.ClockOut,
                             });
                dt = ConvertToDataTable(await query.ToListAsync());
            }
            else if (downloadExcelRequest.Feature.Equals(FeatureConstants.Payroll))
            {
                var query = (from pd in _dbContext.PayrollDetails
                             join p in _dbContext.Payrolls on pd.PayrollID equals p.ID
                             join e in _dbContext.Employees on pd.EmployeeID equals Convert.ToInt32(e.EmployeeId)
                             join er in _dbContext.EmployeeRoles on e.RoleId equals Convert.ToInt32(er.ID)
                             where (e.ModuleId == downloadExcelRequest.ModuleId && p.CreatedBy == userId)
                                 && p.IsDeleted == false
                             orderby p.PaymentDate descending
                             select new PayrollResponse
                             {
                                 FullName = e.FirstName + " " + e.LastName,
                                 EmployeeId = e.EmployeeId,//Employee ID
                                 RollName = er.Name,
                                 Email = e.Email,
                                 PaymentDate = p.PaymentDate,
                                 Salary = pd.Salary,
                                 PayrollName = p.PayrollName,
                                 PayrollID = p.ID
                             });
                dt = ConvertToDataTable(await query.ToListAsync());
            }

            return dt;
        }
        public static DataTable ConvertToDataTable<T>(IList<T> data)
        {
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            return table;
        }
        public async Task<SharedResponse> ProcessFile(Stream stream, string feature, int ImportedBy)
        {
            try
            {
                DataTable dt = GetDataTableFromSpreadsheet(stream, false);
                if (!ValidateHeaders(dt, feature))
                {
                    return new SharedResponse(false, 400, "Invalid file headers.");
                }

                if (dt.Rows.Count == 0)
                {
                    return new SharedResponse(false, 400, "No data found in the file.");
                }

                foreach (DataRow dr in dt.Rows)
                {
                    if (feature.Equals(FeatureConstants.Employee))
                    {
                        Employee employee = new Employee();
                        employee.FirstName = dr["FirstName"].ToString().Trim();
                        employee.LastName = dr["LastName"].ToString().Trim();
                        employee.GenderId = int.TryParse(dr["GenderID"].ToString().Trim(), out int genderId) ? genderId : (int?)null;
                        employee.Email = dr["Email"].ToString().Trim();
                        employee.DateofBirth = DateTime.TryParse(dr["DateofBirth"].ToString().Trim(), out DateTime dob) ? dob : (DateTime?)null;
                        employee.JoinedDate = DateTime.TryParse(dr["JoinedDate"].ToString().Trim(), out DateTime joinedDate) ? joinedDate : (DateTime?)null;
                        employee.MartialStatus = dr["MartialStatus"].ToString().Trim();
                        employee.NationalityId = int.TryParse(dr["NationalityId"].ToString().Trim(), out int nationalityId) ? nationalityId : (int?)null;
                        employee.Phone = dr["Phone"].ToString().Trim();
                        employee.Address = dr["Address"].ToString().Trim();
                        employee.NationalId = dr["NationalId"].ToString().Trim();
                        employee.JobTitle = dr["JobTitle"].ToString().Trim();
                        employee.EmploymentTypeId = int.TryParse(dr["EmploymentTypeID"].ToString().Trim(), out int employmentTypeId) ? employmentTypeId : (int?)null;
                        employee.Eductaion = dr["Eductaion"].ToString().Trim();
                        employee.DepartmentId = int.TryParse(dr["DepartmentID"].ToString().Trim(), out int departmentId) ? departmentId : (int?)null;
                        employee.ManagerId = int.TryParse(dr["ManagerId"].ToString().Trim(), out int managerId) ? managerId : (int?)null;
                        employee.EmployeeId = dr["EmployeeId"].ToString().Trim();
                        employee.ModuleId = int.TryParse(dr["ModuleId"].ToString().Trim(), out int moduleId) ? moduleId : (int?)null;
                        employee.IsActive = bool.TryParse(dr["IsActive"].ToString().Trim(), out bool isActive) && isActive;
                        employee.EndofProbation = DateTime.TryParse(dr["EndofProbation"].ToString().Trim(), out DateTime endOfProbation) ? endOfProbation : (DateTime?)null;
                        employee.RoleId = int.TryParse(dr["RoleId"].ToString().Trim(), out int roleId) ? roleId : (int?)null;
                        employee.CreatedBy = ImportedBy;
                        employee.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                        employee.Position = dr["Position"].ToString().Trim(); 
                        await _employeeRepository.AddAsync(employee);
                    }
                    else if (feature.Equals(FeatureConstants.Payroll))
                    {
                        DateTime baseDate = new DateTime(1900, 1, 1);
                        Payroll payroll = new Payroll
                        {
                            PayrollName = dr["PayrollName"].ToString().Trim(),
                            PaymentDate = double.TryParse(dr["PaymentDate"].ToString().Trim(), out double clockInSerial) ? baseDate.AddDays(clockInSerial - 2) : DateTime.MinValue,
                            CreatedBy = ImportedBy,
                            CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time")
                        };

                        await _payRollRepository.AddAsync(payroll);
                        PayrollDetail payrollDetail = new PayrollDetail
                        {
                            PayrollID = payroll.ID,
                            EmployeeID = int.TryParse(dr["EmployeeID"].ToString().Trim(), out int employeeId) ? employeeId : 0,
                            Salary = decimal.TryParse(dr["Salary"].ToString().Trim(), out decimal salary) ? salary : 0,
                            CreatedBy = ImportedBy,
                            CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time")
                        };

                        await _payDetailRepository.AddAsync(payrollDetail);
                    }

                    else if (feature.Equals(FeatureConstants.Attendance))
                    {
                        DateTime baseDate = new DateTime(1900, 1, 1);

                        Attendance attendance = new Attendance
                        {
                            EmployeeID = int.TryParse(dr["EmployeeID"].ToString().Trim(), out int employeeId) ? employeeId : 0,
                            Date = double.TryParse(dr["Date"].ToString().Trim(), out double dateSerial) ? baseDate.AddDays(dateSerial - 2) : DateTime.MinValue,
                            ClockIn = double.TryParse(dr["ClockIn"].ToString().Trim(), out double clockInSerial) ? baseDate.AddDays(clockInSerial - 2) : DateTime.MinValue,
                            ClockOut = double.TryParse(dr["ClockOut"].ToString().Trim(), out double clockOutSerial) ? baseDate.AddDays(clockOutSerial - 2) : DateTime.MinValue,
                            AttendanceStatus = int.TryParse(dr["AttendanceStatus"].ToString().Trim(), out int attendanceStatus) ? attendanceStatus : 0,
                            CreatedBy = ImportedBy,
                            CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time")
                        };

                        await _attendanceRepository.AddAsync(attendance);
                    }



                }

                return new SharedResponse(true, 200, "Success");
            }
            catch (Exception ex)
            {

                return new SharedResponse(false, 500, "An error occurred while processing the file.");
            }
        }
        private readonly Dictionary<string, List<string>> expectedHeaders = new Dictionary<string, List<string>>
 {
      { FeatureConstants.Employee, new List<string>  {
             "FirstName", "LastName", "GenderId", "Email", "DateofBirth", "JoinedDate",
             "MartialStatus", "NationalityId", "Phone",  "Address",
            "NationalId", "JobTitle", "EmploymentTypeId", "Eductaion", "DepartmentId",
            "ManagerId", "EmployeeId",
            "ModuleId",   "EndofProbation", "RoleId","Position","IsActive",
             } },
     { FeatureConstants.Attendance, new List<string> { "EmployeeID", "Date", "ClockIn", "ClockOut", "AttendanceStatus",}},
     { FeatureConstants.Payroll, new List<string> {   "PayrollName", "PaymentDate","EmployeeID","Salary", } },

 };

        private bool ValidateHeaders(DataTable dataTable, string feature)
        {
            if (expectedHeaders.TryGetValue(feature, out var expectedFeatureHeaders))
            {
                var actualHeaders = dataTable.Columns.Cast<DataColumn>().Select(column => column.ColumnName).ToList();
                return expectedFeatureHeaders.SequenceEqual(actualHeaders);
            }

            return false;
        }
        public DataTable GetDataTableFromSpreadsheet(Stream MyExcelStream, bool ReadOnly)
        {
            DataTable dt = new DataTable();
            using (SpreadsheetDocument sDoc = SpreadsheetDocument.Open(MyExcelStream, ReadOnly))
            {
                WorkbookPart workbookPart = sDoc.WorkbookPart;
                IEnumerable<Sheet> sheets = sDoc.WorkbookPart.Workbook.GetFirstChild<Sheets>().Elements<Sheet>();
                string relationshipId = sheets.First().Id.Value;
                WorksheetPart worksheetPart = (WorksheetPart)sDoc.WorkbookPart.GetPartById(relationshipId);
                Worksheet workSheet = worksheetPart.Worksheet;
                SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                IEnumerable<Row> rows = sheetData.Descendants<Row>();

                foreach (Cell cell in rows.ElementAt(0))
                {
                    dt.Columns.Add(GetCellValue(sDoc, cell));
                }

                foreach (Row row in rows)
                {
                    DataRow tempRow = dt.NewRow();

                    for (int i = 0; i < row.Descendants<Cell>().Count(); i++)
                    {
                        Cell cell = row.Descendants<Cell>().ElementAt(i);
                        int actualCellIndex = CellReferenceToIndex(cell);
                        tempRow[actualCellIndex] = GetCellValue(sDoc, cell);
                    }

                    dt.Rows.Add(tempRow);
                }
            }
            dt.Rows.RemoveAt(0);
            return dt;
        }

        private int CellReferenceToIndex(Cell cell)
        {
            int index = 0;
            string reference = cell.CellReference.ToString().ToUpper();
            foreach (char ch in reference)
            {
                if (Char.IsLetter(ch))
                {
                    int value = (int)ch - (int)'A';
                    index = (index == 0) ? value : ((index + 1) * 26) + value;
                }
                else
                {
                    return index;
                }
            }
            return index;
        }
        private string GetCellValue(SpreadsheetDocument document, Cell cell)
        {
            SharedStringTablePart stringTablePart = document.WorkbookPart.SharedStringTablePart;
            string value = (cell.CellValue != null) ? cell.CellValue.InnerXml : string.Empty;
            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                return stringTablePart.SharedStringTable.ChildElements[value.ToInt32()].InnerText;
            }
            else
            {
                return value;
            }
        }
        public async Task<DataTable> GetColumnsByFeature(string feature)
        {
            DataTable dt = new DataTable();
            if (feature.Equals(FeatureConstants.Employee))
            {

                dt.Columns.Add("FirstName");
                dt.Columns.Add("LastName");
                dt.Columns.Add("GenderId");
                dt.Columns.Add("Email");
                dt.Columns.Add("DateofBirth");
                dt.Columns.Add("JoinedDate");
                dt.Columns.Add("MartialStatus");
                dt.Columns.Add("NationalityId");
                dt.Columns.Add("Phone");
                dt.Columns.Add("Address");
                dt.Columns.Add("NationalId");
                dt.Columns.Add("JobTitle");
                dt.Columns.Add("EmploymentTypeId");
                dt.Columns.Add("Eductaion");
                dt.Columns.Add("DepartmentId");
                dt.Columns.Add("ManagerId");
                dt.Columns.Add("EmployeeId");
                dt.Columns.Add("ModuleId");
                dt.Columns.Add("EndofProbation");
                dt.Columns.Add("RoleId");
                dt.Columns.Add("Position");
                dt.Columns.Add("IsActive");
            }
            else if (feature.Equals(FeatureConstants.Attendance))
            {
                dt.Columns.Add("EmployeeID");
                dt.Columns.Add("Date");
                dt.Columns.Add("ClockIn");
                dt.Columns.Add("ClockOut");
                dt.Columns.Add("AttendanceStatus");
            }
            else if (feature.Equals(FeatureConstants.Payroll))
            {
                dt.Columns.Add("PayrollName");
                dt.Columns.Add("PaymentDate");
                dt.Columns.Add("EmployeeID");
                dt.Columns.Add("Salary");
            }
            return dt;
        }

    }
}
