using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Response.PayrollDetail;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class PayrollDetailRepository : EFRepository<PayrollDetail>, IPayrollDetailRepository
    {

        private readonly HRDbContext _dbContext;

        public PayrollDetailRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PayrollDetailResponse> GetByID(long payrollId)
        {
            var query = from pd in _dbContext.PayrollDetails
                        join e in _dbContext.Employees on pd.EmployeeID equals Convert.ToInt32(e.EmployeeId)
                        join er in _dbContext.EmployeeRoles on  e.RoleId equals Convert.ToInt32(er.ID)
                        join p in _dbContext.Payrolls on pd.PayrollID equals p.ID
                        where pd.ID == payrollId && p.IsDeleted!=true
                        select new PayrollDetailResponse
                        {
                            FullName = e.FirstName + " " + e.LastName,
                            EmployeeID = e.EmployeeId,
                            RollName = er.Name,
                            Email = e.Email,
                            Salary = pd.Salary,
                            PayrollName = p.PayrollName,
                            PaymentDate = p.PaymentDate,
                            PayrollID = p.ID
                        };

            return await query.FirstOrDefaultAsync();
        }
    }
}
