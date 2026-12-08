using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio1
{
    internal class NotificacionSms : Notificacion
    {
        public string CodigoPais { get; set; }

        public override void Enviar()
        {
            Console.WriteLine("\n<< SMS Enviado >>");
            Console.WriteLine($"Destinatario   : {Destinatario}");
            Console.WriteLine($"Código de País : {CodigoPais}");
            Console.WriteLine($"Mensaje        : {Mensaje}");
            Console.WriteLine($"Fecha de Envio : {FechaEnvio}");
        }
    }
}
