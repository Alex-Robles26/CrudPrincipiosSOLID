using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using CrudPrincipiosSOLID.Models;
using CrudPrincipiosSOLID.Services;

namespace CrudPrincipiosSOLID.ViewModels
{

    // PRINCIPIO O (Abierto/Cerrado - OCP):
    // Esta clase está "cerrada" a modificaciones. Si mañana guardamos en SQL en vez de memoria, 
    // NO tocaremos ni una línea de este archivo.
    public partial class MainViewModel : ObservableObject
    {
        private readonly IProductoService _productoService;

        [ObservableProperty]
        private ObservableCollection<Producto> _productos;

        [ObservableProperty]
        private Producto _productoSeleccionado;

        [ObservableProperty]
        private string _nombreFormulario;

        [ObservableProperty]
        private decimal _precioFormulario;

        // PRINCIPIO D (Inversión de Dependencias - DIP):
        // NO hacemos "new MockProductoService()" aquí adentro. En su lugar, pedimos 
        // la abstracción (IProductoService) a través del constructor.
        public MainViewModel(IProductoService productoService)
        {
            _productoService = productoService;
            CargarProductos();
        }

        private void CargarProductos()
        {
            Productos = new ObservableCollection<Producto>(_productoService.ObtenerTodos());
        }

        partial void OnProductoSeleccionadoChanged(Producto value)
        {
            if (value != null)
            {
                NombreFormulario = value.Nombre;
                PrecioFormulario = value.Precio;
            }
        }

        [RelayCommand]
        private void Guardar()
        {
            if (string.IsNullOrWhiteSpace(NombreFormulario)) return;

            if (ProductoSeleccionado == null)
            {
                
                var nuevo = new Producto { Nombre = NombreFormulario, Precio = PrecioFormulario };
                _productoService.Agregar(nuevo);
            }
            else
            {
                ProductoSeleccionado.Nombre = NombreFormulario;
                ProductoSeleccionado.Precio = PrecioFormulario;
                _productoService.Actualizar(ProductoSeleccionado);
            }

            CargarProductos();
            Limpiar();
        }

        [RelayCommand]
        private void Eliminar()
        {
            if (ProductoSeleccionado != null)
            {
                _productoService.Eliminar(ProductoSeleccionado.Id);
                CargarProductos();
                Limpiar();
            }
        }

        [RelayCommand]
        private void Limpiar()
        {
            ProductoSeleccionado = null;
            NombreFormulario = string.Empty;
            PrecioFormulario = 0;
        }
    }
}