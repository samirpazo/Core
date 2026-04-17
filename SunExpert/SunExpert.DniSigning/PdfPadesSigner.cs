using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.security;
using Org.BouncyCastle.Security;
using BcX509Certificate = Org.BouncyCastle.X509.X509Certificate;

namespace SunExpert.DniSigning
{
    /// <summary>
    /// Firma un PDF con un certificado X509 (DNIe) generando un PDF PAdES básico
    /// con una firma visible en la primera página.
    /// </summary>
    public static class PdfPadesSigner
    {
        /// <summary>
        /// Firma un PDF con un recuadro fijo (modo clásico).
        /// </summary>
        public static byte[] SignPdf(byte[] pdfBytes, X509Certificate2 cert, int page = 1)
        {
            // Reutilizamos la lógica de SignPdfAt con coordenadas por defecto
            return SignPdfAt(pdfBytes, cert, page, 50, 50, 250, 120);
        }

        /// <summary>
        /// Firma un PDF colocando el recuadro de firma en las coordenadas PDF
        /// indicadas (coordenadas ya están en espacio PDF, no de canvas).
        /// Soporta múltiples firmas (Append Mode).
        /// </summary>
        public static byte[] SignPdfAt(
            byte[] pdfBytes,
            X509Certificate2 cert,
            int page,
            double x,
            double y,
            double width,
            double height)
        {
            if (pdfBytes == null) throw new ArgumentNullException(nameof(pdfBytes));
            if (cert == null) throw new ArgumentNullException(nameof(cert));
            if (page <= 0) page = 1;

            using (var srcStream = new MemoryStream(pdfBytes))
            using (var destStream = new MemoryStream())
            {
                var reader = new PdfReader(srcStream);
                
                // Validar página
                if (page > reader.NumberOfPages)
                    page = reader.NumberOfPages;

                // DETECTAR SI YA TIENE FIRMAS (Modo Append)
                // Esto es crucial para el "Circuito de Firmas": permite firmar sobre un documento ya firmado
                // sin invalidar las firmas anteriores.
                bool appendMode = reader.AcroFields.GetSignatureNames().Count > 0;

                PdfStamper stamper;
                if (appendMode)
                {
                    // El 4to parámetro null es para tempFile, el 5to true activa Append Mode
                    stamper = PdfStamper.CreateSignature(reader, destStream, '\0', null, true);
                }
                else
                {
                    stamper = PdfStamper.CreateSignature(reader, destStream, '\0');
                }

                PdfSignatureAppearance appearance = stamper.SignatureAppearance;
                appearance.Reason = "Firmado con DNIe";
                appearance.Location = "Perú";

                Rectangle rect;

                // Si no hay tamaño válido (por ejemplo firma "invisible"),
                // usamos el rectángulo por defecto o 0,0,0,0 si se desea invisible real (aunque iText requiere rect).
                if (width <= 0 || height <= 0)
                {
                    // Rectángulo por defecto si viene 0
                    rect = new Rectangle(50, 50, 300, 170);
                }
                else
                {
                    float llx = (float)x;
                    float lly = (float)y;
                    float urx = (float)(x + width);
                    float ury = (float)(y + height);
                    rect = new Rectangle(llx, lly, urx, ury);
                }

                // GENERAR NOMBRE ÚNICO DE CAMPO DE FIRMA
                // Para evitar colisiones en firmas múltiples
                string fieldName = "firma_dnie";
                int count = 1;
                // Buscamos si ya existe el campo, si es así, iteramos
                while (reader.AcroFields.GetField(fieldName) != null)
                {
                    fieldName = $"firma_dnie_{count}";
                    count++;
                }

                appearance.SetVisibleSignature(rect, page, fieldName);

                // Cadena de certificados (solo el del DNI para pruebas)
                BcX509Certificate bcCert = DotNetUtilities.FromX509Certificate(cert);
                var chain = new System.Collections.Generic.List<BcX509Certificate> { bcCert };

                IExternalSignature externalSignature = new DniRsaExternalSignature(cert, "SHA-256");

                MakeSignature.SignDetached(
                    appearance,
                    externalSignature,
                    chain,
                    null,
                    null,
                    null,
                    0,
                    CryptoStandard.CADES
                );

                // stamper.Close() también cierra el reader si no se configura lo contrario,
                // pero es seguro llamarlo.
                stamper.Close();
                
                // No cerramos reader explícitamente si stamper ya lo cerró, 
                // pero en using block srcStream se cerrará.
                
                return destStream.ToArray();
            }
        }
    }
}
