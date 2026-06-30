using System.Windows;
using CrudPrincipiosSOLID.Services;
using CrudPrincipiosSOLID.ViewModels;

using CrudPrincipiosSOLID.Views;

namespace CrudPrincipiosSOLID
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            IProductoService servicio = new MockProductoService();

            // PRINCIPIO L (Sustitución de Liskov - LSP):
            // El ViewModel espera un "IProductoService". Nosotros le pasamos un "MockProductoService".
            // Como MockProductoService respeta la interfaz al 100%, la aplicación funciona perfectamente.
            // Si mañana le pasamos un "SqlProductoService", funcionará igual sin romperse.
            MainViewModel viewModel = new MainViewModel(servicio);

            Views.MainWindow window = new Views.MainWindow
            {
                DataContext = viewModel
            };

            window.Show();
        }
    }
}