using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class TicketFollowerSpecification : BaseSpecification<TicketFollower>
    {
        public TicketFollowerSpecification(Expression<Func<TicketFollower, bool>> criteria) : base(criteria)
        {

        }

    }
}
