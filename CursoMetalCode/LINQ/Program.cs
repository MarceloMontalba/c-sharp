using System.Collections.Generic;
using System.Linq;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Person> personas = new List<Person>()
            {
                new Person(){Name = "Marcelo Montalba", Age = 28, Ciudad = "Temuco"},
                new Person(){Name = "Alexander Montalba", Age = 14, Ciudad = "Galvarino"},
                new Person(){Name = "Eliana Geisser", Age = 83, Ciudad = "Galvarino"},
                new Person(){Name = "Arlyne Montalba", Age = 23, Ciudad = "Temuco"},
            };

            foreach(var e in personas)
                Console.WriteLine(e);

            Console.WriteLine("\n==================================================\n");

            var personasGalvarino = from p in personas
                                    where p.Ciudad == "Galvarino"
                                    select p;

            foreach(Person e in personasGalvarino)
            {
                Console.WriteLine(e);
            }

            Console.WriteLine("\n==================================================\n");

            var personasTemuco = from p in personas
                                 where p.Ciudad == "Temuco"
                                 select new     // Con un objeto anonimo se pueden renombrar los campos
                                 {
                                     Nombre = p.Name,
                                     Edad   = p.Age,
                                     City   = p.Ciudad,
                                 };

            foreach (var e in personasTemuco)
            {
                Console.WriteLine($"Nombre : {e.Nombre}, Edad : {e.Edad}, Ciudad: {e.City}");
            }

            Console.WriteLine("\n==================================================\n");

            var personasOrdenadasAsc =  from p in personas
                                        orderby p.Name 
                                        select new     // Con un objeto anonimo se pueden renombrar los campos
                                        {
                                            Nombre = p.Name,
                                            Edad = p.Age,
                                            City = p.Ciudad,
                                        };

            foreach (var e in personasOrdenadasAsc)
            {
                Console.WriteLine($"Nombre : {e.Nombre}, Edad : {e.Edad}, Ciudad: {e.City}");
            }

            Console.WriteLine("\n==================================================\n");

            var personasOrdenadasDesc = from p in personas
                                       where p.Name == "Marcelo Montalba" || 
                                             p.Name == "Eliana Geisser"
                                       orderby p.Name descending
                                       select new     // Con un objeto anonimo se pueden renombrar los campos
                                       {
                                           Nombre = p.Name,
                                           Edad = p.Age,
                                           City = p.Ciudad,
                                       };

            foreach (var e in personasOrdenadasDesc)
            {
                Console.WriteLine($"Nombre : {e.Nombre}, Edad : {e.Edad}, Ciudad: {e.City}");
            }
        }
    }

    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Ciudad { get; set; }

        public override string ToString()
        {
            return $"Name : {Name}, Age : {Age}, Ciudad : {Ciudad}";
        }
    }
}
