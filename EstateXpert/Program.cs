using EstateXpert.Application.Interface.IRepositories;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Application.Services;
using EstateXpert.Infrastructure.Repositories;
using EstateXpert.Presentation.Forms;
using EstateXpert.Presentation.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Windows.Forms;

namespace EstateXpert.Presentation
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Initialize global exception handling first
            GlobalExceptionHandler.Initialize();
            
            // Clean up old log files (keep last 30 days)
            GlobalExceptionHandler.CleanupOldLogs(30);

            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
            System.Windows.Forms.Application.SetHighDpiMode(HighDpiMode.SystemAware);

            try
            {
                // Build configuration
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                // Setup dependency injection
                var services = new ServiceCollection();
                ConfigureServices(services, configuration);

                var serviceProvider = services.BuildServiceProvider();

                // Show login form
                var loginForm = serviceProvider.GetRequiredService<LoginForm>();
                System.Windows.Forms.Application.Run(loginForm);
            }
            catch (Exception ex)
            {
                // Use global exception handler for startup errors
                GlobalExceptionHandler.HandleException(ex, "Application Startup", isCritical: true);
            }
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            // Register Configuration
            services.AddSingleton<IConfiguration>(configuration);

            // Register Repositories with connection string
            services.AddScoped<IUserRepository>(sp => new UserRepository(connectionString));
            services.AddScoped<IPropertyRepository>(sp => new PropertyRepository(connectionString));
            services.AddScoped<IVisitRepository>(sp => new VisitRepository(connectionString));
            services.AddScoped<ICommissionRepository>(sp => new CommissionRepository(connectionString));
            services.AddScoped<ISubscriptionRepository>(sp => new SubscriptionRepository(connectionString));

            // Register Services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IPropertyService, PropertyService>();
            services.AddScoped<IVisitService, VisitService>();
            services.AddScoped<ICommissionService, CommissionService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();
            services.AddScoped<IWishlistService, WishlistService>();
            services.AddScoped<IFeedbackService, FeedbackService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IAIService, AIService>();

            // Register Forms
            services.AddTransient<LoginForm>();
            services.AddTransient<RegistrationForm>();
            services.AddTransient<PropertyManagementMainForm>();
            services.AddTransient<VendorDashboardMainForm>();
            services.AddTransient<AgentDashboardMainForm>();
            services.AddTransient<AdminDashboardMainForm>();
        }
    }
}

