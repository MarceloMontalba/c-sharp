using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio1
{
    internal class NotificacionEmail : Notificacion
    {
        public string Asunto { get; set; }

        public override void Enviar()
        {
            Console.WriteLine("\n<< Email Enviado >>");
            Console.WriteLine($"Destinatario   : {Destinatario}");
            Console.WriteLine($"Asunto         : {Asunto}");
            Console.WriteLine($"Mensaje        : {Mensaje}");
            Console.WriteLine($"Fecha de Envio : {FechaEnvio}");
        }
    }
}
