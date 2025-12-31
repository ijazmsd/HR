using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class FeaturesApprovalsSpecification : BaseSpecification<FeaturesApprovals>
    {
        public FeaturesApprovalsSpecification(Expression<Func<FeaturesApprovals, bool>> criteria) : base(criteria)
        {

        }

    }
}
