using HR.Core.Interface.Base;
using HR.Core.Interface.Repositories;
using HR.Core.Interface.Services;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HR.IoC
{
    public class DependencyContainer
    {
        public static void RegisterApiServices(IServiceCollection services)
        {

            #region Singleton
            services.AddSingleton<IEncryptionService, EncryptionService>();
            #endregion

            #region Scoped
            services.AddScoped<HttpClient>();
            services.AddScoped<IJwtService, JwtService>();
            //services.AddScoped<IArgon2Service, HashingService>();
            //services.AddScoped<ISMSService, SMSService>();
            //services.AddScoped<IEmailService, EmailService>();
            #endregion

        }

        public static void RegisterApiRepositories(IServiceCollection services)
        {
            ServiceProvider provider = services.BuildServiceProvider();
            var loggingDbContext = provider.GetRequiredService<LoggingDbContext>();

            #region Singleton
            services.AddSingleton<IExceptionRepository>(x => new ExceptionRepository(loggingDbContext));
            #endregion

            #region Scoped
            services.AddScoped<IDapper, DapperRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<ICountryRepository, CountryRepository>();
            services.AddScoped<IEmploymentTypeRepository, EmploymentTypeRepository>();
            services.AddScoped<IPayrollRepository, PayrollRepository>();
            services.AddScoped<IPayrollDetailRepository, PayrollDetailRepository>();
            services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            services.AddScoped<IShiftRepository, ShiftRepository>();
            services.AddScoped<ITeamRepository, TeamRepository>();
            services.AddScoped<ITeamEmployeeRepository, TeamEmployeeRepository>();
            services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
            services.AddScoped<ITicketRepository, TicketRepository>();
            services.AddScoped<ITicketFollowerRepository, TicketFollowerRepository>();
            services.AddScoped<ITicketCommentRepository, TicketCommentRepository>();
            services.AddScoped<ITicketAttachmentRepository, TicketAttachmentRepository>();
            services.AddScoped<ITicketCommentAttachmentRepository, TicketCommentAttachmentRepository>();
            services.AddScoped<ISecurityUserRepository, SecurityUserRepository>();
            services.AddScoped<IUserPurchasedModuleRepository, UserPurchasedModuleRepository>();
            services.AddScoped<IPerformanceReviewRepository, PerformanceReviewRepository>();
            services.AddScoped<IFAQRepository, FAQRepository>();
            services.AddScoped<IPerformanceReviewTypeRepository, PerformanceReviewTypeRepository>();
            services.AddScoped<IPerformanceReviewQuestionRepository, PerformanceReviewQuestionRepository>();
            services.AddScoped<IPerformanceReviewAnswerRepository, PerformanceReviewAnswerRepository>();
            services.AddScoped<IPerformanceReviewEmployeeRepository, PerformanceReviewEmployeeRepository>();
            services.AddScoped<ILanguageRepository, LanguageRepository>();
            services.AddScoped<IFeatureRepository, FeatureRepository>();
            services.AddScoped<IFeatureApprovalRepository, FeatureApprovalRepository>();
            services.AddScoped<IFeaturePermissionRepository, FeaturePermissionRepository>();
            services.AddScoped<INotificationSettingRepository, NotificationSettingRepository>();
            services.AddScoped<IGeneralSettingRepository, GeneralSettingRepository>();
            services.AddScoped<IPortfolioRepository, PortfolioRepository>();
            services.AddScoped<IApprovalCycleManagerRepository, ApprovalCycleManagerRepository>();
            services.AddScoped<IGenderRepository, GenderRepository>();
            services.AddScoped<INationalityRepository, NationalityRepository>();
            services.AddScoped<IEmployeeRoleRepository, EmployeeRoleRepository>();
            services.AddScoped<IBulkUploadRepository, BulkUploadRepository>();
            services.AddScoped<IIndustryRepository, IndustryRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IEmailMessageRepository, EmailMessageRepository>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ILeaveBalanceRepository, LeaveBalanceRepository>();
            services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();
            services.AddScoped<IApprovalLeaveWorkflowRepository, ApprovalLeaveWorkflowRepository>();
            services.AddScoped<ITranslationRepository, TranslationRepository>();

            #endregion

        }

    }
}
