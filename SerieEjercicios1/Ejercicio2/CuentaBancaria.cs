using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio2
{
    internal class CuentaBancaria
    {
        public decimal MontoDisponible { get; set; }
        
        public CuentaBancaria(decimal montoInicial)
        {
            MontoDisponible = montoInicial;
        }

        public void Retirar(decimal monto)
        {
            if (monto > MontoDisponible) throw new SaldoInsuficienteException(monto, MontoDisponible);
            else {
                MontoDisponible -= monto;
                Console.WriteLine($"El retiro de ${monto} se ha realizado con éxito. Tu nuevo saldo es de ${MontoDisponible}.");
            } 
        }
    }
}
