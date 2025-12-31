namespace HR.Shared.Enum
{
    public enum DBSchema
    {
        hr,
        audit
    }

    public static class Modules
    {
        public static string CRM = "CRM";
        public static string PM = "PM";
        public static string FM = "FM";
        public static string HR = "HR";
        public static string JOB = "JOB";
        public static string SM = "SM";
        public static string Fin = "Fin";
    }

    public enum ModuleIds
    {
        CRM = 1,
        PM,
        FM,
        HR,
        CEM,
        SM,
        Fin,
        All
    }

    public enum AttendanceStatus
    {
        Absent = 0,
        Present = 1,
        OnLeave = 2
    }

    public enum TicketStatus
    {
        New = 0,
        Open = 1,
        ReOpen = 2,
        ToDo = 3,
        InProgress = 4,
        Complete = 5,
        Cancel = 6,
        OnHold = 7,
        Close = 8
    }

    public enum PerformanceReviewStatus
    {
        Initiated = 0,
        SubmittedByEmployee = 1,
        SubmittedByTeamLead = 2,
        CompletedByHR = 3
    }
    public enum FeaturesPermissionStatus
    {
        Active = 1,
        Inactive = 2
    }
    public enum FeaturesApprovalStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
    }
    public enum UserStatus
    {
        Active = 1,
        Inactive = 2
    }
    public enum GeneralSettingStatus
    {
        Active = 1,
        Inactive = 2
    }
    public enum ImageType
    {
        Profile = 1,
        Cover = 2
    }
    public enum RoleStatus
    {
        Active = 1,
        Inactive = 2
    }
    public enum FeatureStatus
    {
        Active = 1,
        Inactive = 2
    }
    public enum EmailType
    {
        SignUp = 1,
        Welcome = 2,
        ForgetPassword = 3,
        InvitedMembers = 4,
        ContactUs = 5,
        PurchaseOrder = 6
    }
    public enum DepartmentStatus
    {
        Active = 1,
        Inactive = 2
    }
    public enum ApprovalCycleStatus
    {
        Active = 1,
        Inactive = 2
    }
    public enum LeaveRequestStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }
    //public enum PriceTypes
    //{
    //    Monthly = 1,
    //    Yearly
    //}
}
