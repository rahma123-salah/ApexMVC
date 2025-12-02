using Apex.Core;
using Apex.Core.Data;
using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure;
using Apex.Core.Services.Users;
using Apex.Data;
using Apex.Service;
using Apex.Web.Infrastructure;
using Apex.Web.Resources;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Apex.Web
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            Env = env;
        }

        public IConfiguration Configuration { get; private set; }
        public static IServiceProvider ServiceProvider { get; private set; }
        public IWebHostEnvironment Env { get; private set; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.TryAddTransient<IHttpContextAccessor, HttpContextAccessor>();

            services.AddScoped(sp => new DbParams
            {
                GetCurrentUserCallback = () =>
                {
                    var iden = sp.GetService<IHttpContextAccessor>()?.HttpContext?.User;
                    if (iden != null)
                    {
                        return sp.GetService<UserManager<User>>().GetUserAsync(
                            iden).ConfigureAwait(false).GetAwaiter().GetResult();
                    }
                    return null;
                }
            });

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

            services.AddSignalR();
            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));

            services.AddScoped<DbContext, ApplicationDbContext>();
            services.AddScoped<ApplicationDbContext>();

            services.AddHttpClient();

            services.AddScoped(typeof(IRepository<>), typeof(RepositoryBase<>));
            services.AddControllers(
                options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

            // Auto-register services by convention
            var servicesAssembly = typeof(IUserService).Assembly;
            var rg = new Regex("^I[A-Z][A-Za-z0-9]+Service$");
            var serviceInterfaces = servicesAssembly
                .GetExportedTypes()
                .Where(t => t.IsInterface && rg.IsMatch(t.Name));

            foreach (var service in serviceInterfaces)
            {
                var impl = servicesAssembly.GetExportedTypes()
                    .Where(t => t.IsClass && !t.IsAbstract && t.Name == service.Name.Substring(1) && service.IsAssignableFrom(t))
                    .FirstOrDefault();
                if (impl != null)
                {
                    services.AddScoped(service, impl);
                }
            }

            // Enhanced Identity configuration
            services.Configure<IdentityOptions>(options =>
            {
                // Password settings - Consider making these stronger for production
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 8;
                options.Password.RequiredUniqueChars = 1;

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User settings
                options.User.RequireUniqueEmail = true;

                // Sign in settings
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedAccount = false;
            });

            services.AddIdentity<User, Role>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            services.ConfigureApplicationCookie(options =>
            {
                // Cookie settings
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.ExpireTimeSpan = TimeSpan.FromDays(3);
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.SlidingExpiration = true;
            });

            services.AddLocalization(o => o.ResourcesPath = "Resources");
            services.AddDistributedMemoryCache();
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

#if DEBUG
            services.AddCors(options =>
            {
                options.AddPolicy("AllowNullOrigin",
                    builder =>
                    {
                        builder.WithOrigins("null").AllowAnyHeader().AllowAnyMethod();
                    });
            });
#endif

            var mvcBuilder = services.AddControllersWithViews(config =>
            {
                // Removed global authorization filter - now controllers/actions need explicit [Authorize] attribute
                config.Filters.Add(new RequestSizeLimitAttribute(1024 * 1024 * 10)); // 10MB limit
            })
            .AddViewLocalization(o => o.ResourcesPath = "Resources")
            .AddDataAnnotationsLocalization(o =>
            {
                o.DataAnnotationLocalizerProvider = (type, factory) =>
                {
                    var assemblyName = new AssemblyName(typeof(SharedResources)
                        .GetTypeInfo().Assembly.FullName);
                    return factory.Create("SharedResource", assemblyName.Name);
                };
            })
            .AddNewtonsoftJson()
            .SetCompatibilityVersion(CompatibilityVersion.Version_3_0);

#if DEBUG
            if (Env.IsDevelopment())
            {
                mvcBuilder.AddRazorRuntimeCompilation();
            }
#endif

            // AutoMapper configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new AutoMapperProfile(cfg, Assembly.GetExecutingAssembly()));
            });

            services.AddSingleton<SharedViewLocalizer>();
            services.AddSingleton(config);
            services.AddSingleton(config.CreateMapper());
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "<Pending>")]
        public void Configure(IApplicationBuilder app, IServiceProvider serviceProvider)
        {
            ServiceProvider = app.ApplicationServices;

            if (Env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
                app.UseHttpsRedirection();
            }

            // Security headers middleware
            app.Use(async (context, next) =>
            {
                context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                context.Response.Headers["Pragma"] = "no-cache";
                context.Response.Headers["Expires"] = "0";
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                context.Response.Headers["X-Frame-Options"] = "DENY";
                context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
                await next();
            });

            var cacheForSeconds = Env.IsDevelopment() ? 600 : 604800;

            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = ctx => ctx.Context.Response.Headers.Append(
                    "Cache-Control", $"public, max-age={cacheForSeconds}")
            });

            app.UseRouting();

