using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using AttendanceSystem.Data;
using AttendanceSystem.Forms;
using AttendanceSystem.Models;
using AttendanceSystem.Repositories;
using AttendanceSystem.Repositories.Interfaces;
using AttendanceSystem.Services;
using AttendanceSystem.Services.Background;
using AttendanceSystem.Services.Interfaces;

namespace AttendanceSystem
{
    internal static class Program
    {
        public static IServiceProvider? ServiceProvider { get; private set; }
        public static IConfiguration? Configuration { get; private set; }

        [STAThread]
        static void Main()
        {
            // Configurar aplicación
            ApplicationConfiguration.Initialize();

            // Construir configuración
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            Configuration = builder.Build();

            // Configurar Serilog
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(Configuration)
                .CreateLogger();

            // Configurar servicios
            var services = new ServiceCollection();
            ConfigureServices(services);

            ServiceProvider = services.BuildServiceProvider();

            try
            {
                // Iniciar aplicación con formulario de login
                var loginForm = ServiceProvider.GetRequiredService<FormLogin>();
                Application.Run(loginForm);
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "La aplicación falló al iniciar");
                MessageBox.Show($"Error crítico: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void ConfigureServices(ServiceCollection services)
        {
            // Configuración
            services.AddSingleton(Configuration!);

            // Logging
            services.AddLogging(configure =>
            {
                configure.AddSerilog();
            });

            // DbContext
            var connectionString = Configuration!.GetConnectionString("DefaultConnection");
            services.AddDbContext<AttendanceDbContext>(options =>
            {
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }, ServiceLifetime.Transient);

            // Repositorios
            services.AddTransient(typeof(IRepository<>), typeof(Repository<>));
            services.AddTransient<IEmployeeRepository, EmployeeRepository>();
            services.AddTransient<IAttendanceRepository, AttendanceRepository>();
            services.AddTransient<IUserRepository, UserRepository>();

            // Servicios
            services.AddSingleton<TicketPrinterService>(sp =>
            {
                var printerName = Configuration.GetValue<string>("PrinterSettings:DefaultPrinterName") ?? "GTP801";
                var maxRetries = Configuration.GetValue<int>("PrinterSettings:MaxPrintRetries");
                return new TicketPrinterService(printerName, maxRetries);
            });

            services.AddTransient<IAttendanceService, AttendanceService>();

            services.AddSingleton<RealtimeListenerService>();

            // Formularios
            services.AddTransient<FormLogin>();
            services.AddTransient<FormMain>();
            services.AddTransient<FormDashboard>();
            services.AddTransient<FormRealtimeMonitor>();
            services.AddTransient<FormEmployees>();
            services.AddTransient<FormEmployeeDetail>();
            services.AddTransient<FormDevices>();
            services.AddTransient<FormDeviceConfig>();
            services.AddTransient<FormAttendance>();
            services.AddTransient<FormPrinters>();
            services.AddTransient<FormPrinterConfig>();
            services.AddTransient<FormSchedules>();
            services.AddTransient<FormReports>();
            services.AddTransient<FormSettings>();
            services.AddTransient<FormUsers>();
        }

        public static void RestartApplication()
        {
            Application.Restart();
            Environment.Exit(0);
        }
    }
}
