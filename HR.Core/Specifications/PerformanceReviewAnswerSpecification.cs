using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class PerformanceReviewAnswerSpecification : BaseSpecification<PerformanceReviewAnswer>
    {
        public PerformanceReviewAnswerSpecification(Expression<Func<PerformanceReviewAnswer, bool>> criteria) : base(criteria)
        {

        }

    }
}
