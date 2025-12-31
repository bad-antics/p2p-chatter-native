using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace P2PChatter.Services
{
    public enum CaptchaDifficulty
    {
        VeryEasy = 1,
        Easy = 2,
        Medium = 3,
        Hard = 4,
        VeryHard = 5
    }

    public class CaptchaService
    {
        private static readonly Random random = new Random();
        private static readonly string CaptchaChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        /// <summary>
        /// Generate CAPTCHA code based on difficulty
        /// </summary>
        public string GenerateCode(CaptchaDifficulty difficulty)
        {
            int length = difficulty switch
            {
                CaptchaDifficulty.VeryEasy => 3,
                CaptchaDifficulty.Easy => 4,
                CaptchaDifficulty.Medium => 5,
                CaptchaDifficulty.Hard => 6,
                CaptchaDifficulty.VeryHard => 8,
                _ => 5
            };

            return new string(Enumerable.Range(0, length)
                .Select(_ => CaptchaChars[random.Next(CaptchaChars.Length)])
                .ToArray());
        }

        /// <summary>
        /// Generate CAPTCHA image
        /// </summary>
        public Bitmap GenerateImage(string code, CaptchaDifficulty difficulty)
        {
            int width = code.Length * 40;
            int height = 60;
            
            var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            
            // Background
            graphics.Clear(Color.Black);

            // Add noise lines based on difficulty
            int noiseLines = (int)difficulty * 3;
            var noisePen = new Pen(Color.FromArgb(50, 0, 255, 0), 1);
            for (int i = 0; i < noiseLines; i++)
            {
                int x1 = random.Next(width);
                int y1 = random.Next(height);
                int x2 = random.Next(width);
                int y2 = random.Next(height);
                graphics.DrawLine(noisePen, x1, y1, x2, y2);
            }

            // Draw text
            var font = new Font("Consolas", 24, FontStyle.Bold);
            var brush = new SolidBrush(Color.FromArgb(0, 255, 0));
            
            for (int i = 0; i < code.Length; i++)
            {
                float x = i * 35 + random.Next(-5, 5);
                float y = random.Next(5, 15);
                
                // Rotate text slightly
                graphics.TranslateTransform(x + 15, y + 15);
                graphics.RotateTransform(random.Next(-15, 15));
                graphics.DrawString(code[i].ToString(), font, brush, 0, 0);
                graphics.ResetTransform();
            }

            // Add noise dots
            int noiseDots = (int)difficulty * 100;
            for (int i = 0; i < noiseDots; i++)
            {
                int x = random.Next(width);
                int y = random.Next(height);
                bitmap.SetPixel(x, y, Color.FromArgb(random.Next(100), 0, 255, 0));
            }

            return bitmap;
        }

        /// <summary>
        /// Verify CAPTCHA code (case-insensitive)
        /// </summary>
        public bool Verify(string userInput, string correctCode)
        {
            return string.Equals(userInput, correctCode, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Generate simple text-based CAPTCHA for terminal display
        /// </summary>
        public string GenerateTextCaptcha(string code)
        {
            var chars = new char[code.Length];
            for (int i = 0; i < code.Length; i++)
            {
                chars[i] = random.Next(2) == 0 ? 
                    char.ToUpper(code[i]) : 
                    char.ToLower(code[i]);
            }
            return new string(chars);
        }
    }
}
