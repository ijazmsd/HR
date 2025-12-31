using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class FAQSpecification : BaseSpecification<FAQ>
    {
        public FAQSpecification(Expression<Func<FAQ, bool>> criteria) : base(criteria)
        {

        }

    }
}
