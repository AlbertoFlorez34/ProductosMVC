using ProductosMVC.Models;

namespace ProductosMVC.Data
{
    public static class ProductoRepository
    {
        public static List<Producto> Productos = new List<Producto>
    {
        new Producto { Id = 1, Nombre = "Teclado", Precio = 100, Stock = 10 },
        new Producto { Id = 2, Nombre = "Mouse", Precio = 50, Stock = 20 }
    };
    }
}
