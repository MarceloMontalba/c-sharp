using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio1.Excepciones
{
    public class ProductNotExistException : Exception
    {
        public ProductNotExistException() : base ("El código de producto especificado no existe.") 
        { 
        }
    }
}
