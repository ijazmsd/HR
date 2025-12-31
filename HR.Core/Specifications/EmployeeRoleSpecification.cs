using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class EmployeeRoleSpecification : BaseSpecification<EmployeeRole>
    {
        public EmployeeRoleSpecification(Expression<Func<EmployeeRole, bool>> criteria) : base(criteria)
        {

        }
    }
}
