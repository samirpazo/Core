using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;

namespace SunExpert.Helper.Plugin
{
    public class ImageHelper
    {
        private static readonly string BaseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string ImagePath = Path.Combine(BaseDirectory, "Images", "bday");
        private static readonly string FontPath = Path.Combine(ImagePath, "fonts");
        private static readonly string[] FontFiles = { "BonheurRoyale-Regular.ttf", "ArimaMadurai-Medium.ttf" };

        private Font LoadCustomFont(string fontFile, float fontSize)
        {
            string fontFilePath = Path.Combine(FontPath, fontFile);
            PrivateFontCollection fontCollection = new PrivateFontCollection();
            fontCollection.AddFontFile(fontFilePath);
            return new Font(fontCollection.Families[0], fontSize);
        }

        public byte[] ImageBirthday(string name, string lastName)
        {
            Random random = new Random();
            string[] folders = { "1", "2", "3" };
            string selectedFolder = folders[random.Next(folders.Length)];

            string folderPath = Path.Combine(ImagePath, selectedFolder);
            string[] images = Directory.GetFiles(folderPath, "*.jpg");

            if (images.Length == 0)
                throw new FileNotFoundException("No se encontraron imágenes en la carpeta seleccionada.");

            string selectedImage = images[random.Next(images.Length)];
            string fileName = Path.GetFileNameWithoutExtension(selectedImage);

            string[] parameters = fileName.Split('_');
            if (parameters.Length < 9) throw new Exception("Formato de nombre de imagen incorrecto.");

            int posX = int.Parse(parameters[0]);                        // - Eje X
            int posY = int.Parse(parameters[1]);                        // - Eje Y
            float rotationAngle = float.Parse(parameters[2]);           // - Angulo de Rotación
            float fontSize = float.Parse(parameters[3]);                // - Tamaño de Fuente
            float lineHeight = float.Parse(parameters[4]);              // - Separación entre texto horizontales
            int fontIndex = int.Parse(parameters[5]);                   // - Que fuente usar de las 
            string hexColor = parameters[6];                            // - Color de la Fuente de FontFiles = { "BonheurRoyale-Regular.ttf", "ArimaMadurai-Medium.ttf" };
            int numLines = int.Parse(parameters[7]);                    // - Numero de Lineas
            int center = int.Parse(parameters[8]);                      // - Si el texto va centrado en la imagen, no considerara el eje X, solo el Y

            string fontFile = FontFiles[Math.Min(fontIndex - 1, FontFiles.Length - 1)];
            Color fontColor = ColorTranslator.FromHtml("#" + hexColor);

            using (Image image = Image.FromFile(selectedImage))
            using (Bitmap bitmap = new Bitmap(image))
            using (Graphics g = Graphics.FromImage(bitmap))
            using (Brush brush = new SolidBrush(fontColor))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                Font font = LoadCustomFont(fontFile, fontSize); // Declaro font antes del ajuste de tamaño

                try
                {
                    // Ajustar el tamaño de la fuente si el texto es muy largo
                    SizeF textSize = g.MeasureString($"{name} {lastName}", font);

                    fontSize -= 5;
                    while (textSize.Width > bitmap.Width - 40 && fontSize > 10)
                    {
                        fontSize -= 2;
                        font.Dispose(); // Liberamos el anterior antes de reasignarlo
                        font = LoadCustomFont(fontFile, fontSize);
                        textSize = g.MeasureString($"{name} {lastName}", font);
                    }

                    // Si el texto debe centrarse en X, recalculamos posX
                    if (center == 1)
                    {
                        posX = (bitmap.Width - (int)textSize.Width) / 2;
                        posY += 23; // Mueve el texto más abajo
                    }
                    else
                    {
                        posY += 28;
                        posX -= 13;
                    }
                    g.TranslateTransform(posX, posY);
                    g.RotateTransform(rotationAngle);

                    if (numLines == 1)
                    {
                        g.DrawString($"{name} {lastName}", font, brush, 0, 0);
                    }
                    else
                    {
                        List<string> lines = new List<string>();
                        string[] words = name.Split(' ');
                        string currentLine = "";

                        foreach (var word in words)
                        {
                            string testLine = (currentLine == "") ? word : currentLine + " " + word;
                            SizeF testSize = g.MeasureString(testLine, font);

                            if (testSize.Width > bitmap.Width - 40)
                            {
                                lines.Add(currentLine);
                                currentLine = word;
                            }
                            else
                            {
                                currentLine = testLine;
                            }
                        }

                        if (!string.IsNullOrEmpty(currentLine))
                            lines.Add(currentLine);

                        for (int i = 0; i < lines.Count; i++)
                        {
                            g.DrawString(lines[i], font, brush, 0, i * lineHeight);
                        }

                        g.DrawString(lastName, font, brush, 0, lines.Count * lineHeight);
                    }

                    g.ResetTransform();
                }
                finally
                {
                    font.Dispose(); // Liberamos la fuente manualmente
                }

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    bitmap.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return memoryStream.ToArray();
                }
            }
        }

    }
}
