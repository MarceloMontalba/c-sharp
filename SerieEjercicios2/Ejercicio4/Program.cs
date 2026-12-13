using System.Linq;

namespace Ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Libro> listaLibros = new List<Libro>()
            {
                new Libro(1, "Cien años de soledad", "Gabriel García Márquez", 1967),
                new Libro(2, "1984", "George Orwell", 1949),
                new Libro(3, "El Principito", "Antoine de Saint-Exupéry", 1943),
                new Libro(4, "Rayuela", "Julio Cortázar", 1963),
                new Libro(5, "Fahrenheit 451", "Ray Bradbury", 1953)
            };

            List<Prestamo> listaPrestamos = new List<Prestamo>()
            {
                new Prestamo(1, 1, "Camila Rojas", true),
                new Prestamo(2, 2, "Matías Soto", false),
                new Prestamo(3, 3, "Valentina Muñoz", true),
                new Prestamo(4, 1, "Sebastián Paredes", false),
                new Prestamo(5, 4, "Fernanda Núñez", true),
                new Prestamo(6, 5, "Diego Contreras", false),
            };

            var listaCruzada = (from p in listaPrestamos
                               join l in listaLibros on p.LibroId equals l.Id
                               orderby l.Titulo ascending
                               select new { 
                                   TituloLibro = l.Titulo,
                                   NombreSocio = p.NombreSocio,
                                   Estado = p.Devuelto? "Devuelto" : "Pendiente"
                               }).ToList();

            foreach (var fila in listaCruzada)
            {
                Console.WriteLine($"Titulo Libro : {fila.TituloLibro}; Nombre Socio: {fila.NombreSocio}; Estado: {fila.Estado}");
            }

            Console.WriteLine("======================================================================================");
            var infoLibros = ObtenerInfoLibros(listaLibros);

            Console.WriteLine($"N° Libros: {infoLibros.TotalLibros}");
            Console.WriteLine($"Libro Más Antiguo: {infoLibros.LibroMasAntiguo}");
            Console.WriteLine($"Libro Menos Antiguo: {infoLibros.LibroMasReciente}");

        }

        static (int TotalLibros, string LibroMasAntiguo, string LibroMasReciente) ObtenerInfoLibros(List<Libro> listaLibros)
        {
            int numeroLibros = listaLibros.Count;
            string libroMasAntiguo   = listaLibros.OrderBy(l => l.AnioPublicacion).First().Titulo;
            string libroMenosAntiguo = listaLibros.OrderByDescending(l => l.AnioPublicacion).First().Titulo;

            return (numeroLibros, libroMasAntiguo, libroMenosAntiguo);
        }
    }
}
