using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio1
{
    public class Notificacion
    {
        public string Destinatario { get; set; }
        public string Mensaje { get; set; }
        public DateTime FechaEnvio { get; set; }

        public virtual void Enviar()
        {
            Console.WriteLine($"Destinatario   : {Destinatario}");
            Console.WriteLine($"Mensaje        : {Mensaje}");
            Console.WriteLine($"Fecha de Envio : {FechaEnvio}");
        }
    }
}
