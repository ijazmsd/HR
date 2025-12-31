using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class AnnouncementSpecification : BaseSpecification<Announcement>
    {
        public AnnouncementSpecification(Expression<Func<Announcement, bool>> criteria) : base(criteria)
        {

        }

    }
}
