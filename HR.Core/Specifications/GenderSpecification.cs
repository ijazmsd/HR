using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class GenderSpecification:BaseSpecification<Gender>
    {
        public GenderSpecification(Expression<Func<Gender, bool>> criteria) : base(criteria)
        {

        }
    }
}
