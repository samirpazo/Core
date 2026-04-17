using SunExpert.HumanResource.Domain.Customize;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;

namespace SunExpert.Api.Sunshine.Services
{
    public class HtmlToImageService
    {
        private const string TemplateRelativePath = "Templates\\Recruitment\\WelcomeCandidateTemplate.html";

        public byte[] GenerateWelcomeImage(HmnCandidateProcessWelcomeCE data)
        {
            using (var bitmap = new Bitmap(1400, 900))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var titleFont = new Font("Arial", 42, FontStyle.Bold))
            using (var labelFont = new Font("Arial", 22, FontStyle.Bold))
            using (var valueFont = new Font("Arial", 24, FontStyle.Regular))
            {
                graphics.Clear(Color.White);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                graphics.DrawString("¡Bienvenido(a) a Sunshine!", titleFont, Brushes.Black, new PointF(110, 90));

                graphics.DrawString("Nombre:", labelFont, Brushes.Black, new PointF(110, 260));
                graphics.DrawString(data.FullName ?? string.Empty, valueFont, Brushes.Black, new PointF(330, 258));

                graphics.DrawString("Puesto:", labelFont, Brushes.Black, new PointF(110, 360));
                graphics.DrawString(data.PositionName ?? string.Empty, valueFont, Brushes.Black, new PointF(330, 358));

                var startDateText = data.CprStartDate.HasValue
                    ? data.CprStartDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                    : string.Empty;

                graphics.DrawString("Fecha de inicio:", labelFont, Brushes.Black, new PointF(110, 460));
                graphics.DrawString(startDateText, valueFont, Brushes.Black, new PointF(330, 458));

                graphics.DrawString("Te deseamos muchos éxitos en esta nueva etapa.", valueFont, Brushes.Black, new PointF(110, 620));

                using (var memory = new MemoryStream())
                {
                    bitmap.Save(memory, ImageFormat.Jpeg);
                    return memory.ToArray();
                }
            }
        }

        public string BuildWelcomeEmailBody(HmnCandidateProcessWelcomeCE data, string contentId)
        {
            string html = GetTemplateHtml();
            string startDate = data.CprStartDate.HasValue
                ? data.CprStartDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                : string.Empty;

            html = html.Replace("{{fullName}}", data.FullName ?? string.Empty)
                       .Replace("{{positionName}}", data.PositionName ?? string.Empty)
                       .Replace("{{startDate}}", startDate)
                       .Replace("{{contentId}}", contentId ?? string.Empty);

            return html;
        }

        private string GetTemplateHtml()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TemplateRelativePath);
            if (File.Exists(path))
            {
                return File.ReadAllText(path);
            }

            return @"<html><body style='font-family:Arial,sans-serif;'><h2>Bienvenido(a) {{fullName}}</h2><p>Puesto: {{positionName}}</p><p>Fecha de inicio: {{startDate}}</p><img src='cid:{{contentId}}' alt='Bienvenida' /></body></html>";
        }
    }
}
