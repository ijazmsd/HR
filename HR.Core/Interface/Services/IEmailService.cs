using HR.Core.Entities;
using HR.Core.Interface.Base;
using HR.Shared.Enum;

namespace HR.Core.Interface.Services
{
    public interface IEmailService:IAsyncRepository<EmailModel>
    {
        bool SendMail(EmailModel model);
        Task SendEmailsToInvitedMembers(string InvitedMembers, EmailType emailType = EmailType.InvitedMembers);
    }
}
