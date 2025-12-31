using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class TicketCommentSpecification : BaseSpecification<TicketComment>
    {
        public TicketCommentSpecification(Expression<Func<TicketComment, bool>> criteria) : base(criteria)
        {

        }

    }
}
