using Hangfire;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Mail;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;

namespace SunExpert.Api.Sunshine.App_Start.Jobs
{
    public class GenEmailWithAttachJob
    {
        public const string QueueName = "email-with-attach";

        public void Process(GenEmailCE genEmail)
        {
            if (genEmail == null || string.IsNullOrWhiteSpace(genEmail.emailTo))
                throw new Exception("Datos de correo inválidos");

            string body = $@"
            <html>
                <body>
                    {genEmail.bodyMail}
                </body>
            </html>";

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            using (var email = new MailMessage("notificaciones@sunshineperu.com", genEmail.emailTo))
            {
                email.Subject = genEmail.subject;
                email.Body = body;
                email.BodyEncoding = Encoding.UTF8;
                email.IsBodyHtml = true;

                var allAttachments = new List<AttachmentFileCE>();
                if (genEmail.attachments != null && genEmail.attachments.Count > 0)
                {
                    allAttachments.AddRange(genEmail.attachments);
                }

                allAttachments = allAttachments
                    .Where(x => x?.attachmentBytes != null && x.attachmentBytes.Length > 0)
                    .GroupBy(x => (x.nameFile ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase)
                    .Select(group => group.First())
                    .ToList();

                var memoryStreams = new List<MemoryStream>();
                try
                {
                    if (allAttachments.Count > 0)
                    {
                        for (int index = 0; index < allAttachments.Count; index++)
                        {
                            var item = allAttachments[index];
                            if (item?.attachmentBytes == null || item.attachmentBytes.Length == 0)
                                continue;

                            var memoryStream = new MemoryStream(item.attachmentBytes);
                            memoryStreams.Add(memoryStream);

                            var attachment = new Attachment(memoryStream, item.nameFile ?? "archivo_sin_nombre");
                            attachment.ContentId = index == 0 ? "AttachmentFile" : $"AttachmentFile_{index}";
                            attachment.ContentDisposition.Inline = true;
                            attachment.ContentDisposition.DispositionType = DispositionTypeNames.Inline;

                            email.Attachments.Add(attachment);
                        }
                    }

                    if (genEmail.attachmentBytes != null && genEmail.attachmentBytes.Length > 0)
                    {
                        var memoryStream = new MemoryStream(genEmail.attachmentBytes);
                        memoryStreams.Add(memoryStream);

                        var attachment = new Attachment(memoryStream, genEmail.nameFile ?? "archivo_sin_nombre");
                        attachment.ContentId = "AttachmentFile";
                        attachment.ContentDisposition.Inline = true;
                        attachment.ContentDisposition.DispositionType = DispositionTypeNames.Inline;

                        email.Attachments.Add(attachment);
                    }

                    MailHelper.SendMail(email);
                }
                finally
                {
                    foreach (var stream in memoryStreams)
                    {
                        stream.Dispose();
                    }
                }
            }
        }

        public static string Enqueue(GenEmailCE genEmail)
        {
            return BackgroundJob.Enqueue<GenEmailWithAttachJob>(
                QueueName,
                job => job.Process(genEmail)
            );
        }
    }
}
