#if NETFRAMEWORK
using System.ServiceProcess;
#else
using AB.Service;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Diagnostics;
#endif

namespace AB.API.HF.Service
{
    static class Program
    {
#if NETFRAMEWORK
        static void Main(string[] args)
        {
            if (System.Environment.UserInteractive)
                AB.Service.ABServiceConsole.ConsoleApp(args, System.Reflection.Assembly.GetExecutingAssembly().Location, new ServiceMain());

            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new ServiceMain()
            };
            ServiceBase.Run(ServicesToRun);
        }
#else
        public static void Main(string[] args)
        {
            using var host = Host.CreateDefaultBuilder(args)
                .UseWindowsService()
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddSingleton<ServiceWorker>();
                    services.AddHostedService(provider => provider.GetRequiredService<ServiceWorker>());
                })
                .Build();

            if (Environment.UserInteractive)
            {
                using var process = Process.GetCurrentProcess();
                ABServiceConsole.ConsoleApp(args, process.MainModule.FileName, host.Services.GetRequiredService<ServiceWorker>());
                return;
            }

            host.Run();
        }
#endif
    }
}
