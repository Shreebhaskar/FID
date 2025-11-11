using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Grpc.Core;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;

namespace PaymentService.Services
{
    public class Program
    {
        public static IConfigurationRoot configuration =
            new ConfigurationBuilder().SetBasePath(Environment.CurrentDirectory)
  .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true).Build();
        public static void Main(string[] args)
        {
            InitializeFrameworks(args);
        }

        private static void InitializeFrameworks(string[] args)
        {
            try
            {
                Console.WriteLine("Initializing Framework. Please wait ......");
                bool IsFrameworkInitialized = StorageService.InitializeFramework();
                if (IsFrameworkInitialized == true)
                {
                    Console.WriteLine("Framework Initialization successfull.");
                    CreateHostBuilder(args).Build().Run();
                }
                else
                {
                    Console.Beep();
                    Console.Beep();
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine("Unable to initialize framework");
                    Console.WriteLine("Please press Ctrl+C key or enter exit to exit.");
                    Console.ResetColor();
                    Console.ReadLine();
                }
            }
            catch (Exception ex)
            {
                Console.Beep();
                Console.Beep();
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.WriteLine("Please press Ctrl+C key or enter exit to exit.");
                Console.ResetColor();
                Console.ReadLine();
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2252:This API requires opting into preview features", Justification = "<Pending>")]
        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {

                    var AppSection = configuration.GetSection("AppSettings");
                    if (AppSection.Exists())
                    {
                        int listeningPort = Galaxy.Common.ConfigurationManager.GetListeningPort();
                        //listeningPort = Convert.ToInt32(7104);/////////// Need to ask vijay sir
                        if (listeningPort <= 0)
                        {
                            listeningPort = 6001;
                        }
                        webBuilder.ConfigureKestrel((context, options) =>
                        {
                            options.ListenAnyIP(listeningPort, listenOptions =>
                            {
                                //listenOptions.Protocols = HttpProtocols.Http1AndHttp2AndHttp3;
                                //listenOptions.UseHttps();
                            });
                        });
                    }
                    webBuilder.UseStartup<Startup>();
                });

    }
}
