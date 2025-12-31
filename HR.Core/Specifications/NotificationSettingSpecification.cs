using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class NotificationSettingSpecification : BaseSpecification<NotificationsSetting>
    {
        public NotificationSettingSpecification(Expression<Func<NotificationsSetting, bool>> criteria) : base(criteria)
        {

        }

    }
}
