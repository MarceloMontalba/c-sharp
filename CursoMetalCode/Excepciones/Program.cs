using System.Data;
using System.Net.Http.Headers;

namespace Excepciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                throw new Exception("Lanzo un error porque puedo ;)");

                string archivo = File.ReadAllText(@"C:\Users\chelo\Documents\GitHub\curso-csharp-1\CursoMetalCode\Excepciones\saludo.txt");
                Console.WriteLine(archivo);

                string archivo2 = File.ReadAllText(@"C:\Users\chelo\Documents\GitHub\curso-csharp-1\CursoMetalCode\Excepciones\saludo2.txt");
                Console.WriteLine(archivo2);
            }
            catch (DirectoryNotFoundException e)
            {
                //Console.WriteLine(e.Message); // Lanza el mensaje por defecto que tiene 
                Console.WriteLine("El directorio ingresado no existe");
            }
            catch (Exception e)   // Se pueden encadenar catchs
            {
                //Console.WriteLine("Este catch atrapa cualquier error que pueda ocurrir dentro del try");
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("Me ejecuto con o sin error");
            }

            Console.WriteLine("El programa continua hasta aquí");
        }
    }
}