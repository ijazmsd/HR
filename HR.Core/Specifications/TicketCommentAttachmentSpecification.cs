using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class TicketCommentAttachmentSpecification : BaseSpecification<TicketCommentAttachment>
    {
        public TicketCommentAttachmentSpecification(Expression<Func<TicketCommentAttachment, bool>> criteria) : base(criteria)
        {

        }

    }
}
