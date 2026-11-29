using System.Collections.Generic;

namespace Listas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>()
            {
                3, 1, 56, 342, 21, 90
            };

            Listar.Show(numbers);

            // Sort
            numbers.Sort();

            Listar.Show(numbers);

            Console.WriteLine("=================================");

            // IndexOf
            Console.WriteLine(numbers.IndexOf(342));

            // Insert
            numbers.Insert(3, 5);
            Listar.Show(numbers);

            Console.WriteLine("=================================");
            
            // Containts
            Console.WriteLine(numbers.Contains(342));
        }
    }

    public class Listar
    {
        public static void Show(List<int> lista)
        {
            Console.WriteLine("============CONTENIDO============");
            foreach (var elemento in lista)
            {
                Console.WriteLine(elemento);
            }
        }
    }
}
