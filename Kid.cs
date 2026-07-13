using System;
using System.Collections.Generic;
using System.Text;
using Cookie_Heist.CookieJarFile;

namespace Cookie_Heist.KidFile
{
    public class Kid
    {
        public string Name { get; set; }
        private int sadLevel;
        private const int MaxSadLevel = 5;
        static Random rnd = new Random();
        public int SadLevel
        {
            get { return sadLevel; }
            set
            {
                if (value < 0)
                    sadLevel = 0;
                else 
                    sadLevel = value;
            }
        }
        public int Cookies { get; set; }
        public Kid(string name)
        {
            Name = name;
            Cookies = 0;
            SadLevel = 0;
        }
        public async Task StealCookie()
        {
            if (!CookieJar.ParentWatching)
            {
                while (CookieJar.Cookies > 0)
                {
                    await Task.Delay(rnd.Next(500, 1500));
                    if (SadLevel >= MaxSadLevel)
                    {
                        Console.WriteLine($"{Name} is too sad to steal a cookie.");
                    }
                    else
                    {
                        await CookieJar.TakeCookie(this);
                    }
                }
            }
            else
            {
                await Task.Delay(rnd.Next(500, 2000));
                this.SadLevel++;
            }
        }
    }
}
