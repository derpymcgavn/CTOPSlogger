using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using CTOPSlogger.Persistence;
using CTOPSlogger.Services;

namespace CTOPSlogger
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();
            string dbPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "AGR","CTOPS","ctops.db");
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(dbPath));
            services.AddDbContext<AppDbContext>(opt => opt.UseSqlite($"Data Source={dbPath}"));
            services.AddScoped<TicketRepository>();
            services.AddScoped<OpsLogRepository>();
            // TODO: add user/session service

            var provider = services.BuildServiceProvider();
            using (var scope = provider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate();
            }

            Application.Run(new Form1()); // later resolve via DI
        }
    }
}
