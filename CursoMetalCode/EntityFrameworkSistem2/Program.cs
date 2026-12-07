using BD.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Linq;

namespace EntityFrameworkSistem2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DbContextOptionsBuilder<CsharpDbContext> optionsBuilder = new DbContextOptionsBuilder<CsharpDbContext>();
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-U1LE0SC\SQLEXPRESS;Database=CSharpDB;User Id=chelo1;Password=root;TrustServerCertificate=True;");

            bool again = true;
            int op = 0;

            do
            {
                try
                {
                    op = int.Parse(UserInput());

                    switch (op)
                    {
                        case 1:
                            Show(optionsBuilder);
                            break;
                        case 2:
                            Add(optionsBuilder);
                            break;
                        case 3:
                            Edit(optionsBuilder);
                            break;
                        case 4:
                            Delete(optionsBuilder);
                            break;
                        case 5:
                            Console.Clear();
                            break;
                        case 6:
                            again = false;
                            break;
                    }
                }
                catch (FormatException e)
                {
                    Console.WriteLine("+-----------------------------------------------------------------------------+");
                    Console.WriteLine("| ADVERTENCIA: El formato ingresado es inválido. Por favor digite un número . |");
                    Console.WriteLine("+-----------------------------------------------------------------------------+");
                }

            } while (again);
        }

        public static string UserInput()
        {
            string opcionElegida = "";
            Console.WriteLine("------------------------------------ Menú -------------------------------------");
            Console.WriteLine("1. Mostrar.");
            Console.WriteLine("2. Crear.");
            Console.WriteLine("3. Editar.");
            Console.WriteLine("4. Eliminar.");
            Console.WriteLine("5. Limpiar Pantalla.");
            Console.WriteLine("6. Salir.");
            Console.WriteLine("-------------------------------------------------------------------------------");
            Console.Write("Opción seleccionada: ");
            opcionElegida = Console.ReadLine();
            Console.WriteLine("-------------------------------------------------------------------------------");

            return opcionElegida;
        }

        public static void Show(DbContextOptionsBuilder<CsharpDbContext> optionsBuilder)
        {
            using (CsharpDbContext context = new CsharpDbContext(optionsBuilder.Options))
            {
                var persons = context.People.Include(p => p.Location).ToList(); // Con expresiones Lambda
                var persons2 = (from p in persons
                               where p.LocationId == 1
                               select p).ToList();

                foreach(Person p in persons)
                    Console.WriteLine($"Id: {p.Id}; Name: {p.Name}; Age: {p.Age}; City: {p.Location.City}; Country: {p.Location.Country}");
            }
        }

        public static void Add(DbContextOptionsBuilder<CsharpDbContext> optionsBuilder)
        {
            Console.WriteLine("Agregar nueva Persona");
            using (var context = new CsharpDbContext(optionsBuilder.Options))
            {
                string name;
                int age;
                int locationId;

                Console.Write("Nombre de la persona: "); name = Console.ReadLine();
                Console.Write("Edad de la persona: "); age = int.Parse(Console.ReadLine());
                Console.Write("ID de la localización de la persona: "); locationId = int.Parse(Console.ReadLine());

                Person person = new Person()
                {
                    Name = name,
                    Age = age,
                    LocationId = locationId
                };

                context.Add(person);
                context.SaveChanges();
            }
        }

        public static void Edit(DbContextOptionsBuilder<CsharpDbContext> optionsBuilder)
        {
            Console.WriteLine("Editar persona: ");

            int idPerson;
            Console.Write("Ingresa el codigo de la persona a editar: "); idPerson = int.Parse(Console.ReadLine());
            using (var context = new CsharpDbContext(optionsBuilder.Options))
            {
                Person personaBuscada = context.People.Find(idPerson);

                if (personaBuscada != null)
                {
                    string name;
                    int age;
                    int locationId;

                    Console.Write("Nombre de la persona: "); name = Console.ReadLine();
                    Console.Write("Edad de la persona: "); age = int.Parse(Console.ReadLine());
                    Console.Write("ID de la localización de la persona: "); locationId = int.Parse(Console.ReadLine());

                    personaBuscada.Name = name;
                    personaBuscada.Age  = age;
                    personaBuscada.LocationId = locationId;

                    context.Entry(personaBuscada).State = EntityState.Modified;
                    context.SaveChanges();
                } else
                {
                    Console.WriteLine("+-----------------------------------------------------------------------------+");
                    Console.WriteLine("| ADVERTENCIA: El código ingresado no pertenece a una persona registrada.     |");
                    Console.WriteLine("+-----------------------------------------------------------------------------+");
                }
            }
        }

        public static void Delete(DbContextOptionsBuilder<CsharpDbContext> optionsBuilder)
        {
            Console.WriteLine("Eliminar persona: ");

            int idPerson;
            Console.Write("Ingresa el codigo de la persona a eliminar: "); idPerson = int.Parse(Console.ReadLine());
            using (var context = new CsharpDbContext(optionsBuilder.Options))
            {
                Person personaBuscada = context.People.Find(idPerson);

                if (personaBuscada != null)
                {
                    context.People.Remove(personaBuscada);
                    context.SaveChanges();
                }
                else
                {
                    Console.WriteLine("+-----------------------------------------------------------------------------+");
                    Console.WriteLine("| ADVERTENCIA: El código ingresado no pertenece a una persona registrada.     |");
                    Console.WriteLine("+-----------------------------------------------------------------------------+");
                }
            }
        }
    }
}
