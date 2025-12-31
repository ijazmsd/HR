using System.ComponentModel.DataAnnotations.Schema;

namespace HR.Shared.Request.Team
{
    public class TeamRequest
    {
        public long ID { get; set; }

        public required string Name { get; set; }

        public required int ShiftID { get; set; }

        public long TeamLeadID { get; set; }

        public required bool IsActive { get; set; }

        public List<int>? SelectedEmployeeId { get; set; }

    }
}
