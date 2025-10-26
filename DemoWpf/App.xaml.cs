using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;

namespace DemoWpf
{
    public partial class App : Application
    {
        public new static App Current => (App)Application.Current;
        public IServiceProvider Services { get; }

        public App()
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            Services = serviceCollection.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("Aplikacja uruchomiona");
            Console.WriteLine("[INFO] Aplikacja uruchomiona");

            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("Aplikacja zamykana");
            Console.WriteLine("[INFO] Aplikacja zamykana");
            base.OnExit(e);
        }
    }
}
