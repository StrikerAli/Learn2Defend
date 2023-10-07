using System.Net.Mail;
using System.Net;
using System.Diagnostics;
using PostmarkDotNet;
using BHW.Common.DTO.PostMarkDTO;
using Newtonsoft.Json;

namespace BHW.Server.Utility
{
    public class EmailServices
    {
        #region Send Email By SMTP
        public static void SendEmail(IConfiguration config, string template, string toMail, string subject)
        {
            try
            {

                // Set up email message
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(config.GetSection("SMTPConfig:MailFrom").Value.ToString());
                msg.To.Add(toMail);
                msg.ReplyToList.Add(new MailAddress(config.GetSection("SMTPConfig:ReplyTo").Value.ToString(), config.GetSection("SMTPConfig:ReplyToName").Value.ToString()));
                msg.Subject = subject;
                msg.Body = template;
                msg.IsBodyHtml = true;
                //msg.Priority = MailPriority.High;
                using (SmtpClient client = new SmtpClient())
                {
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(config.GetSection("SMTPConfig:MailFrom").Value.ToString(), config.GetSection("SMTPConfig:SMTPPass").Value.ToString());
                    client.Host = "smtp.gmail.com";
                    client.Port = 587;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;

                    client.Send(msg);
                }
            }
            catch (SmtpException ex)
            {
                Debug.WriteLine(ex.ToString());
            }

        }
        #endregion
        #region Send Signle Email By Postmark
        public static async Task<PostMarkResponseDTO> SendEmailByPostmark(IConfiguration config, string template, string toMail, string subject)
        {
            PostMarkResponseDTO responseDTO = new();
            try
            {
                PostmarkMessage message = new PostmarkMessage()
                {
                    To = toMail,
                    From = "kaleem@blackhatwing.com",
                    TrackOpens = true,
                    Subject = subject,
                    //TextBody = "Plain Text Body",
                    HtmlBody = template,
                    //Tag = "New Year's Email Campaign",
                };
                var client = new PostmarkClient(config.GetSection("SMTPConfig:PostmarkKey").Value.ToString());
                var senderResult = await client.SendMessageAsync(message);
                if (senderResult.Status == PostmarkStatus.Success)
                {
                    responseDTO = new()
                    {
                        MessageId = senderResult.MessageID.ToString(),
                        MessageStatus = senderResult.Message,
                        SentAt = senderResult.SubmittedAt.ToString(),
                        ToEmail = senderResult.To.ToString()
                    };
                }
            }
            catch (Exception ex)
            {

                responseDTO.MessageStatus = ex.ToString();
            }
            return responseDTO;
        }
        #endregion
        #region Send Bulk Emails By Postmark
        public static async Task<List<PostMarkEmailDTO>> SendBulkEmailsByPostmark(IConfiguration config, List<UserEmailDTO> userEmails, string subject)
        {
            List<PostMarkEmailDTO> responseDTO = new();
            List<PostmarkMessage> listMessage = new List<PostmarkMessage>();
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                httpClient.DefaultRequestHeaders.Add("X-Postmark-Server-Token", config.GetSection("SMTPConfig:PostmarkKey").Value.ToString());
                foreach (var user in userEmails)
                {
                    PostmarkMessage message = new PostmarkMessage()
                    {
                        To = user.Email,
                        From = config.GetSection("SMTPConfig:senderEmail").Value.ToString(),
                        TrackOpens = true,
                        Subject = subject,
                        //TextBody = "Plain Text Body",
                        HtmlBody = user.TemplateString,
                        //Tag = "New Year's Email Campaign",
                    };
                    listMessage.Add(message);
                }
                string json = JsonConvert.SerializeObject(listMessage);
                HttpContent httpContent = new StringContent(json);
                HttpResponseMessage httpResponse = await httpClient.PostAsync(config.GetSection("SMTPConfig:BulkSendUrl").Value.ToString(), httpContent);
                if (httpResponse.IsSuccessStatusCode)
                {
                    string responseJson = await httpResponse.Content.ReadAsStringAsync();
                    responseDTO = JsonConvert.DeserializeObject<List<PostMarkEmailDTO>>(responseJson);
                }
            }
            catch (Exception ex)
            {
               Debug.WriteLine(ex.Message);
            }           
            return responseDTO;
        }
        #endregion

    }
}
