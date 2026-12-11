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
        }


        static void ShowMenu()
        {
            Console.WriteLine("+------------------------------------- Menú -------------------------------------+");
            Console.WriteLine("| 1.- AGREGAR PACIENTE.                                                          |");
            Console.WriteLine("| 2.- AGREGAR PACIENTE DE URGENCIA.                                              |");
            Console.WriteLine("| 3.- MARCAR TAREA REALIZADA.                                                    |");
            Console.WriteLine("| 4.- ELIMINAR TAREA.                                                            |");
            Console.WriteLine("| 5.- LIMPIAR PANTALLA.                                                          |");
            Console.WriteLine("| 6.- SALIR.                                                                     |");
            Console.WriteLine("+--------------------------------------------------------------------------------+");
        }
    }
}
