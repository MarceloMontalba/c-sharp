namespace Ejercicio5
{
    public delegate double OperacionMatematica(double a, double b);
    internal class Program
    {
        static void Main(string[] args)
        {
            EjecutarCalculo(3, 4, (x, y) => x + y);
            EjecutarCalculo(3, 4, (x, y) => x - y);
            EjecutarCalculo(3, 4, (x, y) => x * y);
            EjecutarCalculo(3, 4, (x, y) => x / y);
            Console.WriteLine("===========================================================\n");

            List<int> numeros = new List<int>()
            {
                2, 3, 13, 452, 62, 86, 781, 621, 78, 10,
                62, 23, 63, 42, 12, 96, 71, 621, 32, 11
            };

            Predicate<int> condicionalMult3 = (i => i % 3 == 0);
            List<int> multiplosDe3 = numeros.FindAll(condicionalMult3);

            Func<int, int> convertirCuadrado = (i => i * i);
            List<int> listaCuadrados = multiplosDe3.Select(convertirCuadrado).ToList();

            Action<string, List<int>> imprimirListaNumeros = (string tituloLista, List<int> listaNumeros) => {
                Console.Write(tituloLista + ": {");
                for (int n = 0; n < listaNumeros.Count; n++)
                {
                    if (n == 0) Console.Write($"{listaNumeros[n]}");
                    else Console.Write($", {listaNumeros[n]}");
                }
                Console.Write("}\n");
            };

            imprimirListaNumeros("Lista de números", numeros);
            imprimirListaNumeros("Lista de multiplos de 3", multiplosDe3);
            imprimirListaNumeros("Lista de cuadrados", listaCuadrados);
        }

        static void EjecutarCalculo(double x, double y, OperacionMatematica operacion)
        {
            double resultado = operacion(x, y);
            Console.WriteLine($"El resultado del calculo es : {resultado}");
        }
    }
}
