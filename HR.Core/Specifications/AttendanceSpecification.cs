using HR.Core.Entities;
using HR.Core.Specifications.Base;
using System.Linq.Expressions;

namespace HR.Core.Specifications
{
    public class AttendanceSpecification : BaseSpecification<Attendance>
    {
        public AttendanceSpecification(Expression<Func<Attendance, bool>> criteria) : base(criteria)
        {

        }

    }
}
