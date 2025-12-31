using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class ApprovalCycleManagerSpecification : BaseSpecification<ApprovalCycleManagers>
    {
        public ApprovalCycleManagerSpecification(Expression<Func<ApprovalCycleManagers, bool>> criteria) : base(criteria)
        {

        }

    }
}
