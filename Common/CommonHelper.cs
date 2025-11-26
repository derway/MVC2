using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Common
{
    internal class CommonHelper
    {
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
        public string GetIPAddress(HttpContext context)
        {
            var ip = context.Connection.RemoteIpAddress?.ToString();

            if (context.Request.Headers.TryGetValue("X-Forwarded-For", out var forwardedFor))
            {
                // 若有多個 IP，取第一個
                ip = forwardedFor.ToString().Split(',')[0].Trim();
            }

            return ip ?? "Unknown";
        }
    }
}
