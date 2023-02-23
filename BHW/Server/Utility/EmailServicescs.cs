using System.Net.Mail;
using System.Net;

namespace BHW.Server.Utility
{
    public class EmailServicescs
    {
        public static void SendEmail(IConfiguration config, string template, string toMail, string subject)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.To.Add(toMail);
                mail.From = new MailAddress(config.GetSection("SMTPConfig:MailFrom").Value.ToString(), config.GetSection("SMTPConfig:MailFromName").Value.ToString());
                mail.ReplyToList.Add(new MailAddress(config.GetSection("SMTPConfig:ReplyTo").Value.ToString(), config.GetSection("SMTPConfig:ReplyToName").Value.ToString()));
                mail.ReplyToList.Add(new MailAddress(config.GetSection("SMTPConfig:ReplyToHelp").Value.ToString(), config.GetSection("SMTPConfig:ReplyToHelpName").Value.ToString()));
                mail.Subject = subject;
                mail.IsBodyHtml = true;
                mail.Body = template;

                SmtpClient smtp = new SmtpClient()
                {
                    Host = config.GetSection("SMTPConfig:Host").Value.ToString(),
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(config.GetSection("SMTPConfig:SMTPUser").Value.ToString(), config.GetSection("SMTPConfig:SMTPPass").Value.ToString()),
                    Port = Convert.ToInt32(config.GetSection("SMTPConfig:Port").Value.ToString()),
                    EnableSsl = true
                };

                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
