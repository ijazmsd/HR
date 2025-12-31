using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class LanguageSpecification : BaseSpecification<Languages>
    {
        public LanguageSpecification(Expression<Func<Languages, bool>> criteria) : base(criteria)
        {

        }

    }
}
