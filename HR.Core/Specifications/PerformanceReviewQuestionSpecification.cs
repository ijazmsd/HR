using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class PerformanceReviewQuestionSpecification : BaseSpecification<PerformanceReviewQuestion>
    {
        public PerformanceReviewQuestionSpecification(Expression<Func<PerformanceReviewQuestion, bool>> criteria) : base(criteria)
        {

        }

    }
}
