using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio2
{
    public class SaldoInsuficienteException : Exception
    {
        public SaldoInsuficienteException(decimal montoIntentado, decimal saldoActual) :
            base($"El monto deseado de ${montoIntentado} excede el máximo disponible de ${saldoActual}.")
        { }
    }
}
