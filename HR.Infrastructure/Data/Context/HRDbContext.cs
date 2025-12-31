using HR.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace HR.Infrastructure.Data.Context
{
    public class HRDbContext : DbContext
    {

        public HRDbContext(DbContextOptions<HRDbContext> options)
            : base(options)
        {
        }

        #region DbSets

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<EmployeeRole> EmployeeRoles { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<FAQ>FAQs{ get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Nationality> Nationalities { get; set; }
        public DbSet<Gender> Genders { get; set; }
        public DbSet<EmploymentType> EmploymentTypes { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<PayrollDetail> PayrollDetails { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<TeamEmployee> TeamEmployees { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketAttachment> TicketAttachments { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }
        public DbSet<TicketCommentAttachment> TicketCommentAttachments { get; set; }
        public DbSet<TicketFollower> TicketFollowers { get; set; }
        public DbSet<SecurityUsersAnswer> SecurityUsersAnswers { get; set; }
        public DbSet<SecurityQuestions> SecurityQuestions { get; set; }
        public DbSet<UserPurchasedModule> UserPurchasedModules { get; set; }
        public DbSet<PerformanceReview> PerformanceReviews { get; set; }
        public DbSet<PerformanceReviewEmployee> PerformanceReviewEmployees { get; set; }
        public DbSet<PerformanceReviewQuestion> PerformanceReviewQuestions { get; set; }
        public DbSet<PerformanceReviewAnswer> PerformanceReviewAnswers { get; set; }
        public DbSet<PerformanceReviewType> PerformanceReviewTypes { get; set; }
        public DbSet<Languages> Languages { get; set; }
        public DbSet<Features> Features { get; set; }
        public DbSet<FeaturesApprovals> FeaturesApprovalss { get; set; }
        public DbSet<FeaturesPermissions> FeaturesPermissions { get; set; }
        public DbSet<NotificationsSetting> NotificationSettings { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }
        public DbSet<CrmgeneralSettings> GeneralSettings { get; set; }
        public DbSet<ApprovalCycleManagers> ApprovalCycleManagers { get; set; }
        public DbSet<Industry> industries { get; set; }
        public virtual DbSet<EmailConfiguration> EmailConfigurations { get; set; }
        public virtual DbSet<EmailMessage> EmailMessages { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<ApprovalLeaveWorkflow>  approvalLeaveWorkflows{ get; set; }
        public DbSet<LeaveBalance> leaveBalances{ get; set; }
        public DbSet<Translation> Translations{ get; set; }
        #endregion

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            if (!optionsBuilder.IsConfigured)
            {
                //optionsBuilder.UseSqlServer(@"");
            }
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            ConfigureEntities(builder);
        }

        private void ConfigureEntities(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(System.Reflection.Assembly.GetExecutingAssembly());
        }

    }
}
