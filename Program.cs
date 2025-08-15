using System;
using System.ServiceProcess;

namespace ExcelSistemiV2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            if (Environment.UserInteractive)
            {
                Console.WriteLine("Servis modunda çalışmıyor. Kurulum ya da test işlemi yapılıyor.");
            }
            else
            {
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                {
                    new Service1()
                };
                ServiceBase.Run(ServicesToRun);
            }
        }
    }
}
