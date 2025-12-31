namespace HR.Shared.Request.ApprovalLeaveWorkflow
{
    public class ApprovalLeaveWorkflowRequest
    {
        public long Id { get; set; }
        public long LeaveRequestId { get; set; }
        public int ApprovalStatus { get; set; }// approve status come from UI For Approve 2 and Reject 3
        public string? Comments { get; set; }
    }
}
