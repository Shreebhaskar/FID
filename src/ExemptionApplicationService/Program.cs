using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.SecurityServices;
using Galaxy.UserSession;
using Galaxy.Workflow.Template;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PermitApplicationEntityService;
using RestSharp;

var IsFrameworkInitialized = InitializeFrameworks(args);

if (!IsFrameworkInitialized)
{
    return;
}

bool InitializeFrameworks(string[] args)
{
    bool IsFrameworkInitialized = false;
    try
    {
        Console.WriteLine("Initializing Framework. Please wait ......");
        IsFrameworkInitialized = StorageService.InitializeFramework();
        if (IsFrameworkInitialized == true)
        {
            Console.WriteLine("Framework Initialization successfull.");
            Console.WriteLine("Initializing WorkFlow Template. Please wait ......");
            TemplateCacheStorage.InitializeTemplates();
            Console.WriteLine("WorkFlow Template Initialization successfull.");
            return IsFrameworkInitialized;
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
    return IsFrameworkInitialized;
}

var builder = WebApplication.CreateBuilder();
int listeningPort = Galaxy.Common.ConfigurationManager.GetListeningPort();

builder.WebHost.UseKestrel(options =>
{
    options.ListenAnyIP(listeningPort);
});



//builder.Services.AddGrpc(options=>);
builder.Services.AddGrpc(options =>
{
    if (Galaxy.Common.ConfigurationManager.AppSettings.ContainsKey("MaxRequestsize"))
    {
        options.EnableDetailedErrors = true;
        options.MaxReceiveMessageSize = Convert.ToInt32(Galaxy.Common.ConfigurationManager.AppSettings["MaxRequestsize"]);
        options.MaxSendMessageSize = Convert.ToInt32(Galaxy.Common.ConfigurationManager.AppSettings["MaxRequestsize"]);
    }

});
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddAuthorizationPolicy();
builder.Services.AddJwtAuthentication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<UserThreadSession>();
app.UseMiddleware<UserSessionGrpcSecurity>();

// Configure the HTTP request pipeline.
app.MapGrpcService<ExemptionApplicationService.ExemptionApplicationService>();


app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
