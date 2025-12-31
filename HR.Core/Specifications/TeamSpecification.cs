using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class TeamSpecification: BaseSpecification<Team>
    {
        public TeamSpecification(Expression<Func<Team, bool>> criteria) : base(criteria)
        {

        }
    }
}
