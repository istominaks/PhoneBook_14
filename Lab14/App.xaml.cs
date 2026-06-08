using System;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Services;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class App : Application
    {
        private IServiceProvider _sp;
        private MainWindow _mainWindow;

        public App()
        {
            var services = new ServiceCollection();

            services.AddDbContextFactory<PhoneBookDbContext>(options =>
                options.UseSqlServer(
                    "Data Source=TASHIROTH\\DIE;Initial Catalog=PhoneBookDB;Integrated Security=True;TrustServerCertificate=True"));

            services.AddSingleton<INavigationService, NavigationService>();

            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<ContactEditViewModel>();
            services.AddTransient<AboutViewModel>();

            services.AddSingleton<MainWindowViewModel>();

            services.AddSingleton<MainWindow>(provider =>
            {
                var window = new MainWindow();
                window.DataContext = provider.GetService<MainWindowViewModel>();
                return window;
            });

            _sp = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            _mainWindow = _sp.GetService<MainWindow>();
            _mainWindow.Show();
            _mainWindow.Closed += (s, args) =>
            {
                if (_mainWindow.DataContext is IDisposable vm)
                {
                    vm.Dispose();
                }
                Current.Shutdown();
            };
        }
    }
}