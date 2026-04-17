using System.Net;
using System.Net.Mail;

namespace SunExpert.Helper.Mail
{
    public static class EmailHelper
    {
        public static void Configuration()
        {
            try
            {
                using (SmtpClient client = new SmtpClient())
                {
                    try
                    {
                        client.EnableSsl = true;
                        client.UseDefaultCredentials = false;
                        client.Credentials = new NetworkCredential("cculupu@sunshineperu.com", "Manzanaverdes*");
                        client.Host = "smtp.gmail.com";
                        client.Port = 587;
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;

                        string body =
                            "<body>" +
                                "<h1>Bienvenido a la esuela pro</h1>" +
                                "<h4>Alumno</h4>" +
                            "</body>";

                        MailMessage mail = new MailMessage();
                        mail.From = new MailAddress("cculupu@sunshineperu.com", "Prueba mail");
                        mail.To.Add(new MailAddress("eduardoculupu@gmail.com"));
                        mail.Subject = "Mensaje de bienvenida";
                        mail.IsBodyHtml = true;
                        mail.Body = body;

                        client.Send(mail);
                    }
                    catch (System.Exception ex)
                    {

                        throw ex;
                    }

                }

                //////string body =
                //////    "<body>" +
                //////        "<h1>Bienvenido a la esuela pro</h1>" +
                //////        "<h4>Alumno</h4>" +
                //////    "</body>";

                //////SmtpClient smtp = new SmtpClient("imap.gmail.com", 110);
                //////smtp.Host = "imap.gmail.com";
                //////smtp.Port = 110;
                //////smtp.Credentials = new NetworkCredential("cculupu@sunshineperu.com", "Manzanaverdes*");
                //////smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                //////smtp.EnableSsl = true;
                //////smtp.UseDefaultCredentials = false;

                //////MailMessage mail = new MailMessage();
                //////mail.From = new MailAddress("cculupu@sunshineperu.com", "Prueba mail");
                //////mail.To.Add(new MailAddress("eduardoculupu@gmail.com"));
                //////mail.Subject = "Mensaje de bienvenida";
                //////mail.IsBodyHtml = true;
                //////mail.Body = body;

                ////////System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //////smtp.Send(mail);

            }
            catch (System.Exception ex)
            {

                throw ex;
            }
        }
    }
}
