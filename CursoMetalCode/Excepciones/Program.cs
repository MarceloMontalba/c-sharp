using System.IO;

namespace Excepciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string archivo = File.ReadAllText(@"C:\Users\chelo\Documents\GitHub\curso-csharp-1\CursoMetalCode\Excepciones\saludo.txt");
            Console.WriteLine(archivo);

            string archivo = File.ReadAllText(@"C:\Users\chelo\Documents\GitHub\curso-csharp-1\CursoMetalCode\Excepciones\saludo2.txt");
            Console.WriteLine(archivo);
        }
    }
}
