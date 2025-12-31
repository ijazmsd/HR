
using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class ShiftSpecification: BaseSpecification<Shift>
    {
        public ShiftSpecification(Expression<Func<Shift, bool>> criteria) : base(criteria)
        {

        }
    }
}
