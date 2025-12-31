using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class FeatureSpecification : BaseSpecification<Features>
    {
        public FeatureSpecification(Expression<Func<Features, bool>> criteria) : base(criteria)
        {

        }

    }
}
