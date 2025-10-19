using System.Windows;

namespace PizzaOrderingSystem
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Tạo và hiển thị MainWindow
            var mainWindow = new Views.MainWindow();
            mainWindow.Show();
        }
    }
}


