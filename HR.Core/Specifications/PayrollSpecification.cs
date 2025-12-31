using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class PayrollSpecification : BaseSpecification<Payroll>
    {
        public PayrollSpecification(Expression<Func<Payroll, bool>> criteria) : base(criteria)
        {

        }

    }
}
