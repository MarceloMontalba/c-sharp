namespace Ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Producto> productos = new List<Producto>()
            {
                new Producto(){Id = 0, Nombre = "Lámpara de escritorio LED Plegable LumiSur Pro", Precio = 24990, Stock = 18},
                new Producto(){Id = 1, Nombre = "Termo térmico de acero Cordillera 750 ml", Precio = 15490, Stock = 43},
                new Producto(){Id = 2, Nombre = "Teclado mecánico compacto Ñuble K65", Precio = 49990, Stock = 7},
                new Producto(){Id = 3, Nombre = "Mochila urbana impermeable Araucanía 22 L", Precio = 32990, Stock = 0}
            };

            using StreamWriter archivo = new StreamWriter("productos.csv");
            archivo.WriteLine($"Id; Nombre; Precio; Stock;");

            foreach (var p in productos)
            {
                archivo.WriteLine($"{p.Id};{p.Nombre};{p.Precio};{p.Stock};");
            }
        }
    }
}
