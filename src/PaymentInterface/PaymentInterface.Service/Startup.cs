using Galaxy.SecurityServices;
using Galaxy.UserSession;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PaymentInterface.Service;

namespace PaymentService.Services
{
    public class Startup
    {
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddGrpc(options =>
            {
                options.EnableDetailedErrors = true;
                options.MaxReceiveMessageSize = 250 * 1024 * 1024; // 2 MB
                options.MaxSendMessageSize = 250 * 1024 * 1024; // 5 MB
            });
            //services.AddGrpc(options =>
            //{
            //    options.Interceptors.Add<ServerLoggerInterceptor>();
            //    options.EnableDetailedErrors = true;
            //});

            /// Add JWT authentication verifies the user
            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddAuthorizationPolicy();
            services.AddJwtAuthentication();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseMiddleware<UserThreadSession>();
            app.UseMiddleware<UserSessionGrpcSecurity>();
           // app.UseMiddleware<SecurityTokenValidator>();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGrpcService<PaymentTransactionService>();
                endpoints.MapGrpcService<PaymentProviderService>();

                endpoints.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");
                });
            });
        }
    }

}
