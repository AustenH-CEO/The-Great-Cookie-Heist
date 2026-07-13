using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Cookie_Heist.KidFile;

namespace Cookie_Heist.CookieJarFile
{
    public  class CookieJar
    {
        private static int cookies;
        public static int Cookies
        {
            get { return cookies; }
            set
            {
                if (value < 0)
                {
                    cookies = 0;
                }
                else
                    cookies = value;
            }
        }
        public static bool ParentWatching { get; set; } = false;
        static Random rnd = new Random();

        public static void CookieAmount(int cookieAmount)
        {
            Cookies = cookieAmount;
            Console.WriteLine($"{cookieAmount} cookies have been added to the jar!");
        }
        public static async Task TakeCookie(Kid kid)
        {
            await Task.Delay(rnd.Next(1000, 2000));
            if (Cookies <= 0)
            {
                Console.WriteLine($"{kid.Name} tried to take a cookie, but there arn't any left!");
                kid.SadLevel++;
            }
            else
            {
                Cookies--;
                kid.Cookies++;
                kid.SadLevel--;
                Console.WriteLine($"{kid.Name} took a cookie. {Cookies} left.");
                await Task.Delay(rnd.Next(1000, 3000));

            }
        }
    }
}
