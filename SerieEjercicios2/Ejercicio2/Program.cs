namespace Ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConversorMoneda moneda = new ConversorMoneda();

            decimal[] listaValores = {2000, 13000, 330000, 54600, 44300, 114600};

            Console.WriteLine(moneda.Convertir(listaValores[0], 1.10m));
            Console.WriteLine(moneda.Convertir(listaValores[0], 1.10m, 12.5m));

            listaValores = moneda.Convertir(listaValores, 1.10m);
            for (int i = 0; i < listaValores.Length; i++)
            {
                Console.WriteLine($"Lugar n°{i+1} de la lista: {listaValores[i]}");
            }

            Console.WriteLine("====================================================");
            Console.WriteLine(ConversorMoneda.TotalOperacionesRealizadas);
        }
    }
}
