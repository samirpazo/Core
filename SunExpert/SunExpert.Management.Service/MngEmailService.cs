using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using SunExpert.Helper.Mail;

namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        public bool SendWebFormEmail(string subject, string bodyMail, string emailTo, string attachmentBytes = null, string nameFile = null)
        {
            try
            {
                // Crear el mensaje de correo
                MailMessage mail = new MailMessage
                {
                    From = new MailAddress("notificaciones@sunshineperu.com", "Formulario Web Sunshine"),
                    To = { emailTo },
                    Subject = subject,
                    IsBodyHtml = true,
                    Body = bodyMail
                };

                if (!string.IsNullOrEmpty(attachmentBytes) && !string.IsNullOrEmpty(nameFile))
                {
                    try
                    {
                        byte[] fileBytes = Convert.FromBase64String(attachmentBytes);
                        MemoryStream ms = new MemoryStream(fileBytes);
                        Attachment attachment = new Attachment(ms, nameFile);
                        mail.Attachments.Add(attachment);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error procesando archivo adjunto: {ex.Message}");
                    }
                }

                MailHelper.SendMail(mail);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enviando correo del formulario web: {ex.Message}");
                throw;
            }
        }
    }
}
