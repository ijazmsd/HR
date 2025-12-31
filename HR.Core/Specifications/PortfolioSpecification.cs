using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class PortfolioSpecification : BaseSpecification<Portfolio>
    {
        public PortfolioSpecification(Expression<Func<Portfolio, bool>> criteria) : base(criteria)
        {

        }

    }
}