#if DEBUG
            app.UseCors();
#endif

            app.UseAuthentication();

            IList<CultureInfo> supportedCultures = new List<CultureInfo>
            {
                new CultureInfo("en"),
                new CultureInfo("ar"),
            };

            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures
            }.AddInitialRequestCultureProvider(new AppRequestCultureProvider()));

            app.UseAuthorization();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                // Route configuration
                // Unauthenticated users will be redirected to /Account/Login
                // Authenticated users will see Home/Index
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // You can also add a specific route for login
                endpoints.MapControllerRoute(
                    name: "login",
                    pattern: "login",
                    defaults: new { controller = "Account", action = "Login" });
            });

            // Database seeding
            using (var serviceScope = serviceProvider.GetService<IServiceScopeFactory>().CreateScope())
            using (var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>())
            using (var userManager = serviceScope.ServiceProvider.GetService<UserManager<User>>())
            using (var roleManager = serviceScope.ServiceProvider.GetService<RoleManager<Role>>())
            {
                context.Database.Migrate();
                SeedDatabase(context, userManager, roleManager)
                    .ConfigureAwait(false).GetAwaiter().GetResult();
            }
        }

        private static async Task SeedDatabase(ApplicationDbContext dbContext,
            UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            // Check if users already exist to prevent duplicates
            var existingSuperAdmin = await userManager.FindByEmailAsync("admin@Apex.com");
            if (existingSuperAdmin != null)
                return;

            #region Admin User & Roles
            User superAdminUser;
            User adminUser;

            var superAdminResult = await userManager.CreateAsync(superAdminUser = new User
            {
                FirstName = "System",
                LastName = "Admin",
                UserName = "admin@Apex.com",
                Email = "admin@Apex.com",
                IsActive = true,
                ImageUrl = "d",
                Language = "en",
                EmailConfirmed = true
            }, "Admin@123");

            if (!superAdminResult.Succeeded)
            {
                throw new Exception($"Failed to create super admin: {string.Join(", ", superAdminResult.Errors.Select(e => e.Description))}");
            }

            var adminResult = await userManager.CreateAsync(adminUser = new User
            {
                FirstName = "Anjum",
                LastName = "Admin",
                UserName = "anjum@Apex.com",
                Email = "anjum@Apex.com",
                IsActive = true,
                ImageUrl = "d",
                Language = "en",
                EmailConfirmed = true
            }, "Anjum@123");

            if (!adminResult.Succeeded)
            {
                throw new Exception($"Failed to create admin: {string.Join(", ", adminResult.Errors.Select(e => e.Description))}");
            }

            // Ensure Admin role exists
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new Role { Name = "Admin" });
            }

            // Assign roles
            await userManager.AddToRoleAsync(superAdminUser, "Admin");
            await userManager.AddToRoleAsync(adminUser, "Admin");

            #endregion
        }
    }
}