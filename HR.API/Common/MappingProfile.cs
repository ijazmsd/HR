using AutoMapper;
using HR.Core.Entities;
using HR.Shared.Request.Announcement;
using HR.Shared.Request.ApprovalCycleManager;
using HR.Shared.Request.ApprovalLeaveWorkflow;
using HR.Shared.Request.Attendance;
using HR.Shared.Request.Country;
using HR.Shared.Request.Department;
using HR.Shared.Request.Emp_oyeeRole;
using HR.Shared.Request.Employee;
using HR.Shared.Request.EmploymentType;
using HR.Shared.Request.FAQ;
using HR.Shared.Request.Feature;
using HR.Shared.Request.FeatureApproval;
using HR.Shared.Request.FeaturePermission;
using HR.Shared.Request.Gender;
using HR.Shared.Request.GeneralSetting;
using HR.Shared.Request.Language;
using HR.Shared.Request.Leave;
using HR.Shared.Request.Nationality;
using HR.Shared.Request.Notification;
using HR.Shared.Request.Payroll;
using HR.Shared.Request.PayrollDetail;
using HR.Shared.Request.PerformanceReview;
using HR.Shared.Request.PerformanceReviewEmployee;
using HR.Shared.Request.Portfolio;
using HR.Shared.Request.Shift;
using HR.Shared.Request.Team;
using HR.Shared.Request.Ticket;
using HR.Shared.Request.TicketAttachment;
using HR.Shared.Request.TicketComment;
using HR.Shared.Request.TicketCommentAttachment;
using HR.Shared.Request.Translation;
using HR.Shared.Request.User;
using System.Reflection;

namespace HR.API.Common
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<EmployeeRequest, Employee>();
            CreateMap<ShiftRequest, Shift>();
            CreateMap<TeamRequest, Team>();
            CreateMap<AccouncementRequest, Announcement>();
            CreateMap<AttendanceRequest, Attendance>();
            CreateMap<PayrollRequest, Payroll>();
            CreateMap<PayrollDetailRequest, PayrollDetail>();
            CreateMap<TicketRequest, Ticket>();
            CreateMap<TicketAttachmentRequest, TicketAttachment>();
            CreateMap<TicketCommentRequest, TicketComment>();
            CreateMap<TicketCommentAttachmentRequest, TicketCommentAttachment>();
            CreateMap<PerformanceReviewRequest, PerformanceReview>();
            CreateMap<DepartmentRequest, Department>();
            CreateMap<PortfolioRequest, Portfolio>();
            CreateMap<NationalityRequest, Nationality>();
            CreateMap<LanguageRequest, Languages>();
            CreateMap<GenderRequest, Gender>();
            CreateMap<FeatureRequest, Features>();
            CreateMap<FeaturePermissionRequest, FeaturesPermissions>();
            CreateMap<FeatureApprovalRequest, FeaturesApprovals>();
            CreateMap<CountryRequest, Country>();
            CreateMap<EmploymentTypeRequest, EmploymentType>();
            CreateMap<PerformanceReviewEmployeeRequest, PerformanceReviewEmployee>();
            CreateMap<EmployeeRoleRequest, EmployeeRole>();
            CreateMap<GeneralSettingRequest, CrmgeneralSettings>();
            CreateMap<NotificationRequest, NotificationsSetting>();
            CreateMap<UserRequest, User>();
            CreateMap<FAQRequest, FAQ>();
            CreateMap<ApprovalCycleManagerRequest, ApprovalCycleManagers>();
            CreateMap<EmployeeLeaveRequest,LeaveRequest > ();
            CreateMap<ApprovalLeaveWorkflowRequest, ApprovalLeaveWorkflow> ();
            CreateMap<TranslationRequest, Translation> ();
        }

        private void ApplyMappingsFromAssembly(Assembly assembly)
        {
            var types = assembly.GetExportedTypes()
                .Where(t => t.GetInterfaces().Any(i =>
                    i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMapFrom<>)))
                .ToList();
            foreach (var type in types)
            {
                var instance = Activator.CreateInstance(type);
                var methodInfo = type.GetMethod("Mapping")
                    ?? type.GetInterface("IMapFrom`1").GetMethod("Mapping");
                methodInfo?.Invoke(instance, new object[] { this });
            }
        }

    }
}
