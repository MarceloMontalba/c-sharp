using System.ComponentModel;
using System.Reflection.Metadata;

namespace Ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> pacientes = new List<string>()
            {
                "Martín Valdivia Paredes",
                "Camila Sepúlveda Riquelme",
                "Joaquín Contreras Lagos",
                "Valentina Aravena Soto",
                "Lucas Villalobos Núñez"
            };

            int opcionSeleccionada = 0;
            bool continuarPrograma = true;

            do
            {
                MostrarMenu();
                Console.Write("  OPCIÓN SELECCIONADA : ");
                try
                {
                    opcionSeleccionada = int.Parse(Console.ReadLine());
                } catch (System.FormatException e)
                {
                    Console.WriteLine("+--------------------------------------------------------------------------------+");
                    Console.WriteLine("| AVISO: El formato ingresado no es válido, por favor digite un número.          |");
                    Console.WriteLine("+--------------------------------------------------------------------------------+\n");
                    continue;
                }

                Console.WriteLine("+--------------------------------------------------------------------------------+\n");

                switch (opcionSeleccionada)
                {
                    case 1:
                        AgregarPaciente(pacientes);
                        break;
                    case 2:
                        AgregarPacienteUrgencia(pacientes);
                        break;
                    case 3:
                        AtenderSiguientePaciente(pacientes);
                        break;
                    case 4:
                        BuscarPrioridadPaciente(pacientes);
                        break;
                    case 5:
                        MostrarPacientes(pacientes);
                        break;
                    case 6:
                        continuarPrograma = false;
                        break;
                }
            } while (continuarPrograma);
        }


        static void MostrarMenu()
        {
            Console.WriteLine("+------------------------------------- MENÚ -------------------------------------+");
            Console.WriteLine("| 1.- AGREGAR PACIENTE.                                                          |");
            Console.WriteLine("| 2.- AGREGAR PACIENTE DE URGENCIA.                                              |");
            Console.WriteLine("| 3.- ATENDER SIGUIENTE PACIENTE.                                                |");
            Console.WriteLine("| 4.- BUSCAR PRIORIDAD PACIENTE.                                                 |");
            Console.WriteLine("| 5.- LISTAR PACIENTES.                                                          |");
            Console.WriteLine("| 6.- SALIR.                                                                     |");
            Console.WriteLine("+--------------------------------------------------------------------------------+");
        }

        static void AgregarPaciente(List<string> pacientes)
        {
            string nombreIngresado = ObtenerNombrePorTeclado();
            pacientes.Add(nombreIngresado);
        }

        static void AgregarPacienteUrgencia(List<string> pacientes)
        {
            string nombreIngresado = ObtenerNombrePorTeclado();
            pacientes.Insert(0, nombreIngresado);
        }

        static void MostrarPacientes(List<string> listaPacientes)
        {
            for (int i = 0; i < listaPacientes.Count; i++)
                Console.WriteLine($"  ORDEN: {i + 1} ; NOMBRE PACIENTE: {listaPacientes[i]}");
            
            if(listaPacientes.Count > 0) Console.WriteLine("\n");
            else
            {
                Console.WriteLine("+--------------------------------------------------------------------------------+");
                Console.WriteLine("| AVISO: En este momento no hay pacientes en espera.                             |");
                Console.WriteLine("+--------------------------------------------------------------------------------+\n");
            }
        }

        static void AtenderSiguientePaciente(List<string> listaPacientes)
        {
            try
            {

                Console.WriteLine($"  << PACIENTE ATENDIDO >>\n  ORDEN: 0 ; NOMBRE PACIENTE: {listaPacientes[0]}");
                listaPacientes.RemoveAt(0);
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("+--------------------------------------------------------------------------------+");
                Console.WriteLine("| AVISO: En este momento no hay pacientes en espera.                             |");
                Console.WriteLine("+--------------------------------------------------------------------------------+\n");
            }
        }

        static void BuscarPrioridadPaciente(List<string> listaPacientes)
        {
            string nombreIngresado = ObtenerNombrePorTeclado();
            int prioridadPaciente = listaPacientes.IndexOf(nombreIngresado.Trim());

            if (prioridadPaciente != -1) 
                Console.WriteLine($"\n  << PACIENTE ENCONTRADO >>\n  ORDEN: {prioridadPaciente+1} ; NOMBRE PACIENTE: {listaPacientes[prioridadPaciente]}\n");
            else
            {
                Console.WriteLine("+--------------------------------------------------------------------------------+");
                Console.WriteLine("| AVISO: No existe ningún paciente con el nombre ingresado.                      |");
                Console.WriteLine("+--------------------------------------------------------------------------------+\n");
            }
        }

        static bool ValidarNombre(string nombreIngresado)
        {
            if (string.IsNullOrEmpty(nombreIngresado))
            {
                Console.WriteLine("+--------------------------------------------------------------------------------+");
                Console.WriteLine("| AVISO: El nombre que se desea agregar no puede quedar vacío.                   |");
                Console.WriteLine("+--------------------------------------------------------------------------------+\n");

                return false;
            }

            if (!nombreIngresado.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                Console.WriteLine("+--------------------------------------------------------------------------------+");
                Console.WriteLine("| AVISO: El nombre ingresado contiene caracteres no permitidos.                  |");
                Console.WriteLine("+--------------------------------------------------------------------------------+\n");

                return false;
            }

            if (nombreIngresado.Length < 5)
            {
                Console.WriteLine("+--------------------------------------------------------------------------------+");
                Console.WriteLine("| AVISO: El nombre ingresado debe tener al menos 5 caracteres.                   |");
                Console.WriteLine("+--------------------------------------------------------------------------------+\n");

                return false;
            }

            return true;
        }

        static string ObtenerNombrePorTeclado()
        {
            string nombreIngresado = "";
            bool continuarBucle = true;

            do
            {
                Console.Write("  NOMBRE DEL PACIENTE : "); nombreIngresado = Console.ReadLine();
                if (ValidarNombre(nombreIngresado)) continuarBucle = false;
            } while (continuarBucle);

            return nombreIngresado.Trim();
        }
    }
}
