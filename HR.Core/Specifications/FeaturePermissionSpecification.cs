using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class FeaturesPermissionsSpecification : BaseSpecification<FeaturesPermissions>
    {
        public FeaturesPermissionsSpecification(Expression<Func<FeaturesPermissions, bool>> criteria) : base(criteria)
        {

        }

    }
}
