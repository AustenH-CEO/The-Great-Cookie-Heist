using System;
using System.Collections.Generic;
using System.Text;
using Cookie_Heist.CookieJarFile;

namespace Cookie_Heist.ParentFile
{
    public class Parent
    {
        static Random rnd = new Random();
        public async Task WatchCookies()
        {
            while(CookieJar.Cookies > 0)
            {
                await Task.Delay(rnd.Next(4000, 10000));
                Console.WriteLine("WHO'S TAKING THE COOKIES");
                CookieJar.ParentWatching = true;
                await Task.Delay(1000);
                CookieJar.ParentWatching = false;
            }
        }
    }
}
