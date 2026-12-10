using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.Linq;
using System.Reflection.Metadata;

namespace Ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Tareas de prueba
            // Tareas iniciales de prueba si esque se necesitan insertar datos ficticios en la primera carga ;D
            //List<Tarea> tareas = new List<Tarea>()
            //{
            //    new Tarea(){
            //        Titulo = "Configurar entorno de desarrollo",
            //        Descripcion = "Instalar SDK de .NET y configurar SQL Server Express",
            //        Completada = true,
            //        FechaCreacion=DateTime.Now
            //    },

            //    new Tarea(){
            //        Titulo = "Crear modelo de datos",
            //        Descripcion = "Definir las clases y propiedades en C# para Entity Framework",
            //        Completada = true,
            //        FechaCreacion=DateTime.Now
            //    },

            //    new Tarea(){
            //        Titulo = "Implementar operaciones CRUD",
            //        Descripcion = "Programar los métodos para insertar actualizar y eliminar registros",
            //        Completada = false,
            //        FechaCreacion=DateTime.Now
            //    },

            //    new Tarea(){
            //        Titulo = "Probar conexión a base de datos",
            //        Descripcion = "Verificar la cadena de conexión y los permisos de usuario",
            //        Completada = false,
            //        FechaCreacion = DateTime.Now
            //    },

            //    new Tarea(){
            //        Titulo = "Documentar el proyecto",
            //        Descripcion = "Redactar el archivo README con los pasos de instalación",
            //        Completada = false,
            //        FechaCreacion = DateTime.Now
            //    }
            //};

            //DbContextOptionsBuilder<AppDbContext> contextOptions0 = new DbContextOptionsBuilder<AppDbContext>();
            //contextOptions0.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=NuevaBd;User Id=chelo;Password=root;TrustServerCertificate=True;");
            //using (var context = new AppDbContext(contextOptions0.Options))
            //{
            //    foreach (var t in tareas)
            //        context.Add(t);

            //    context.SaveChanges();
            //}
            #endregion

            int opcionSeleccionada = 0;
            bool ejecutarPrograma = true;

            while (ejecutarPrograma)
            {
                ShowMenu();
                Console.Write("  OPCIÓN SELECCIONADA : ");
                
                try
                {
                    opcionSeleccionada = int.Parse(Console.ReadLine());
                }
                catch (System.FormatException e)
                {
                    Console.WriteLine("+--------------------------------------------------------------------------------+");
                    Console.WriteLine("| ADVERTENCIA: El formato ingresado no es válido, por favor digite un número.    |");
                    Console.WriteLine("+--------------------------------------------------------------------------------+");
                    continue;
                }

                DbContextOptionsBuilder<AppDbContext> contextOptions = new DbContextOptionsBuilder<AppDbContext>();
                contextOptions.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=NuevaBd;User Id=chelo;Password=root;TrustServerCertificate=True;");

                switch (opcionSeleccionada)
                {
                    case 1:
                        Show(contextOptions);
                        break;
                    case 2:
                        Add(contextOptions);
                        break;
                    case 3:
                        MarkCompleted(contextOptions);
                        break;
                    case 4:
                        Remove(contextOptions);
                        break;
                    case 5:
                        Console.Clear();
                        break;
                    case 6:
                        ejecutarPrograma = false;
                        break;
                    default:
                        Console.WriteLine("\n+--------------------------------------------------------------------------------+");
                        Console.WriteLine("| ADVERTENCIA: La opción ingresada es inválida. Por favor digite un númmero      |");
                        Console.WriteLine("|              entre 1 y 6.                                                      |");
                        Console.WriteLine("+--------------------------------------------------------------------------------+");
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("+------------------------------------- Menú -------------------------------------+");
            Console.WriteLine("| 1.- VER TAREAS PENDIENTES.                                                     |");
            Console.WriteLine("| 2.- AGREGAR TAREA.                                                             |");
            Console.WriteLine("| 3.- MARCAR TAREA REALIZADA.                                                    |");
            Console.WriteLine("| 4.- ELIMINAR TAREA.                                                            |");
            Console.WriteLine("| 5.- LIMPIAR PANTALLA.                                                          |");
            Console.WriteLine("| 6.- SALIR.                                                                     |");
            Console.WriteLine("+--------------------------------------------------------------------------------+");
        }

        static void Show(DbContextOptionsBuilder<AppDbContext> contextOptions)
        {
            using (var context = new AppDbContext(contextOptions.Options))
            {
                var tareas = (from t in context.Tareas
                             where t.Completada == false
                             select t).AsNoTracking().ToList();

                foreach (var tarea in tareas)
                {
                    Console.WriteLine("=============================================================================");
                    Console.WriteLine($"ID          : {tarea.Id}");
                    Console.WriteLine($"TITULO      : {tarea.Titulo}");
                    Console.WriteLine($"DESCRIPCION : {tarea.Descripcion}");
                    Console.WriteLine($"COMPLETADA  : {tarea.Completada}");
                    Console.WriteLine($"FECHA CREA. : {tarea.FechaCreacion}");
                    Console.WriteLine("=============================================================================");
                }
            }
        }

        static void Add(DbContextOptionsBuilder<AppDbContext> contextOptions)
        {
            Tarea nuevaTarea = new Tarea();
            string titulo, descripcion;
            bool completada;
            DateTime fechaCreacion = DateTime.Now;

            Console.WriteLine("\n+---------------------------- Ingresar Nueva Tarea ------------------------------+");
            Console.Write("  Título      : "); titulo = Console.ReadLine();
            Console.Write("  Descripción : "); descripcion = Console.ReadLine();
            Console.Write("  Completada  : "); completada  = bool.Parse(Console.ReadLine());
            Console.WriteLine("+--------------------------------------------------------------------------------+");

            nuevaTarea.Titulo        = titulo;
            nuevaTarea.Descripcion   = descripcion;
            nuevaTarea.Completada    = completada;
            nuevaTarea.FechaCreacion = fechaCreacion;

            using (var context = new AppDbContext(contextOptions.Options))
            {
                context.Add(nuevaTarea);
                context.SaveChanges();
            }
        }

        static void MarkCompleted(DbContextOptionsBuilder<AppDbContext> contextOptions)
        {
            Console.WriteLine("\n+---------------------- Marcar Tarea Realizada ----------------------------------+");
            int idIngresado = 0;
            bool numeroEsValido = false;

            do
            {
                Console.Write("  Código de la tarea  : ".ToUpper());

                try
                {
                    idIngresado = int.Parse(Console.ReadLine());
                }
                catch (System.FormatException e)
                {
                    Console.WriteLine("\n+--------------------------------------------------------------------------------+");
                    Console.WriteLine("| ADVERTENCIA: El formato ingresado no es válido, por favor digite un número.    |");
                    Console.WriteLine("+--------------------------------------------------------------------------------+");
                    continue;
                }

                numeroEsValido = true;
            } while (!numeroEsValido);

            using (var context = new AppDbContext(contextOptions.Options))
            {
                Tarea tareaBuscada = context.Tareas.Find(idIngresado);
                
                if(tareaBuscada != null)
                {
                    tareaBuscada.Completada = true;
                    context.Entry(tareaBuscada).State = EntityState.Modified;
                    context.SaveChanges();
                } else
                {
                    Console.WriteLine("\n+--------------------------------------------------------------------------------+");
                    Console.WriteLine("| AVISO: El código ingresado no pertenece al de ninguna tarea.                   |");
                    Console.WriteLine("+--------------------------------------------------------------------------------+");
                }
            }
        }

        static void Remove(DbContextOptionsBuilder<AppDbContext> contextOptions)
        {
            Console.WriteLine("\n+------------------------------- Eliminar Tarea ---------------------------------+");
            int idIngresado = 0;
            bool numeroEsValido = false;

            do
            {
                Console.Write("  Código de la tarea  : ".ToUpper());

                try
                {
                    idIngresado = int.Parse(Console.ReadLine());
                }
                catch (System.FormatException e)
                {
                    Console.WriteLine("\n+--------------------------------------------------------------------------------+");
                    Console.WriteLine("| ADVERTENCIA: El formato ingresado no es válido, por favor digite un número.    |");
                    Console.WriteLine("+--------------------------------------------------------------------------------+");
                    continue;
                }

                numeroEsValido = true;
            } while (!numeroEsValido);

            using (var context = new AppDbContext(contextOptions.Options))
            {
                Tarea tareaBuscada = context.Tareas.Find(idIngresado);

                if (tareaBuscada != null)
                {
                    context.Remove(tareaBuscada);
                    context.SaveChanges();
                }
                else
                {
                    Console.WriteLine("\n+--------------------------------------------------------------------------------+");
                    Console.WriteLine("| AVISO: El código ingresado no pertenece al de ninguna tarea.                   |");
                    Console.WriteLine("+--------------------------------------------------------------------------------+");
                }
            }
        }
    }
}
