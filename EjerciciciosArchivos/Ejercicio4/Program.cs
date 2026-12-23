using System.Text.Json;

namespace Ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productosCargados = CargarProductos("productos.csv");
            string productosJson = JsonSerializer.Serialize(productosCargados, new JsonSerializerOptions { WriteIndented = true});
            File.WriteAllText("productos.json", productosJson);

            List<Producto> listaDeJson = LeerProductosJson("productos.json");
            foreach (Producto p in listaDeJson)
            {
                Console.WriteLine($"Nombre: {p.Nombre}");
            }
        }

        static List<Producto> CargarProductos(string ruta)
        {
            List<Producto> productos = new List<Producto>();
            if (File.Exists(ruta))
            {
                StreamReader reader = new StreamReader(ruta);
                string fila;
                int contador = 1;

                while ((fila = reader.ReadLine()) != null)
                {
                    if (contador > 1)
                    {
                        string[] datos = fila.Split(";");

                        try
                        {
                            productos.Add(new Producto()
                            {
                                Id = Convert.ToInt32(datos[0]),
                                Nombre = datos[1],
                                Precio = Convert.ToInt32(datos[2]),
                                Stock = Convert.ToInt32(datos[3])
                            });
                        } catch (System.FormatException e)
                        {
                            Console.WriteLine($"La linea #{contador} tiene un error de formato.");
                            continue;
                        }
                    }

                    contador++;
                }
            } else
            {
                throw new FileNotFoundException();
            }

            return productos;
        }

        static List<Producto> LeerProductosJson(string ruta)
        {
            List<Producto> productos = new List<Producto>();
            
            if (File.Exists(ruta))
            {
                string contenidoJson = File.ReadAllText(ruta);
                productos = JsonSerializer.Deserialize<List<Producto>>(contenidoJson);
            } else
            {
                throw new FileNotFoundException();
            }

            return productos;
        }
    }
}
