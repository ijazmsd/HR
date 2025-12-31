using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{

    public class EmployeeTeamSpecification: BaseSpecification<TeamEmployee>
    {
        public EmployeeTeamSpecification(Expression<Func<TeamEmployee, bool>> criteria) : base(criteria)
        {

        }
    }
}
