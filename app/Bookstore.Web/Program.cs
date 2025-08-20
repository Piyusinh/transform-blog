
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Data.Entity;
using Newtonsoft.Json;

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Configure connection string for Entity Framework 6
                // EF6 will use the connection string directly from configuration
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
                // The connection string will be used by EF6 DbContext classes directly

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options =>
                    {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Register areas
                builder.Services.Configure<Microsoft.AspNetCore.Mvc.Razor.RazorViewEngineOptions>(options =>
                {
                    options.AreaViewLocationFormats.Add("/Areas/{2}/Views/{1}/{0}.cshtml");
                    options.AreaViewLocationFormats.Add("/Areas/{2}/Views/Shared/{0}.cshtml");
                });

                // Add bundling and minification
                // WebOptimizer functionality will need to be implemented differently
                // or the WebOptimizer.Core package needs to be added

                // Add configuration from appSettings section of web.config
                builder.Configuration.AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "ClientValidationEnabled", "true" },
                    { "Environment", builder.Configuration["Environment"] ?? "Development" },
                    { "Services/Authentication", builder.Configuration["Services/Authentication"] ?? "local" },
                    { "Services/Database", builder.Configuration["Services/Database"] ?? "local" },
                    { "Services/FileService", builder.Configuration["Services/FileService"] ?? "local" },
                    { "Services/ImageValidationService", builder.Configuration["Services/ImageValidationService"] ?? "local" },
                    { "Services/LoggingService", builder.Configuration["Services/LoggingService"] ?? "local" },
                    { "Authentication/Cognito/LocalClientId", builder.Configuration["Authentication/Cognito/LocalClientId"] ?? "" },
                    { "Authentication/Cognito/AppRunnerClientId", builder.Configuration["Authentication/Cognito/AppRunnerClientId"] ?? "" },
                    { "Authentication/Cognito/MetadataAddress", builder.Configuration["Authentication/Cognito/MetadataAddress"] ?? "" },
                    { "Authentication/Cognito/CognitoDomain", builder.Configuration["Authentication/Cognito/CognitoDomain"] ?? "" },
                    { "Files/BucketName", builder.Configuration["Files/BucketName"] ?? "" },
                    { "Files/CloudFrontDomain", builder.Configuration["Files/CloudFrontDomain"] ?? "" }
                });

                //Added Services

                // Entity Framework 6 configuration is typically done through a DbConfiguration class
                // or through the app.config/web.config connection strings
                // No explicit configuration needed here as EF6 will use the connection strings from configuration

                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment() || builder.Configuration["Environment"] == "Development")
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                // Configure global error handling
                app.UseExceptionHandler(errorApp =>
                {
                    errorApp.Run(async context =>
                    {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                        var exception = exceptionHandlerPathFeature?.Error;

                        logger.LogError(exception, "An unhandled exception occurred");

                        context.Response.StatusCode = 500;
                        await context.Response.WriteAsync("An error occurred. Please try again later.");
                    });
                });

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                // WebOptimizer middleware removed
                // Will need to be implemented differently or the WebOptimizer.Core package needs to be added

                //Added Middleware

                app.UseRouting();

                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }