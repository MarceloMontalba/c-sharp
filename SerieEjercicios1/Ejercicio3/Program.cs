using System.Collections;
using System.Linq;

namespace Ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Categoria> categorias = new List<Categoria>()
            {
                new Categoria(1, "Electrónica"),
                new Categoria(2, "Accesorios"),
            };

            List<Producto> productos = new List<Producto>()
            {
                new Producto(1, "Notebook Lenovo", 750000, 1, 10),
                new Producto(2, "Mouse Logitech", 25000, 2, 35),
                new Producto(3, "Teclado Mecánico", 65000, 2, 20),
                new Producto(4, "Monitor Samsung 24 pulgadas", 180000, 1, 8),
                new Producto(5, "Auriculares Sony", 85000, 2, 15),
                new Producto(6, "Tablet Samsung", 320000, 1, 12),
                new Producto(7, "Webcam HD", 45000, 2, 25),
                new Producto(8, "Disco SSD 1TB", 95000, 1, 18),
            };

            var listaCombinada = from p in productos
                                 join c in categorias on p.CategoriaId equals c.Id
                                 where (p.Precio * p.Stock) > 1500000
                                 orderby p.Precio * p.Stock descending
                                 select new
                                 {
                                     Nombre    = p.Nombre,
                                     Categoria = c.Nombre,
                                     ValorTotalInventario = p.Precio * p.Stock
                                 };

            foreach (var p in listaCombinada)
                Console.WriteLine($"Nombre: {p.Nombre}; Categoria: {p.Categoria}; Valor Total Inventario: {p.ValorTotalInventario}");
        }
    }

    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public Categoria(int id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }
    }

    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int CategoriaId { get; set; }
        public int Stock { get; set; }

        public Producto(int id, string nombre, decimal precio, int categoriaId, int stock)
        {
            Id = id;
            Nombre = nombre;
            Precio = precio;
            CategoriaId = categoriaId;
            Stock = stock;
        }
    }
}
