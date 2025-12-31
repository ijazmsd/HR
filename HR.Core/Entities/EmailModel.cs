using System.Net.Mail;

namespace HR.Core.Entities
{
    public class EmailModel
    {

        public string Receiver { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Cc { get; set; }
        public string Bcc { get; set; }
        public MailPriority MailPriority { get; set; }
        public int ConfigurationID { get; set; } = 1;
        public EmailModel()
        {
            MailPriority = MailPriority.Normal;
        }
    }
}
