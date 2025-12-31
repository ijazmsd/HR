using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class PayrollDetailSpecification : BaseSpecification<PayrollDetail>
    {
        public PayrollDetailSpecification(Expression<Func<PayrollDetail, bool>> criteria) : base(criteria)
        {

        }

    }
}
