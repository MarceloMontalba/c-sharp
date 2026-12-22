namespace EjerciciciosArchivos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RegistrarLog("Inicio de sesión");
            RegistrarLog("Hello, World!");
            RegistrarLog("AppStartup - Servicio iniciado en el puerto 5080");
            RegistrarLog("DatabasePool - Conexión inicial establecida con la base de datos InventarioDB");
            RegistrarLog("[ERROR] AuthService - Sesión iniciada para el usuario \"m.rojas\" desde 192.168.1.42");
            RegistrarLog("CacheService - Clave \"catalogo:destacados\" no encontrada; consultando origen");
            RegistrarLog("CacheService - Clave \"catalogo:destacados\" almacenada con expiración de 300 s.");
            RegistrarLog("[ERROR] ProductService - El código de producto \"PRD-9042\" no está registrado en el catálogo.");
            RegistrarLog("StockValidator - Stock bajo detectado para \"PRD-1180\" (disponible: 2, mínimo: 5).");
            RegistrarLog("[ERROR] OrderService - No se pudo crear el pedido #4821: la cantidad solicitada (8) supera el stock disponible (2).");
        }

        static void RegistrarLog(string mensaje)
        {
            File.AppendAllText("app.log", $"[{DateTime.Now}] {mensaje}{Environment.NewLine}");
        }
    }
}
