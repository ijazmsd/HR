using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class PerformanceReviewSpecification : BaseSpecification<PerformanceReview>
    {
        public PerformanceReviewSpecification(Expression<Func<PerformanceReview, bool>> criteria) : base(criteria)
        {

        }

    }
}
