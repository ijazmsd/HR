using HR.Core.Entities;
using HR.Shared.Enum;
using HR.Shared.Extentions;
using System.Net.Mail;
using System.Net;
using HR.Infrastructure.Data.Context;
using HR.Core.Interface.Services;
using HR.Infrastructure.Data.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Services
{
    public class EmailService : EFRepository<EmailModel>, IEmailService
    {

        private readonly HRDbContext _dbContext;

        public EmailService(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }


        public bool SendMail(EmailModel model)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
                var EmailConfiguration = _dbContext.EmailConfigurations.Where(e => e.Id == model.ConfigurationID).FirstOrDefault();
                if (EmailConfiguration == null)
                    return false;

                //string MailAddress = EmailConfiguration.MailAddress;
                string MailAddress = EmailConfiguration.MailAddress;
                string MailPass = EmailConfiguration.MailPass;
                string MailSmtp = EmailConfiguration.MailSmtp;
                int Port = EmailConfiguration.Port;

                MailAddress senderadress = new MailAddress(MailAddress);
                MailMessage theMailMessage = new MailMessage(MailAddress, model.Receiver);

                theMailMessage.Body = model.Body;
                theMailMessage.Subject = model.Subject;
                SmtpClient theClient = new SmtpClient(MailSmtp);
                theClient.UseDefaultCredentials = false;

                NetworkCredential theCredential = new NetworkCredential(MailAddress, MailPass);
                theClient.Credentials = theCredential;
                theClient.Timeout = 10000000;
                theClient.Port = Port;

                theClient.EnableSsl = EmailConfiguration.EnableSsl.ToBoolean();
                theMailMessage.IsBodyHtml = EmailConfiguration.IsBodyHtml.ToBoolean();
                theMailMessage.Priority = model.MailPriority;
                theMailMessage.ReplyToList.Add(senderadress);
                theMailMessage.Sender = senderadress;
                string cc = model.Cc;
                if (!string.IsNullOrEmpty(cc))
                {
                    if (cc.IndexOf(',') > 0)
                    {
                        foreach (string CCAddress in cc.Split(','))
                        {
                            if (CCAddress != "")
                                theMailMessage.CC.Add(CCAddress);
                        }
                    }
                    else
                        theMailMessage.CC.Add(cc);
                }

                string bcc = model.Bcc;
                if (!string.IsNullOrEmpty(bcc))
                {
                    if (bcc.IndexOf(',') > 0)
                    {
                        foreach (string CCAddress in bcc.Split(','))
                        {
                            if (CCAddress != "")
                                theMailMessage.Bcc.Add(CCAddress);
                        }
                    }
                    else
                        theMailMessage.Bcc.Add(bcc);
                }
                theClient.Send(theMailMessage);
                theMailMessage.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task SendEmailsToInvitedMembers(string InvitedMembers, EmailType emailType = EmailType.InvitedMembers)
        {
            if (!InvitedMembers.IsNull())
            {
                EmailMessage emailMessage = await _dbContext.EmailMessages.FirstOrDefaultAsync(x => x.EmailType == (int)emailType);
                EmailModel email = new EmailModel()
                {
                    Subject = emailMessage.Subject,
                    Body = emailMessage.HtmlBody
                };

                if (InvitedMembers.IndexOf(',') > 0)
                {
                    foreach (var memberEmail in InvitedMembers.Split(','))
                    {
                        if (memberEmail.Contains("@"))
                        {
                            email.Receiver = memberEmail;
                            SendMail(email);
                        }
                    }
                }
                else
                {
                    if (InvitedMembers.Contains("@"))
                    {
                        email.Receiver = InvitedMembers;
                        SendMail(email);
                    }
                }
            }
        }
    }
}
