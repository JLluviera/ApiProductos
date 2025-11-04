using System.Globalization;
using Microsoft.Identity.Client;

namespace ApiProductos.Models
{
    public class Producto
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Precio { get; set; }

        public string CreatedAt { get; set; } 

        public string UpdatedAt { get; set; }
    }
}
