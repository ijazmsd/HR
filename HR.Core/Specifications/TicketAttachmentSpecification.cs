using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class TicketAttachmentSpecification : BaseSpecification<TicketAttachment>
    {
        public TicketAttachmentSpecification(Expression<Func<TicketAttachment, bool>> criteria) : base(criteria)
        {

        }

    }
}
