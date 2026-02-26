using System.Configuration;
using System.Data;
using System.Windows;

namespace AntColonyWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            Startup += new StartupEventHandler(App_StartUp);
        }

        private void App_StartUp(object? sender, StartupEventArgs e)
        {

        }
    }

}
