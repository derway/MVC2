using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Common
{
    public static class ValidateHelper
    {
        public static string ConvertToSha256(string value)
        {
            using var crypto = SHA256.Create();
            return Hashing(value, crypto);
        }

        public static string ConvertToSha512(string value)
        {
            using var crypto = SHA512.Create();
            return Hashing(value, crypto);
        }
        private static string Hashing(string value, HashAlgorithm crypto)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            var hash = crypto.ComputeHash(bytes);
            var sb = new StringBuilder();
            foreach (var b in hash)
            {
                sb.Append(b.ToString("X2"));
            }
            return sb.ToString();
        }
        public static string CreateVerificationCode(int length)
        {
            const string chars = "689BCDJK2345MNPQRSFGHTWXYZ";
            var random = new Random();
            var code = new StringBuilder();
            int lastIndex = -1;

            for (int i = 0; i < length; i++)
            {
                int index;
                do
                {
                    index = random.Next(chars.Length);
                } while (index == lastIndex);

                lastIndex = index;
                code.Append(chars[index]);
            }

            return code.ToString();
        }
        [SupportedOSPlatform("windows")]
        public static byte[] GenerateValidateImage(string code)
        {
            using var bitmap = new Bitmap(100, 30);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);

            using var borderPen = new Pen(Color.Black);
            graphics.DrawRectangle(borderPen, 1, 1, bitmap.Width - 2, bitmap.Height - 2);

            using var font = new System.Drawing.Font(FontFamily.GenericSansSerif, 16, FontStyle.Italic);
            using var brush = new SolidBrush(Color.Black);
            graphics.DrawString(code, font, brush, 7f, 3f);

            var rand = new Random();
            for (int i = 0; i < 5; i++)
            {
                using var pen = new Pen(GetRandomColor(rand));
                graphics.DrawLine(pen,
                    rand.Next(bitmap.Width), rand.Next(bitmap.Height),
                    rand.Next(bitmap.Width), rand.Next(bitmap.Height));
            }

            for (int i = 0; i < 100; i++)
            {
                bitmap.SetPixel(rand.Next(bitmap.Width), rand.Next(bitmap.Height), GetRandomColor(rand));
            }

            using var ms = new MemoryStream();
            bitmap.Save(ms, ImageFormat.Jpeg);
            return ms.ToArray();
        }

       
        [SupportedOSPlatform("windows")]
        public static byte[] ValidateCode(string code)
        {
            using var bitmap = new Bitmap(100, 30);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);

            // 邊框
            using (var borderPen = new Pen(Color.Black))
            {
                graphics.DrawRectangle(borderPen, 1, 1, bitmap.Width - 2, bitmap.Height - 2);
            }

            // 文字
            using (var font = new System.Drawing.Font("Arial", 16, FontStyle.Italic)) // 建議用通用字型，避免跨平台問題
            using (var brush = new SolidBrush(Color.Black))
            {
                graphics.DrawString(code, font, brush, 7f, 3f);
            }

            // 干擾線
            var rand = new Random();
            for (int i = 0; i < 5; i++)
            {
                using var pen = new Pen(GetRandomColor());
                graphics.DrawLine(pen,
                    rand.Next(bitmap.Width), rand.Next(bitmap.Height),
                    rand.Next(bitmap.Width), rand.Next(bitmap.Height));
            }

            // 雜點
            for (int i = 0; i < 100; i++)
            {
                bitmap.SetPixel(rand.Next(bitmap.Width), rand.Next(bitmap.Height), GetRandomColor());
            }

            // 輸出為 JPEG
            using var ms = new MemoryStream();
            bitmap.Save(ms, ImageFormat.Jpeg);
            return ms.ToArray(); // 避免使用 GetBuffer()，避免多餘位元組

        }

        public static Color GetRandomColor(Random rand)
        {
            return Color.FromArgb(rand.Next(10, 255), rand.Next(10, 255), rand.Next(10, 255));
        }
        public static Color GetRandomColor()
        {
            int red = GetRandomNumber(10, 255);
            int green = GetRandomNumber(10, 255);
            int blue = GetRandomNumber(10, 255);
            return Color.FromArgb(red, green, blue);
        }
        public static int GetRandomNumber(int min, int max)
        {
            max = max - 1;
            int random;
            using (var generator = RandomNumberGenerator.Create())
            {
                var bytes = new byte[sizeof(int)]; // 4 bytes
                generator.GetNonZeroBytes(bytes);
                int val = BitConverter.ToInt32(bytes, 0);
                random = ((val - min) % (max - min + 1) + (max - min + 1)) % (max - min + 1) + min;
            }
            return random;
        }
    }
}
