using System.Data.SqlClient;

namespace Ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductosDB conecProductos = new ProductosDB(@"DESKTOP-U1LE0SC\SQLEXPRESS", "CSharpDB", "chelo1", "root");
            conecProductos.RegistrarVenta(10, 10, 10000);
        }
    }
}
