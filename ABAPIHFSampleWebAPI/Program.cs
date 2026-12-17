using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;

namespace AB.APIHFSample.WebAPI
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            WebHost.CreateDefaultBuilder(args)
                .ConfigureServices(WebApiConfig.RegisterServices)
                .Configure(WebApiConfig.Configure)
                .Build()
                .Run();
        }
    }
}
