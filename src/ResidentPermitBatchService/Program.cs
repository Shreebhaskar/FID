using ResidentPermitBatchService;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Galaxy.Workflow.Template;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace ResidentPermitBatchService
{
    public class Program
    {
        public static IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(Environment.CurrentDirectory)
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
                    TemplateCacheStorage.InitializeTemplates();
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

        // Additional configuration is required to successfully run gRPC on macOS.
        // For instructions on how to configure Kestrel and gRPC clients on macOS, visit https://go.microsoft.com/fwlink/?linkid=2099682
        public static IHostBuilder CreateHostBuilder(string[] args) =>
           Host.CreateDefaultBuilder(args)
               .ConfigureWebHostDefaults(webBuilder =>
               {
                   var AppSection = configuration.GetSection("AppSettings");
                   if (AppSection.Exists())
                   {
                       string port = AppSection.GetValue<string>("ListeningPort");

                       int listeningPort = 0;

                       if (int.TryParse(port, out listeningPort))
                       {
                           if (listeningPort > 0)
                           {
                               webBuilder.ConfigureKestrel(options =>
                               {
                                   options.ListenAnyIP(listeningPort, o => o.Protocols =
                                       HttpProtocols.Http2);
                               });
                           }
                       }
                       else
                       {
                           webBuilder.UseIISIntegration();
                       }
                   }
                   webBuilder.UseStartup<Startup>();
               });
    }

}

