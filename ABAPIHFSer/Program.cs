using System.ServiceProcess;

namespace AB.API.HF.Service
{
    class Program
    {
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
    }
}
