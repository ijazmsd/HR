using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class NationalitySpecification:BaseSpecification<Nationality>
    {
        public NationalitySpecification(Expression<Func<Nationality, bool>> criteria) : base(criteria)
        {

        }
    }
}
