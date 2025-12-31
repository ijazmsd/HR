using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Request.Payroll;
using HR.Shared.Response.Payroll;
using HR.Shared.Response.Shared;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class PayrollRepository : EFRepository<Payroll>, IPayrollRepository
    {

        private readonly HRDbContext _dbContext;
        private readonly IUserRepository _userRepository;
        public PayrollRepository(HRDbContext dbContext, IUserRepository userRepository) : base(dbContext)
        {
            _dbContext = dbContext;
            _userRepository = userRepository;
        }

        public async Task<PaginationResponse> GetAll(int UserId, PayrollFilterRequest? payrollFilterRequest)
        {
            var userrole = await _userRepository.GetUser(UserId);
            var role = userrole.Role;

            IQueryable<PayrollResponse> query;

            if (role == "Owner")
            {
                query = from pd in _dbContext.PayrollDetails
                        join p in _dbContext.Payrolls on pd.PayrollID equals p.ID
                        join e in _dbContext.Employees on pd.EmployeeID equals Convert.ToInt32(e.EmployeeId)
                        join er in _dbContext.Roles on e.RoleId equals Convert.ToInt32(er.Id)
                        where  (string.IsNullOrEmpty(payrollFilterRequest.EmployeeName)
                                  || (e.FirstName + " " + e.LastName).Contains(payrollFilterRequest.EmployeeName))
                              && (!payrollFilterRequest.FromDate.HasValue || p.PaymentDate >= payrollFilterRequest.FromDate)
                              && (!payrollFilterRequest.ToDate.HasValue || p.PaymentDate <= payrollFilterRequest.ToDate)

                        orderby p.PaymentDate descending
                        select new PayrollResponse
                        {
                            FullName = e.FirstName + " " + e.LastName,
                            EmployeeId = e.EmployeeId, // Employee ID
                            RollName = er.Name,
                            Email = e.Email,
                            PaymentDate = p.PaymentDate,
                            Salary = pd.Salary,
                            PayrollName = p.PayrollName,
                            PayrollID = p.ID
                        };
            }
            else
            {
                query = from pd in _dbContext.PayrollDetails
                        join p in _dbContext.Payrolls on pd.PayrollID equals p.ID
                        join e in _dbContext.Employees on pd.EmployeeID equals Convert.ToInt32(e.EmployeeId)
                        join er in _dbContext.Roles on e.RoleId equals Convert.ToInt32(er.Id)
                        where    (pd.EmployeeID == UserId || pd.CreatedBy == UserId) // Created by admin or related to employee
                              && (string.IsNullOrEmpty(payrollFilterRequest.EmployeeName)
                                  || (e.FirstName + " " + e.LastName).Contains(payrollFilterRequest.EmployeeName))
                              && (!payrollFilterRequest.FromDate.HasValue || p.PaymentDate >= payrollFilterRequest.FromDate)
                              && (!payrollFilterRequest.ToDate.HasValue || p.PaymentDate <= payrollFilterRequest.ToDate)

                        orderby p.PaymentDate descending
                        select new PayrollResponse
                        {
                            FullName = e.FirstName + " " + e.LastName,
                            EmployeeId = e.EmployeeId, // Employee ID
                            RollName = er.Name,
                            Email = e.Email,
                            PaymentDate = p.PaymentDate,
                            Salary = pd.Salary,
                            PayrollName = p.PayrollName,
                            PayrollID = p.ID
                        };
            }

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(payrollFilterRequest?.PageSize ?? 10));
            var paginatedData = await query.Skip((payrollFilterRequest?.PageNumber - 1 ?? 0) * (payrollFilterRequest?.PageSize ?? 10)).Take(payrollFilterRequest?.PageSize ?? 10).ToListAsync();

            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = payrollFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = payrollFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }

    }
}
