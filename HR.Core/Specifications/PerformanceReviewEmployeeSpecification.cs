using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class PerformanceReviewEmployeeSpecification : BaseSpecification<PerformanceReviewEmployee>
    {
        public PerformanceReviewEmployeeSpecification(Expression<Func<PerformanceReviewEmployee, bool>> criteria) : base(criteria)
        {

        }

    }
}
