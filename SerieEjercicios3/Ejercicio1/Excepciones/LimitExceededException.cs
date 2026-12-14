using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio1.Excepciones
{
    public class LimitExceededException : Exception
    {
        public LimitExceededException() : base("La cantidad solicitada supera el stock disponible.") { }
    }
}
