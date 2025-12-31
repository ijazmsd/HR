using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class EmployeeTypeSpecification: BaseSpecification<EmploymentType>
    {
        public EmployeeTypeSpecification(Expression<Func<EmploymentType, bool>> criteria) : base(criteria)
        {

        }

    }
}
