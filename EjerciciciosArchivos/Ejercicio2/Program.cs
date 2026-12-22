namespace Ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using StreamReader reader = new StreamReader("../../../../EjerciciciosArchivos/bin/Debug/net10.0/app.log");
            string linea;
            int contador = 0;
            
            while ((linea = reader.ReadLine()) != null)
            {
                if (linea.ToLower().Trim().Contains("error")) Console.WriteLine($"(Linea #{contador}) {linea}");
                contador ++;
            }
        }
    }
}
