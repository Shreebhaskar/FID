
namespace PaymentInterface.Api
{
    public class Program
    {

        public static IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(Environment.CurrentDirectory).
            AddJsonFile("appsettings.json").Build();

        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        private static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args).ConfigureWebHostDefaults(webBuilder =>
            {
                var AppSection = configuration.GetSection("AppSettings");
                if (AppSection.Exists())
                {
                    if (AppSection.GetValue<string>("HostingMechanism") == "Kestrel")
                    {
                        webBuilder.UseKestrel();
                        webBuilder.UseKestrel(options =>
                        {
                            options.Limits.MaxRequestBodySize = long.MaxValue;
                            options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(10);
                            options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(10);
                        });
                        webBuilder.ConfigureKestrel((context, options) =>
                        {
                            int listenPort = Galaxy.APIUtility.ConfigurationManager.GetListeningPort();
                            options.ListenAnyIP(listenPort, listenOptions =>
                            {
                                //listenOptions.Protocols = HttpProtocols.Http1AndHttp2AndHttp3;
                                //listenOptions.UseHttps();
                            });
                            options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(20);
                            options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(20);

                        });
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



