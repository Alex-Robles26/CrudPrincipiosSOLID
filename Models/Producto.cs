using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudPrincipiosSOLID.Models
{
    // PRINCIPIO S (Responsabilidad Única - SRP): 
    // Esta clase SOLO sirve para definir cómo es un producto. 
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
    }
}
