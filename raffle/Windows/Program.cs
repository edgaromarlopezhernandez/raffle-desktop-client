using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Raffle.Services;
using Raffle.Util;
using Raffle.Windows;
using YourNamespace.Services;

namespace raffle.Windows
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // Configure the service provider
            var serviceProvider = new ServiceCollection()
                .AddSingleton<ApiService>()
                .AddSingleton<BackendManager>()
                .AddSingleton<CustomAppContext>()
                .AddTransient<SelectRaffleView>()
                .AddTransient<PrincipalView>()
                .AddTransient<CreateRaffleView>()
                .AddTransient<MenuView>()
                .AddTransient<DashboardView>()
                .AddTransient<BoletosView>()
                //.AddTransient<SellTicketView>()
                //.AddTransient<EditTicketView>()
                .BuildServiceProvider();
            // Start the application
            var principalView = serviceProvider.GetRequiredService<PrincipalView>();
            Application.Run(principalView);
        }
    }
}