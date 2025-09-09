using RandomNumGenerator_MVVM.Model;
using RandomNumGenerator_MVVM.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace RandomNumGenerator_MVVM
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private RandomNumModel _RandomNumModel;
        private RandomNumViewModel _RandomNumViewModel;
        private MainWindow _mainWindow;

        public App()
        {
            Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            _mainWindow = new MainWindow(); 
            _RandomNumModel = new RandomNumModel();
            _RandomNumViewModel = new RandomNumViewModel(_RandomNumModel);
            _mainWindow.DataContext = _RandomNumViewModel;
            _mainWindow.Show();
        }
    }
}
