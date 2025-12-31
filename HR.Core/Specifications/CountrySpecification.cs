using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class CountrySpecification : BaseSpecification<Country>
    {
        public CountrySpecification(Expression<Func<Country, bool>> criteria) : base(criteria)
        {

        }

    }
}
