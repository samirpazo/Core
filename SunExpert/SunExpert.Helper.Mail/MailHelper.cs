using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using MailKit;
using MailKit.Net.Imap;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Domain;
using SunExpert.Helper.Service;

namespace SunExpert.Helper.Mail
{
    public static class MailHelper
    {
        private static ParameterSystemCE _parameterDev;
        private static void Initialize()
        {
            if (_parameterDev == null)
            {
                GenParameterSystemService controlParameter = GenParameterSystemService.GetInstanceDev();
                _parameterDev = controlParameter.GetParameters();
                _parameterDev.ReloadParameter = true;
            }

        }
        public static void SendMail(MailMessage mail)
        {
            Initialize();

            using (SmtpClient client = new SmtpClient())
            {
                client.EnableSsl = _parameterDev.SmtpUseSSL == 1;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(_parameterDev.SmtpMail, _parameterDev.SmtpPassword);
                client.Host = _parameterDev.SmtpHost;
                client.Port = _parameterDev.SmtpPort;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;

                client.Send(mail);
                //TODO: ComentarEMAIL
                //Encrypter.Decrypt()
            }
        }

        public static async Task<List<object>> GetEmailsAsync()
        {
            var list = new List<object>();

            using (var client = new ImapClient())
            {
                await client.ConnectAsync("imap.gmail.com", 993, true);

                //client.Authenticate(_parameterDev.SmtpMail, Encrypter.Decrypt(_parameterDev.SmtpPassword));
                await client.AuthenticateAsync("jpazo@sunshineperu.com", "");

                // The Inbox folder is always available on all IMAP servers...
                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadOnly);

                //Console.WriteLine("Total messages: {0}", inbox.Count);
                //Console.WriteLine("Recent messages: {0}", inbox.Recent);

                var end = inbox.Count - 50;
                if (end < 0) end = 0;

                for (int i = inbox.Count - 1; i > end; i--)
                {
                    var message = await inbox.GetMessageAsync(i);
                    //Console.WriteLine("Subject: {0}", message.Subject);
                    list.Add(new { message.MessageId, message.Subject, message.TextBody, From = message.From[0].Name });
                }

                client.Disconnect(true);
            }
            return list;
        }
    }
}
