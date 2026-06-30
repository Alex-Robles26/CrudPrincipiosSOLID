using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrudPrincipiosSOLID.Models;


namespace CrudPrincipiosSOLID.Services { 
    // PRINCIPIO I (Segregación de Interfaces - ISP):
    // Interfaz pequeña y enfocada SOLO en lo que necesita un Producto.
    public interface IProductoService
    {
        IEnumerable<Producto> ObtenerTodos();
        void Agregar(Producto producto);
        void Actualizar(Producto producto);
        void Eliminar(int id);
    }
}