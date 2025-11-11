using Galaxy.APIUtility;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Newtonsoft.Json.Serialization;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Reflection.PortableExecutable;
using ConfigurationManager = Galaxy.APIUtility.ConfigurationManager;

var configuration = new ConfigurationBuilder().SetBasePath(Environment.CurrentDirectory)
     .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true).Build();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



int listeningPort = Galaxy.Common.ConfigurationManager.GetListeningPort();
var AppSection = configuration.GetSection("AppSettings");
if (AppSection.GetValue<string>("HostingMechanism") == "Kestrel")
{
    builder.WebHost.UseKestrel();
    builder.WebHost.UseKestrel(options =>
    {
        options.Limits.MaxRequestBodySize = 1073741824;
        options.Limits.MaxRequestBufferSize = 1073741824;
        options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(50);
        options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(50);
    });
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.ListenAnyIP(listeningPort);
        options.Limits.MaxRequestBodySize = 1073741824;
        options.Limits.MaxRequestBufferSize = 1073741824;
        options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(50);
        options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(50);
    });
}
else
{
    builder.WebHost.UseIISIntegration();
}
builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddCors();
builder.Services.AddControllers().AddNewtonsoftJson();
// From Framework
builder.Services.AddSwaggerServices();

builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.ConfigureAPIExceptionHandler();
app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();
app.UseCors(opt => opt.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
// From Framework
// app.UseJWTHandler();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.UseSwagger();

app.UseSwaggerUI(delegate (SwaggerUIOptions c)
{
    c.SwaggerEndpoint(ConfigurationManager.AppSettings["SwaggerPath"], "API V1");
});

app.Run();
