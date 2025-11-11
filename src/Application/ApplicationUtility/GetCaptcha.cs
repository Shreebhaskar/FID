using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using ApplicationObjects;

namespace ApplicationUtility
{

    public class GetCaptcha
    {
        public byte[] GenerateCaptchaImage(out string captchaText)
        {
            captchaText = GenerateRandomText();

            var random = new Random();

            // Random font settings
            var fontNames = new[] { "Arial", "Verdana", "Times New Roman", "Georgia" };
            var fontStyles = new[] { FontStyle.Bold, FontStyle.Italic, FontStyle.Regular };
            var fontSizes = new[] { 20f, 22f, 24f, 26f };

            using var tempFont = new Font(
                fontNames[random.Next(fontNames.Length)],
                fontSizes[random.Next(fontSizes.Length)],
                fontStyles[random.Next(fontStyles.Length)]
            );

            // Measure text size to determine image dimensions
            SizeF textSize;
            using (var tempBitmap = new Bitmap(1, 1))
            using (var g = Graphics.FromImage(tempBitmap))
            {
                textSize = g.MeasureString(captchaText, tempFont);
            }

            int padding = 10;
            int width = (int)Math.Ceiling(textSize.Width) + padding * 2;
            int height = (int)Math.Ceiling(textSize.Height) + padding * 2;

            // Create final bitmap
            using var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

            // Clear background to white
            graphics.Clear(Color.White);

            // Use same font for actual rendering
            using var font = new Font(tempFont.Name, tempFont.Size, tempFont.Style);
            using var textBrush = new SolidBrush(
                Color.FromArgb(random.Next(0, 100), random.Next(0, 100), random.Next(0, 100))
            );

            var rect = new RectangleF(padding, padding, width - padding * 2, height - padding * 2);
            var format = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near };
            graphics.DrawString(captchaText, font, textBrush, rect, format);

            // Save bitmap to byte array
            using var ms = new MemoryStream();
            bitmap.Save(ms, ImageFormat.Png);
            return ms.ToArray();

            // Local function for random text
            static string GenerateRandomText(int length = 5)
            {
                const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
                var rand = new Random();
                return new string(Enumerable.Range(0, length)
                    .Select(_ => chars[rand.Next(chars.Length)]).ToArray());
            }
        }

    }
}
