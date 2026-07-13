// This program will use async tasks to simulate kids stealing from a cookie jar
// Austen Hernandez
// 7.13.26
using Cookie_Heist.CookieJarFile;
using Cookie_Heist.KidFile;
using System.Diagnostics.CodeAnalysis;
using Cookie_Heist.ParentFile;
public class Program
{
    public static async Task Main()
    {
        CookieJar.CookieAmount(10);
        Kid kid1 = new Kid("Charlie");
        Kid kid2 = new Kid("Carlton");
        Kid kid3 = new Kid("Lizzy");
        Parent parent = new Parent(); 
        List<Kid> kids = new List<Kid>{kid1, kid2, kid3};
        Task task1 = kid1.StealCookie();
        Task task2 = kid2.StealCookie();
        Task task3 = kid3.StealCookie();
        Task task4 = parent.WatchCookies();
        await parent.WatchCookies();
        await Task.WhenAll(task1, task2, task3);
        Kid mostStolen = kid1;
        foreach(var kid in kids)
        {
            if (kid.Cookies > mostStolen.Cookies)
                mostStolen = kid;
        }
        Console.WriteLine($"{mostStolen.Name} stole the most cookies.");

    }
}