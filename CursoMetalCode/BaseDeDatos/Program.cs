using System.Collections.Generic;

namespace BaseDeDatos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PersonDb personasDb = new PersonDb(@"DESKTOP-U1LE0SC\SQLEXPRESS", "CSharpDB", "chelo1", "root");

            int opcionElegida;
            bool again = true;

            do {
                List<Person> personas = personasDb.GetAll();

                try
                {
                    opcionElegida = int.Parse(ObtenerOpcionElegida());

                    switch (opcionElegida)
                    {
                        case 1:
                            MostrarPersonas(personas);
                            break;
                        case 2:
                            CrearFichaPersona(personasDb);
                            break;
                        case 3:
                            EditarPersona(personasDb);
                            break;
                        case 4:
                            EliminarPersona(personasDb);
                            break;
                        case 5:
                            Console.Clear();
                            break;
                        case 6:
                            again = false;
                            break;
                    }
                }
                catch (System.FormatException) {
                    Console.WriteLine("El formato ingresado no es valido. Por favor ingrese un número.");
                }
            } while (again);       
        }

        private static string ObtenerOpcionElegida()
        {
            string opcionElegida = "";
            Console.WriteLine("-------------------------------- Menú ----------------------------------");
            Console.WriteLine("1. Mostrar.");
            Console.WriteLine("2. Crear.");
            Console.WriteLine("3. Editar.");
            Console.WriteLine("4. Eliminar.");
            Console.WriteLine("5. Limpiar Pantalla.");
            Console.WriteLine("6. Salir.");
            Console.WriteLine("------------------------------------------------------------------------");
            Console.Write("Opción seleccionada: ");
            opcionElegida = Console.ReadLine();
            Console.WriteLine("------------------------------------------------------------------------");

            return opcionElegida;

        }

        private static void MostrarPersonas(List<Person> listaPersonas)
        {
            Console.WriteLine("----------------------------- Personas BD ------------------------------");
            foreach (Person p in listaPersonas)
            {
                Console.WriteLine($"ID: {p.Id}; Name: {p.Name}; Age: {p.Age}; Location ID: {p.LocationId}");
            }
        }

        private static void CrearFichaPersona(PersonDb personasDb)
        {
            string name;
            int age;
            int locationId;

            Console.WriteLine("------------------------- Insertar Persona BD --------------------------");
            Console.Write($"Name        : "); name = Console.ReadLine();
            Console.Write($"Age         : "); age  = int.Parse(Console.ReadLine());
            Console.Write($"Location ID : "); locationId = int.Parse(Console.ReadLine());

            personasDb.Add(new Person(name, age, locationId));
        }

        private static void EditarPersona(PersonDb personasDb)
        {
            int idPersona;
            Console.WriteLine("-------------------------- Editar Persona BD ---------------------------");
            Console.Write("Código de la persona : "); idPersona = int.Parse(Console.ReadLine());

            Person personaEncontrada = personasDb.Get(idPersona);

            if (personaEncontrada != null)
            {
                Console.Write("Name : "); personaEncontrada.Name = Console.ReadLine();
                Console.Write("Age : "); personaEncontrada.Age = int.Parse(Console.ReadLine());
                Console.Write("Location ID : "); personaEncontrada.LocationId = int.Parse(Console.ReadLine());

                personasDb.Edit(personaEncontrada);
            } else
            {
                Console.WriteLine("La persona ingresada no se encuentra el la bd.");
            }
        }

        private static void EliminarPersona(PersonDb personasDb)
        {
            int idPersona;
            Console.WriteLine("-------------------------- Eliminar Persona BD ---------------------------");
            Console.Write("Código de la persona : "); idPersona = int.Parse(Console.ReadLine());

            Person personaEncontrada = personasDb.Get(idPersona);

            if (personaEncontrada != null)
            {
                personasDb.Delete(idPersona);
            }
            else
            {
                Console.WriteLine("La persona ingresada no se encuentra el la bd.");
            }
        }
    }
}
