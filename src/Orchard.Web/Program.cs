// Migrated from Global.asax / Global.asax.cs to .NET 8 minimal hosting model.
// Original: Orchard.Web.MvcApplication (HttpApplication) using Orchard.WarmupStarter.Starter<IOrchardHost>
// Original OWIN startup entry: owin:AppStartup = "Orchard.Owin.Startup, Orchard.Framework"
//
// Transformation notes:
//  - Application_Start  -> WebApplication.CreateBuilder() + host.Initialize() + host.BeginRequest/EndRequest
//  - Application_BeginRequest / Application_EndRequest -> per-request middleware using IOrchardHost
//  - routes.IgnoreRoute("{resource}.axd/{*pathInfo}") -> suppressed (no .axd resources in ASP.NET Core)
//  - MvcSingletons (RouteTable, ModelBinders, ViewEngines) -> handled by AddControllersWithViews()
//  - Autofac container (OrchardStarter.CreateHost) -> builder.Host.UseServiceProviderFactory not applicable
//    because Orchard manages its own Autofac child container internally via OrchardStarter;
//    the host DI container still uses the default ASP.NET Core DI container.
//  - WarmupHttpModule (IIS HTTP module) -> app.UseMiddleware<OrchardWarmupMiddleware>() shim below
//  - Forms authentication (web.config) -> app.UseCookieAuthentication equivalent
//  - Upload size limit 64 MB (web.config) -> options.MultipartBodyLengthLimit
//  - Custom error handling (web.config customErrors mode=Off) -> app.UseDeveloperExceptionPage()
//  - Static MIME types (web.config staticContent) -> StaticFileOptions with custom ContentTypeProvider
//  - Glimpse HTTP module / handler -> mapped via app.MapWhen for glimpse.axd path

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Orchard.Environment;
using Orchard.WarmupStarter;

namespace Orchard.Web
{
    public class Program
    {
        // Holds the single IOrchardHost instance (equivalent to the static _starter field in MvcApplication).
        // The host is created once during application startup and reused for every request.
        private static IOrchardHost _orchardHost;

        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ------------------------------------------------------------------
            // 1. CONFIGURATION
            //    web.config <appSettings> keys are surfaced via IConfiguration.
            //    appsettings.json already carries the migrated equivalents.
            // ------------------------------------------------------------------
            var configuration = builder.Configuration;

            // ------------------------------------------------------------------
            // 2. SERVICE REGISTRATIONS
            //    Mirrors what was done implicitly by MVC5 + Global.asax MvcSingletons.
            // ------------------------------------------------------------------

            // MVC / Razor views (replaces System.Web.Mvc + ViewEngines.Engines singleton)
            builder.Services.AddControllersWithViews();

            // Razor Pages not used in Orchard 1.x, but AddRazorPages is harmless and
            // required if any Razor Pages surface later.
            builder.Services.AddRazorPages();

            // HTTP context accessor (replaces HttpContext.Current)
            builder.Services.AddHttpContextAccessor();

