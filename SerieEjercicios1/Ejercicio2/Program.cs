using System.Collections.Generic;

namespace Ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CuentaBancaria cuenta = new CuentaBancaria(300);  // Comenzamos con 300 dolares

            List<decimal> retirosDeseados = new List<decimal>()
            {
                100, 34.346m, 400, 200, 90.5m
            };

            (int Exitosos, int Fallidos, decimal SaldoRestante)  resumen = ProcesarLote(cuenta, retirosDeseados);

            Console.WriteLine("=======================================================");
            Console.WriteLine($"Exitosos: {resumen.Exitosos};\nFallidos: {resumen.Fallidos};\nSaldo Restante: {resumen.SaldoRestante}");
        }

        public static (int Exitosos, int Fallidos, decimal SaldoRestante) ProcesarLote(CuentaBancaria cuenta, List<decimal> retiros)
        {
            int exitosos = 0;
            int fallidos = 0;

            foreach (var montoRetirar in retiros)
            {
                try
                {
                    cuenta.Retirar(montoRetirar);

                    exitosos += 1;
                } catch (SaldoInsuficienteException e)
                {
                    Console.WriteLine(e.Message);
                    fallidos += 1;
                }
            }

            return (exitosos, fallidos, cuenta.MontoDisponible);
        }
    }
}
