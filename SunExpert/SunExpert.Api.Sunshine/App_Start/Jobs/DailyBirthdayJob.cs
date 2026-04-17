using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading.Tasks;
using Unity;

namespace SunExpert.Api.Sunshine.App_Start.Jobs
{
    public class DailyBirthdayJob
    {
        IHumanResourceService _humanresourceService;
        public DailyBirthdayJob(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        public void SendBirthdayEmails()
        {
            try
            {
                string date = DateTime.Now.ToString("yyyy-MM-dd");
                //string date = DateTime.Parse("2025-09-22").ToString("yyyy-MM-dd"); //usado para pruebas, setear la variable para cumpleaños
                var wacl = _humanresourceService.HmnWorkerCEBirthdayTodayMail(new HmnWorkerCE { NtpBirthDate = DateTime.Parse(date) });
                ImageHelper imageHelper = new ImageHelper();

                int batchSize = 5; // Tamaño del lote
                int index = 0;

                foreach (var batch in Partition(wacl, batchSize)) // Divide en lotes
                {
                    Parallel.ForEach(batch, item =>
                    {
                        try
                        {
                            string fullName = $"{item.NtpName} {item.NtpPaternalSurname}";
                            byte[] imageBytes = imageHelper.ImageBirthday(item.NtpName, item.NtpPaternalSurname);
                            List<string> emails = _humanresourceService.HmnWorkerCE_BirthdayEmailsToPstID(item.PstID, item.WkrID);
                            if (emails.Count == 0)
                            {
                                Console.WriteLine($"⚠️ No hay correos electrónicos para {item.NtpName}");
                                return; // Si no hay correos, saltar al siguiente
                            }
                            //hacer una lista de correos de prueba
                            List<string> emails_add = new List<string>()
                            {
                                "bienestarsocial@sunshineperu.com",
                                "jpazo@sunshineperu.com",
                                //"jreyes@sunshineperu.com",
                                //"chero1228ma@gmail.com",
                            };

                            //agregar correos 

                            emails.AddRange(emails_add);

                            emails = emails.Distinct().ToList(); // Eliminar duplicados

                            //emails = emails_add; // Usar solo correos de prueba

                            using (MemoryStream memoryStream = new MemoryStream(imageBytes))
                            {
                                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                                var client = new SmtpClient("smtp.gmail.com", 587) //587 gmail 2525 outlook
                                {
                                    Credentials = new NetworkCredential("notificaciones@sunshineperu.com", "vsgu cbho pktp nvsn"),
                                    EnableSsl = true
                                };

                                MailMessage mail = new MailMessage
                                {
                                    From = new MailAddress("notificaciones@sunshineperu.com"),
                                    Subject = $"[SE] Feliz Cumpleaños {item.NtpName} 🎉",
                                    IsBodyHtml = true
                                };

                                // Agregar todos los correos en una sola instancia
                                foreach (var email in emails)
                                {
                                    mail.To.Add(email);
                                }

                                // Adjuntar imagen en memoria
                                string contentId = Guid.NewGuid().ToString();
                                Attachment inline = new Attachment(memoryStream, $"{fullName}.jpg", "image/jpeg")
                                {
                                    ContentId = contentId,
                                    ContentDisposition = { Inline = true, DispositionType = DispositionTypeNames.Inline }
                                };

                                mail.Attachments.Add(inline);

                                // Crear el HTML con la imagen
                                string htmlBody = $@"
                                                <html>
                                                    <body style='font-family: Arial, sans-serif; text-align: center;'>
                                                        <h2>¡Feliz cumpleaños, {fullName}! 🎂🎈</h2>
                                                        <p>Esperamos que tengas un gran día lleno de alegría.</p>
                                                        <img src='cid:{contentId}' alt='Feliz cumpleaños' style='max-width: 100%; height: auto;' />
                                                    </body>
                                                </html>";

                                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, null, "text/html");
                                htmlView.LinkedResources.Add(new LinkedResource(memoryStream, "image/jpeg") { ContentId = contentId });

                                mail.AlternateViews.Add(htmlView);

                                client.Send(mail);
                                Console.WriteLine($"✅ Correo enviado a: {string.Join(", ", emails)}");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"⚠️ Error en el proceso de {item.NtpName}: {ex.Message}");
                            LogHelper.Log(LogTarget.File, ex);
                        }
                    });

                    index++;
                    if (index < wacl.Count / batchSize) // Si aún quedan lotes, esperar 5 seg antes del siguiente
                    {
                        Console.WriteLine("⏳ Esperando 5 segundos antes del próximo lote...");
                        Task.Delay(5000).Wait();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al procesar los correos de cumpleaños: {ex.Message}");
                LogHelper.Log(LogTarget.File, ex);
            }
        }


        // Método para dividir la lista en lotes
        public static IEnumerable<List<T>> Partition<T>(List<T> source, int size)
        {
            for (int i = 0; i < source.Count; i += size)
            {
                yield return source.GetRange(i, Math.Min(size, source.Count - i));
            }
        }


        public static void ExecuteBirthdayJob()
        {
            try
            {
                var container = UnityConfig.GetContainer();

                var job = container.Resolve<DailyBirthdayJob>();

                job.SendBirthdayEmails();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Error en ExecuteBirthdayJob: {ex}");
                LogHelper.Log(LogTarget.File, ex);
            }
        }
    }
}