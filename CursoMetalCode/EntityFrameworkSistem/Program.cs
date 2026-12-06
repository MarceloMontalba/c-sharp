using BD.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkSistem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DbContextOptionsBuilder<CsharpDbContext> optionsBuilder = new DbContextOptionsBuilder<CsharpDbContext>();
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-U1LE0SC\SQLEXPRESS;Database=CSharpDB;User Id=chelo1;Password=root;TrustServerCertificate=True;");

            using (CsharpDbContext context = new CsharpDbContext(optionsBuilder.Options)) // De esta forma la varible solo existe dentro de este microuniverso y al terminar
                                                                    // Ejecuta solo la funcion .Dispose() de cierre
            {
                var persons = context.People.ToList();

                foreach (var p in persons)
                    Console.WriteLine(p.Id);
            }

            //context.Dispose(); // Cierra las conexiónes o servicios que se esten usando. Es equivalente al closed del DataClient
        }
    }
}
