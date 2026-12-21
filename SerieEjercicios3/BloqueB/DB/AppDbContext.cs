using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio1.Migraciones
{
    public class AppDbContext : DbContext
    {
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }

        public AppDbContext() { }
        protected AppDbContext(DbContextOptions<AppDbContext> optionsBuilder) : base(optionsBuilder){}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-U1LE0SC\SQLEXPRESS;Database=CSharpDb;User Id=chelo1;Password=root;TrustServerCertificate=True;");
            optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information); // <-- Imprime el SQL en consola
        }
    }
}
