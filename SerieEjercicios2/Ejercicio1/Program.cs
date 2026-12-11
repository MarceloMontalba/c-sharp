using System.Globalization;

namespace Ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Solicitud de datos al usuario
            int numeroNotas = 0;
            bool continuarBucle = true;

            do
            {
                Console.Write("Digite el número de notas que se ingresarán: ".ToUpper());
                try
                {
                    numeroNotas = int.Parse(Console.ReadLine());
                } catch (System.FormatException e)
                {
                    Console.WriteLine("+--------------------------------------------------------------------------------+");
                    Console.WriteLine("| AVISO: El formato ingresado no es válido, por favor digite un número.          |");
                    Console.WriteLine("+--------------------------------------------------------------------------------+\n");
                    continue;
                }

                if (numeroNotas > 0)
                {
                    continuarBucle = false;
                } else
                {
                    Console.WriteLine("+--------------------------------------------------------------------------------+");
                    Console.WriteLine("| AVISO: El número ingresado debe ser mayor a 0.                                 |");
                    Console.WriteLine("+--------------------------------------------------------------------------------+\n");
                }
            } while (continuarBucle);

            double[] notas = new double[numeroNotas];

            Console.WriteLine("==================================================================================");
            for (int i=0; i< numeroNotas; i++)
            {
                continuarBucle = true;

                do
                {
                    Console.Write($"Ingresar la nota n° {i+1}: ".ToUpper());

                    try
                    {
                        notas[i] = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    } catch(System.FormatException e)
                    {
                        Console.WriteLine("+--------------------------------------------------------------------------------+");
                        Console.WriteLine("| AVISO: El formato ingresado no es válido, por favor digite un número.          |");
                        Console.WriteLine("+--------------------------------------------------------------------------------+\n");
                        continue;
                    }

                    if (notas[i] >= 1.0d && notas[i] <= 7.0d)
                    {
                        continuarBucle = false;
                    }
                    else {
                        Console.WriteLine("+--------------------------------------------------------------------------------+");
                        Console.WriteLine("| AVISO: La nota ingresada debe ser mayor o igual a 1.0 y menor o igual a 7.0.   |");
                        Console.WriteLine("+--------------------------------------------------------------------------------+\n");
                    }
                } while (continuarBucle);
            }

            Console.WriteLine("==================================================================================");
            double promedioNotas = CalcularPromedio(notas);
            double notaMaxima    = ObtenerNotaMaxima(notas);
            string rendimiento   = ClasificarRendimiento(promedioNotas);

            Console.WriteLine($"Promedio de notas     : {Math.Round(promedioNotas, 1)}");
            Console.WriteLine($"Nota máxima alcanzada : {notaMaxima}");
            Console.WriteLine($"Rendimiento           : {rendimiento}");
            Console.WriteLine("==================================================================================");
        }

        static double CalcularPromedio(double[] arreglo)
        {
            double total = 0;
            foreach (var nota in arreglo) total += nota;

            return total / arreglo.Length;
        }

        static double ObtenerNotaMaxima(double[] arreglo)
        {
            double notaMaxima = 0;
            foreach (var nota in arreglo) notaMaxima = nota > notaMaxima? nota: notaMaxima;

            return notaMaxima;
        }

        static string ClasificarRendimiento(double promedio)
        {
            string rendimiento = "";

            switch (promedio)
            {
                case < 4.0d:
                    rendimiento = "Reprobado";
                    break;
                case >= 4.0d and <= 5.9d:
                    rendimiento = "Aprobado";
                    break;
                case >= 6.0d:
                    rendimiento = "Destacado";
                    break;
            }

            return rendimiento;
        }
    }
}
