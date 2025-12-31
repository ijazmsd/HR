using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class PerformanceReviewTypeSpecification : BaseSpecification<PerformanceReviewType>
    {
        public PerformanceReviewTypeSpecification(Expression<Func<PerformanceReviewType, bool>> criteria) : base(criteria)
        {

        }

    }
}
