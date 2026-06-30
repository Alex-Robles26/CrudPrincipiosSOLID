using System.Collections.Generic;
using System.Linq;
using CrudPrincipiosSOLID.Models;

namespace CrudPrincipiosSOLID.Services
{
    public class MockProductoService : IProductoService
    {
        private readonly List<Producto> _productos = new();
        private int _nextId = 1;

        public IEnumerable<Producto> ObtenerTodos() => _productos.ToList();

        public void Agregar(Producto producto)
        {
            producto.Id = _nextId++;
            _productos.Add(producto);
        }

        public void Actualizar(Producto producto)
        {
            var existente = _productos.FirstOrDefault(p => p.Id == producto.Id);
            if (existente != null)
            {
                existente.Nombre = producto.Nombre;
                existente.Precio = producto.Precio;
            }
        }

        public void Eliminar(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto != null) _productos.Remove(producto);
        }
    }
}