using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class GeneralSettingSpecification : BaseSpecification<CrmgeneralSettings>
    {
        public GeneralSettingSpecification(Expression<Func<CrmgeneralSettings, bool>> criteria) : base(criteria)
        {

        }

    }
}
