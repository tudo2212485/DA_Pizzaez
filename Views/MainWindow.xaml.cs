using System.Windows;
using PizzaOrderingSystem.ViewModels;

namespace PizzaOrderingSystem.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}





