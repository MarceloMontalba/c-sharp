using System.Text.Json;

namespace Ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NotificacionEmail[] notificacionesEmail = new NotificacionEmail[]
            {
                new NotificacionEmail(){ 
                    Destinatario = "v.munoz.test@example.net",
                    Asunto = "Consulta sobre el estado de mi pedido #45892",
                    Mensaje = "Hola, realicé una compra hace tres días y aún no recibo el código de seguimiento. ¿Podrían confirmarme si el paquete ya fue despachado? Quedo atento, muchas gracias.", 
                    FechaEnvio = DateTime.Now
                },
                new NotificacionEmail(){ 
                    Destinatario = "juan.pablo.diaz@ejemplo.cl",
                    Asunto = "Confirmación de registro y verificación de cuenta",
                    Mensaje = "¡Hola! Gracias por registrarte en nuestra plataforma. Tu cuenta ha sido creada exitosamente. Si no realizaste esta solicitud, por favor ignora este mensaje o contáctanos a soporte@example.com.", 
                    FechaEnvio = DateTime.Now
                }
            };

            NotificacionSms[] notificacionesSms = new NotificacionSms[]
            {
                new NotificacionSms(){ 
                    Destinatario = "9 1234 5678",
                    CodigoPais = "+56",
                    Mensaje = "Tu codigo de verificacion es 482910. Es valido por 5 minutos. No compartas este codigo con nadie.", 
                    FechaEnvio = DateTime.Now
                },
                new NotificacionSms(){
                    Destinatario = "11 1234 5678",
                    CodigoPais = "+54",
                    Mensaje = "Recordatorio: Tienes una cita agendada para manana a las 15:30 hrs. Responde SI para confirmar o NO para cancelar.",
                    FechaEnvio = DateTime.Now
                }
            };

            // Serialización de los vectores de las notificaciones
            string notificacionesEmailJson = JsonSerializer.Serialize(notificacionesEmail);
            string notificacionesSmsJson = JsonSerializer.Serialize(notificacionesSms);

            Console.WriteLine(notificacionesEmailJson);
            Console.WriteLine(notificacionesSmsJson);

            // Deserializaciones de los vectores con sus objetos dentro
            NotificacionEmail[] notificacionesEmail2 = JsonSerializer.Deserialize<NotificacionEmail[]>(notificacionesEmailJson);
            NotificacionSms[] notificacionesSms2     = JsonSerializer.Deserialize<NotificacionSms[]>(notificacionesSmsJson);

            Console.WriteLine("\n==============================================================");
            foreach (NotificacionEmail ne in notificacionesEmail2)
                ne.Enviar();

            Console.WriteLine("\n==============================================================");
            foreach (NotificacionSms ns in notificacionesSms2)
                ns.Enviar();
        }
    }
}
