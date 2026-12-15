using Blazored.LocalStorage;
using Castle.DynamicProxy;
using FluentValidation;
using MagFlow.BLL.ApplicationMonitor;
using MagFlow.BLL.Helpers;
using MagFlow.BLL.Helpers.Auth;
using MagFlow.BLL.Hubs;
using MagFlow.BLL.Security;
using MagFlow.BLL.Security.Handlers;
using MagFlow.BLL.Services;
using MagFlow.BLL.Services.Interfaces;
using MagFlow.BLL.Services.Notifications;
using MagFlow.DAL.Repositories.CompanyScope;
using MagFlow.DAL.Repositories.CompanyScope.Interfaces;
using MagFlow.DAL.Repositories.CoreScope;
using MagFlow.DAL.Repositories.CoreScope.Interfaces;
using MagFlow.Domain.CoreScope;
using MagFlow.EF;
using MagFlow.EF.MultiTenancy;
using MagFlow.Shared.Models.Settings;
using MagFlow.Shared.Validators;
using MagFlow.Shared.Validators.Resources;
using MagFlow.Web.HealthChecks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Localization;
using MudBlazor;
using MudBlazor.Services;
using MudExtensions.Services;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace MagFlow.Web.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMagFlowServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSignalR();
            services.AddMudServices(config =>
            {
                config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
                config.SnackbarConfiguration.MaxDisplayedSnackbars = 5;
                config.SnackbarConfiguration.PreventDuplicates = true;
                config.SnackbarConfiguration.NewestOnTop = true;
                config.SnackbarConfiguration.ShowCloseIcon = true;
                config.SnackbarConfiguration.VisibleStateDuration = 7000;
                config.SnackbarConfiguration.HideTransitionDuration = 500;
                config.SnackbarConfiguration.ShowTransitionDuration = 500;
                config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
            });
            services.AddRazorComponents()
                .AddInteractiveServerComponents();
            services.AddBlazoredLocalStorage();
            services.AddMudExtensions();

            services.RegisterScopes();
            services.ConfigureDbContext();
            services.ConfigureAuthorization();

            services.AddHttpClient();
            services.AddScoped(sp =>
            {
                var httpContextAccessor = sp.GetRequiredService<IHttpContextAccessor>();
                var context = httpContextAccessor.HttpContext;
                string baseUri = context != null ? $"{context.Request.Scheme}://{context.Request.Host}{context.Request.PathBase}/" : "http://localhost";
                var handler = new HttpClientHandler
                {
                    UseCookies = true,
                    CookieContainer = new System.Net.CookieContainer()
                };
                return new HttpClient(handler)
                {
                    BaseAddress = new Uri(baseUri)
                };
            });
            services.AddSingleton<IServerNotificationService, ServerNotificationsService>();
            services.AddSingleton<IUserIdProvider, HubUserIdProvider>();
            services.AddValidatorsFromAssembly(typeof(BaseValidator).Assembly);
            
            services.AddLocalization();
            services.ConfigureOpenTelemetry();
            services.AddHttpContextAccessor();
            services.AddMemoryCache();

            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders =
                    Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor |
                    Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto;

                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
            });

            services.AddHostedService<ApplicationMonitorHostedService>();

            services.AddMagFlowHealthChecks();
            return services;
        }

        private static IServiceCollection AddMagFlowHealthChecks(this IServiceCollection services)
        {
            services.AddHealthChecks()
                .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "live" })
                .AddCheck<SqlServerPingHealthCheck>("sql", tags: new[] { "ready" });

            return services;
        }

        private static void ConfigureDbContext(this IServiceCollection services)
        {
            services.AddScoped<ITenantProvider, TenantProvider>();
            services.AddScoped<ICompanyContext, CompanyContext>();
            services.AddScoped<ICoreDbContextFactory, CoreDbContextFactory>();
            services.AddScoped<ICompanyDbContextFactory, CompanyDbContextFactory>();
            services.AddDbContextFactory<CoreDbContext, CoreDbContextFactory>();
        }

        private static void ConfigureAuthorization(this IServiceCollection services)
        {
            services.AddCascadingAuthenticationState();
            services.AddScoped<IdentityUserAccessor>();
            services.AddScoped<IdentityRedirectManager>();

            services.AddAuthentication(o =>
                {
                    o.DefaultScheme = IdentityConstants.ApplicationScheme;
                    o.DefaultSignOutScheme = IdentityConstants.ApplicationScheme;
                    o.DefaultSignInScheme = IdentityConstants.ExternalScheme;
                })
                .AddIdentityCookies();
            services.AddAuthorization(options => options.AddPolicies());
            services.AddIdentityCore<ApplicationUser>(options =>
                {
                    options.Stores.MaxLengthForKeys = 128;
                    options.SignIn.RequireConfirmedEmail = true;
                    options.Lockout = new LockoutOptions()
                    {
                        MaxFailedAccessAttempts = 10,
                        DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1)
                    };
                })
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<CoreDbContext>()
                .AddUserManager<UserManager<ApplicationUser>>()
                .AddRoleManager<RoleManager<ApplicationRole>>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            services.AddSingleton<IAuthorizationPolicyProvider, DynamicAuthorizationPolicyProvider>();
            services.AddScoped<IAuthorizationHandler, RoleOrPermissionHandler>();
            services.AddScoped<IAuthorizationHandler, PermissionHandler>();
            services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
            services.AddScoped<UserManager<ApplicationUser>>();
            services.AddScoped<RoleManager<ApplicationRole>>();
            services.AddScoped<SignInManager<ApplicationUser>>();
            services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, AppClaimsPrincipalFactory>();
            services.AddScoped<IEmailSender<ApplicationUser>>(sp => sp.GetRequiredService<IEmailService>());
            services.AddScoped<IUserStore<ApplicationUser>, FactoryUserStore>();
            services.AddScoped<IRoleStore<ApplicationRole>, FactoryRoleStore>();

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Login";
                options.LogoutPath = "/Logout";
                options.AccessDeniedPath = "/Denied";

                options.Cookie.MaxAge = TimeSpan.FromHours(12);
                options.SlidingExpiration = true;

                options.Cookie.Name = "MagFlow.Auth";
                options.Cookie.Path = "/";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });
        }

        private static void RegisterScopes(this IServiceCollection services)
        {
            services.RegisterRepositories();
            // services.RegisterServices();
            // Use instead of standard services.RegisterServices()
            // It uses SecurityInterceptor as middleware between blazor pages code and BLL services
            // It checks user permissions to functions/methods with attribute MinimumRole/MustHaveRole
            services.RegisterServicesWithProxy();

            services.AddSingleton<IUserRevocationService, UserRevocationService>();
        }

        private static void RegisterServices(this IServiceCollection services)
        {
            // Core scope
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IEventService, EventService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IRoleService, RoleService>();

            // Company scope
            services.AddScoped<IItemService, ItemService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IWarehouseService, WarehouseService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IContractorService, ContractorService>();
            services.AddScoped<IStockMovementService, StockMovementService>();

            services.RegisterCommonServices();
        }

        private static void RegisterServicesWithProxy(this IServiceCollection services)
        {
            services.AddScoped<SecurityInterceptor>();

            // Core scope
            services.AddScoped<UserService>();
            services.AddScoped<EventService>();
            services.AddScoped<CompanyService>();
            services.AddScoped<RoleService>();
            services.AddScoped<IUserService>(sp => sp.GetRequiredService<UserService>().WithProxy<IUserService>(sp));
            services.AddScoped<IEventService>(sp => sp.GetRequiredService<EventService>().WithProxy<IEventService>(sp));
            services.AddScoped<ICompanyService>(sp => sp.GetRequiredService<CompanyService>().WithProxy<ICompanyService>(sp));
            services.AddScoped<IRoleService>(sp => sp.GetRequiredService<RoleService>().WithProxy<IRoleService>(sp));

            // Company scope
            services.AddScoped<ItemService>();
            services.AddScoped<ProductService>();
            services.AddScoped<OrderService>();
            services.AddScoped<WarehouseService>();
            services.AddScoped<ContractorService>();
            services.AddScoped<StockMovementService>();
            services.AddScoped<IItemService>(sp => sp.GetRequiredService<ItemService>().WithProxy<IItemService>(sp));
            services.AddScoped<IProductService>(sp => sp.GetRequiredService<ProductService>().WithProxy<IProductService>(sp));
            services.AddScoped<IOrderService>(sp => sp.GetRequiredService<OrderService>().WithProxy<IOrderService>(sp));
            services.AddScoped<IWarehouseService>(sp => sp.GetRequiredService<WarehouseService>().WithProxy<IWarehouseService>(sp));
            services.AddScoped<IContractorService>(sp => sp.GetRequiredService<ContractorService>().WithProxy<IContractorService>(sp));
            services.AddScoped<IStockMovementService>(sp => sp.GetRequiredService<StockMovementService>().WithProxy<IStockMovementService>(sp));

            services.RegisterCommonServices();
        }

        private static void RegisterCommonServices(this IServiceCollection services)
        {
            services.AddScoped<INetworkService, NetworkService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<ILocalCacheService, LocalCacheService>();    
            services.AddScoped<ClientNotificationService>();
        }

        private static void RegisterRepositories(this IServiceCollection services)
        {
            // Core Scope
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<IEventLogRepository, EventLogRepository>();
            services.AddScoped<ISessionRepository, SessionRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IModuleRepository, ModuleRepository>();

            // Company Scope
            services.AddScoped<IContractorRepository, ContractorRepository>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddScoped<IItemRepository, ItemRepository>();
            services.AddScoped<ILocalUserRepository, LocalUserRepository>();
            services.AddScoped<IMachineRepository, MachineRepository>();
            services.AddScoped<IOrderRepository,  OrderRepository>();
            services.AddScoped<IProcessRepository, ProcessRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IUnitRepository, UnitRepository>();
            services.AddScoped<IProductTypeRepository, ProductTypeRepository>();
            services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
            services.AddScoped<IProductParameterRepository, ProductParameterRepository>();
            services.AddScoped<IParameterRepository, ParameterRepository>();
            services.AddScoped<IWarehouseRepository, WarehouseRepository>();
            services.AddScoped<IWorkingHourRepository, WorkingHourRepository>();
            services.AddScoped<IWorkDayRepository, WorkDayRepository>();
            services.AddScoped<IStockMovementRepository, StockMovementRepository>();
            services.AddScoped<IStocktakeRepository, StocktakeRepository>();
        }

        private static void ConfigureOpenTelemetry(this IServiceCollection services)
        {
            if (AppSettings.OtelSettings == null || !AppSettings.OtelSettings.Enabled || string.IsNullOrEmpty(AppSettings.OtelSettings.Address))
                return;
            services.AddOpenTelemetry()
               .WithTracing(tracing =>
               {
                   tracing
                       .AddSource("MagFlowActivitySource")
                       .AddAspNetCoreInstrumentation()
                       .AddHttpClientInstrumentation()
                       .SetResourceBuilder(ResourceBuilder.CreateDefault()
                           .AddService("MagFlow")
                           .AddTelemetrySdk())
                       .AddOtlpExporter(options => options.Endpoint = new Uri(AppSettings.OtelSettings.Address));
               })
               .WithMetrics(metrics =>
               {
                   metrics
                       .AddMeter("MagFlowMetrics")
                       .AddAspNetCoreInstrumentation()
                       .AddHttpClientInstrumentation()
                       .SetResourceBuilder(ResourceBuilder.CreateDefault()
                           .AddService("MagFlow")
                           .AddTelemetrySdk())
                       .AddOtlpExporter(options => options.Endpoint = new Uri(AppSettings.OtelSettings.Address));
               });
        }

        private static TInterface WithProxy<TInterface>(this TInterface target, IServiceProvider sp) where TInterface : class
        {
            var proxyGenerator = new ProxyGenerator();
            var interceptor = sp.GetRequiredService<SecurityInterceptor>();

            return proxyGenerator.CreateInterfaceProxyWithTarget<TInterface>(
                target,
                interceptor.ToInterceptor());
        }
    }
}
