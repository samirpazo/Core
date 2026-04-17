
using System.Drawing;
//using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;

namespace SunExpert.Helper.Plugin
{
    public static class QRHelper
    {
        public static byte[] ConvertImageRound(Image img, Color backGround)
        {
            Image dstImage = new Bitmap(500, 500, img.PixelFormat);
            using (Graphics g = Graphics.FromImage(dstImage))
            {
                PointF center = new PointF(img.Width / 2, img.Height / 2);
                float radius = 500 / 2;
                RectangleF r = new RectangleF(10, 10, 480, 480);
                // g.SmoothingMode = SmoothingMode.Default;


                using (Brush br = new SolidBrush(Color.FromArgb(92, 158, 14)))
                {
                    g.FillRectangle(br, 0, 0, 500, 250);
                }
                using (Brush br2 = new SolidBrush(backGround))
                {
                    g.FillRectangle(br2, 0, 250, 500, 250);
                }
                using (Brush br3 = new SolidBrush(Color.White))
                {
                    g.DrawEllipse(new Pen(Color.White, 10), 5, 5, 490, 490);
                }
                GraphicsPath path = new GraphicsPath();

                path.AddEllipse(r);
                g.SetClip(path);

                g.DrawImage(new Bitmap(img, 500, 500), 0, 0);

                using (MemoryStream mStream = new MemoryStream())
                {
                    dstImage.Save(mStream, img.RawFormat);
                    return mStream.ToArray();
                }
            }
        }
        public static byte[] ConvertQRCode(string code, Brush color, Brush background)
        {
            QrEncoder qr = new QrEncoder(ErrorCorrectionLevel.H);
            QrCode qrCode = new QrCode();
            qr.TryEncode(code, out qrCode);
            GraphicsRenderer render = new GraphicsRenderer(new FixedCodeSize(400, QuietZoneModules.Zero), color, background);//) ;           
            MemoryStream ms = new MemoryStream();
            render.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);
            return ms.ToArray();
        }
    }
}
