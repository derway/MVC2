namespace WebAPI2;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.Versioning;
using System.Security.Cryptography;

public class Code
{
    private static readonly Random _random = new Random();

    [SupportedOSPlatform("windows")]
    public (string Code, byte[] ImageBytes) GetValidateCode()
    {
        string code = GenerateCode(4);

        using Bitmap bitmap = new Bitmap(100, 40);
        using Graphics g = Graphics.FromImage(bitmap);
        g.Clear(Color.White);


        // 驗證碼文字
        using Font font = new Font("Arial", 20, FontStyle.Bold);
        using Brush brush = new SolidBrush(Color.Black);
        g.DrawString(code, font, brush, new PointF(10, 5));
        
        // 干擾線
        for (int i = 0; i < 15; i++)
        {
            Pen pen = new Pen(GetRandomColor(), 1);
            Point p1 = new Point(_random.Next(bitmap.Width), _random.Next(bitmap.Height));
            Point p2 = new Point(_random.Next(bitmap.Width), _random.Next(bitmap.Height));
            g.DrawLine(pen, p1, p2);
        }

        // 雜點
        for (int i = 0; i < 100; i++)
        {
            int x = _random.Next(bitmap.Width);
            int y = _random.Next(bitmap.Height);
            bitmap.SetPixel(x, y, GetRandomColor());
        }

        using MemoryStream ms = new MemoryStream();
        bitmap.Save(ms, ImageFormat.Png);
        return (code, ms.ToArray());
    }

    private string GenerateCode(int length)
    {
        const string chars = "0123456789";
        //const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ";

        // 使用亂數打亂字元順序，取前 length 個字元組成驗證碼
        return new string(chars
        .OrderBy(_ => _random.Next())
        .Take(length)
        .ToArray());

    }

    private Color GetRandomColor()
    {
        return Color.FromArgb(_random.Next(100, 256), _random.Next(100, 256), _random.Next(100, 256));
    }

}