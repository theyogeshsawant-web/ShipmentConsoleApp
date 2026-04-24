using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
namespace ShipmentSendConsole
{
    class Program
    {
        static Mutex mutex = new Mutex(true, "ShipmentMutex");
        static async Task Main(string[] args)
        {
            if (!mutex.WaitOne(TimeSpan.Zero, true)) return;

            try
            {
                // Load config
                var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();

                // DI container
                var services = new ServiceCollection().AddSingleton<IConfiguration>(config).AddSingleton<ShipmentService>().BuildServiceProvider();

                var service = services.GetRequiredService<ShipmentService>();
                await service.RunSendShipmentAsync();
            }
            catch (Exception ex)
            {
                File.AppendAllText("Fatal.log", ex.ToString());
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
    }
}


//dotnet add package Newtonsoft.Json
//dotnet add package Microsoft.Extensions.Configuration
//dotnet add package Microsoft.Extensions.Configuration.Json
//dotnet add package Microsoft.Extensions.DependencyInjection
//dotnet add package Microsoft.Data.SqlClient
