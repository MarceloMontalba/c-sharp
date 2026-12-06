using BD.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkSistem2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DbContextOptionsBuilder<CsharpDbContext> optionsBuilder = new DbContextOptionsBuilder<CsharpDbContext>();
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-U1LE0SC\SQLEXPRESS;Database=CSharpDB;User Id=chelo1;Password=root;TrustServerCertificate=True;");

            bool again = true;
            int op = 0;

            do
            {
                Console.WriteLine("Elige una opción: ");
                op = int.Parse(Console.ReadLine());


                switch (op)
                {
                    case 1:
                        Show(optionsBuilder);
                        break;
                }

            } while (again);
        }
    }
}
