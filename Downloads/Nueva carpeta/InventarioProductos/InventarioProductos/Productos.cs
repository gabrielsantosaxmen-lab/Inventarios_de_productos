using System.ComponentModel.DataAnnotations;

namespace InventarioProductos
{
    public class Productos
    {
        [Key]
        public int id { get; set; }
        public string Producto { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}
