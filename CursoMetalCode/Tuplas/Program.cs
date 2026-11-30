using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tuplas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            (string nombre, int edad) info = ("Marcelo Montalba", 28);
            Console.WriteLine(info);

            Console.WriteLine("===================================");
            info.nombre = "Alexander Montalba";
            Console.WriteLine($"Nombre: {info.nombre}.\nEdad: {info.edad}.");

            Console.WriteLine("===================================");
            var person = ("Manuelito", "Quezada");
            Console.WriteLine($"{person.Item1} {person.Item2}"); // Los valores siempre tendran las propiedades reservadas Item1, Item2, etc, con o si propiedades ya nombradas

            Console.WriteLine("===================================");
            var animalesChiquitos = new[]
            {
                (1, "Perrito"),
                (2, "Gatito"),
                (3, "Vaquita"),
                (4, "Jirafita"),
            };

            foreach (var animalito in animalesChiquitos)
            {
                Console.WriteLine($"{animalito.Item1}; {animalito.Item2}");
            }

            Console.WriteLine("===================================");
            (int codigo, string nombre)[] animalesChiquitos2 = new []
            {
                (1, "Perrito"),
                (2, "Gatito"),
                (3, "Vaquita"),
                (4, "Jirafita"),
            };

            foreach ((int codigo, string nombre) animalito in animalesChiquitos2)
            {
                Console.WriteLine($"{animalito.codigo}; {animalito.nombre}");
            }

            Console.WriteLine("===================================");
            var ciudad = getLocationCDMX();
            Console.WriteLine($"Latitud: {ciudad.lat}; Longitud: {ciudad.lng}; Nombre: {ciudad.name}");

            Console.WriteLine("===================================");
            var (latitud, _, _) = getLocationCDMX();  // En caso de que solo quiera solo algunos datos en especificos en variables, se les da lugar en la
            Console.WriteLine(latitud);              // tupla de asignación y los que no interesan se ponen con "_"
        }

        public static (float lat, float lng, string name) getLocationCDMX()
        {
            float lat = 19.12121f;
            float lng = -99.19212f;
            string name = "CDMX";

            return (lat, lng, name);
        }
    }
}
