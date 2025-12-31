using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class DepartmentSpecification : BaseSpecification<Department>
    {
        public DepartmentSpecification(Expression<Func<Department, bool>> criteria) : base(criteria)
        {

        }

    }
}