            // Form authentication equivalent:
            // web.config: <authentication mode="Forms"><forms loginUrl="~/Users/Account/AccessDenied" timeout="2880" /></authentication>
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = "OrchardCookie";
                options.DefaultChallengeScheme = "OrchardCookie";
            })
            .AddCookie("OrchardCookie", options =>
            {
                options.LoginPath = "/Users/Account/AccessDenied";
                // timeout="2880" minutes = 48 hours
                options.ExpireTimeSpan = TimeSpan.FromMinutes(2880);
                options.SlidingExpiration = true;
            });

            // Authorization (replaces MVC authorize filters)
            builder.Services.AddAuthorization();

            // Upload size limits:
            // web.config: maxRequestLength="65536" KB  =>  65536 * 1024 bytes = 67108864 bytes (64 MB)
            // web.config: maxAllowedContentLength="67108864" bytes (64 MB)
            builder.Services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 67108864; // 64 MB
            });
            builder.WebHost.ConfigureKestrel(serverOptions =>
            {
                serverOptions.Limits.MaxRequestBodySize = 67108864; // 64 MB
            });

            // Logging (replaces log4net configuration in web.config / Config/log4net.config)
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // ------------------------------------------------------------------
            // 3. BUILD THE HOST
            // ------------------------------------------------------------------
            var app = builder.Build();

            // ------------------------------------------------------------------
            // 4. ORCHARD HOST INITIALIZATION
            //    Equivalent to Application_Start -> HostInitialization()
            //    OrchardStarter.CreateHost manages its own Autofac container internally.
            // ------------------------------------------------------------------
            _orchardHost = HostInitialization();

            // ------------------------------------------------------------------
            // 5. MIDDLEWARE PIPELINE
            //    Order must match the original IIS pipeline order.
            // ------------------------------------------------------------------

            // --- Error handling ---
            // web.config: <customErrors mode="Off" /> -> always show developer details.
            // In production, swap for a proper error page.
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                // Equivalent to customErrors mode="Off" preserved as PassThrough:
                // expose raw error details (Orchard handles its own error pages).
                app.UseDeveloperExceptionPage();
            }

            // --- HTTPS redirection ---
            // Added by CTA: remove if certs are not configured for local development.
            app.UseHttpsRedirection();

            // --- Static files ---
            // web.config <staticContent> MIME type mappings for .mp3, .mp4, .pdf, .svg, .woff, .woff2
            var contentTypeProvider = new FileExtensionContentTypeProvider();
            contentTypeProvider.Mappings[".mp3"]   = "audio/mpeg";
            contentTypeProvider.Mappings[".mp4"]   = "video/mp4";
            contentTypeProvider.Mappings[".pdf"]   = "application/pdf";
            contentTypeProvider.Mappings[".svg"]   = "image/svg+xml";
            contentTypeProvider.Mappings[".woff"]  = "application/font-woff";
            contentTypeProvider.Mappings[".woff2"] = "font/woff2";

            app.UseStaticFiles(new StaticFileOptions
            {
                ContentTypeProvider = contentTypeProvider
            });

            // --- Orchard Warmup module ---
            // web.config: <add name="WarmupHttpModule" type="Orchard.WarmupStarter.WarmupHttpModule, ..."/>
            // Migrated as a custom ASP.NET Core middleware shim.
            app.UseMiddleware<OrchardWarmupMiddleware>();

            // --- Glimpse diagnostic handler ---
            // web.config: <add path="glimpse.axd" verb="GET" type="Glimpse.AspNet.HttpHandler, Glimpse.AspNet"/>
            // web.config: <add name="Glimpse" type="Glimpse.AspNet.HttpModule, Glimpse.AspNet"/>
            // Glimpse.AspNet is not compatible with ASP.NET Core; the path branch below acts as a
            // placeholder / 501 stub so that requests to glimpse.axd do not fall through to Orchard.
            app.MapWhen(
                context => context.Request.Path.StartsWithSegments("/glimpse.axd"),
                glimpseBranch =>
                {
                    glimpseBranch.Run(async ctx =>
                    {
                        ctx.Response.StatusCode = 501; // Not Implemented
                        await ctx.Response.WriteAsync(
                            "Glimpse is not supported on ASP.NET Core. " +
                            "Replace with a compatible diagnostics package (e.g., MiniProfiler).");
                    });
                });

            // --- Routing ---
            app.UseRouting();

            // --- Authentication / Authorization ---
            app.UseAuthentication();
            app.UseAuthorization();

            // --- Orchard per-request lifecycle ---
            // Equivalent to Application_BeginRequest / Application_EndRequest.
            // The original code stored the HttpContext in Items["originalHttpContext"] and called
            // host.BeginRequest() / host.EndRequest() around each request.
            app.Use(async (context, next) =>
            {
                // BeginRequest equivalent
                // Store HttpContext for Orchard components that need it (replaces
                // application.Context.Items["originalHttpContext"] = application.Context)
                context.Items["originalHttpContext"] = context;

                try
                {
                    _orchardHost?.BeginRequest();
                    await next(context);
                }
                finally
                {
                    // EndRequest equivalent
                    _orchardHost?.EndRequest();
                }
            });

            // --- MVC endpoint routing ---
            // Replaces RouteTable.Routes registration in RegisterRoutes().
            // The original RegisterRoutes() only called routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            // .axd resources do not exist in ASP.NET Core so no ignore route is needed.
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapRazorPages();

            // ------------------------------------------------------------------
            // 6. RUN
            // ------------------------------------------------------------------
            app.Run();
        }

        // ----------------------------------------------------------------------
        // Orchard host factory
        // Mirrors the private static HostInitialization(HttpApplication) method
        // from the original MvcApplication class.
        // OrchardStarter.CreateHost sets up the Autofac IoC container internally.
        // The MvcSingletons callback registered RouteTable.Routes, ModelBinders.Binders
        // and ViewEngines.Engines – all of which are managed by ASP.NET Core's own
        // service container now, so no equivalent Autofac registrations are needed.
        // ----------------------------------------------------------------------
        private static IOrchardHost HostInitialization()
        {
            var host = OrchardStarter.CreateHost(MvcSingletons);

            host.Initialize();

            // Prime the first shell so the first real HTTP request is fast.
            // Mirrors the original:
            //   host.BeginRequest();
            //   host.EndRequest();
            host.BeginRequest();
            host.EndRequest();

            return host;
        }

        // ----------------------------------------------------------------------
        // Autofac singleton registrations that were in the original MvcApplication.
        // In ASP.NET Core these services are provided by the framework; the lambda
        // is kept so OrchardStarter receives the same delegate signature it expects,
        // but no System.Web registrations are made (they don't exist in .NET 8).
        // ----------------------------------------------------------------------
        private static void MvcSingletons(Autofac.ContainerBuilder builder)
        {
            // System.Web.Routing.RouteTable.Routes      -> replaced by ASP.NET Core routing
            // System.Web.Mvc.ModelBinders.Binders        -> replaced by ASP.NET Core model binding
            // System.Web.Mvc.ViewEngines.Engines         -> replaced by ASP.NET Core Razor views
            //
            // No registrations required; method signature preserved for OrchardStarter compatibility.
        }
    }

    // --------------------------------------------------------------------------
    // OrchardWarmupMiddleware
    // ASP.NET Core equivalent of Orchard.WarmupStarter.WarmupHttpModule.
    //
    // The original IIS HTTP module served pre-generated static HTML warmup files
    // from App_Data/Warmup/*.html when the application was not yet initialised.
    // In ASP.NET Core we replicate the same behaviour: if a warmup file exists
    // for the requested path, stream it; otherwise pass the request through.
    // --------------------------------------------------------------------------
    public class OrchardWarmupMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<OrchardWarmupMiddleware> _logger;

        public OrchardWarmupMiddleware(
            RequestDelegate next,
            IWebHostEnvironment env,
            ILogger<OrchardWarmupMiddleware> logger)
        {
            _next  = next;
            _env   = env;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Derive the warmup file path from the request path.
            // The WarmupHttpModule convention: App_Data/Warmup/ + url-encoded path + ".html"
            var requestPath = context.Request.Path.ToString().TrimStart('/');
            var warmupFileName = requestPath.Replace("/", "_") + ".html";
            var warmupFilePath = Path.Combine(
                _env.ContentRootPath, "App_Data", "Warmup", warmupFileName);

            if (File.Exists(warmupFilePath))
            {
                _logger.LogInformation(
                    "Serving warmup file for path '{Path}'", context.Request.Path);

                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.SendFileAsync(warmupFilePath);
                return;
            }

            await _next(context);
        }
    }
}
