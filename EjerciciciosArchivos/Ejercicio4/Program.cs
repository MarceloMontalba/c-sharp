namespace Ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productosCargados = CargarProductos("productos.csv");

            foreach (var fila in productosCargados)
            {
                Console.WriteLine($"Id:{fila.Id} ; Nombre: {fila.Nombre}; Precio: {fila.Precio}; Stock: {fila.Stock};");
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
    }
}
