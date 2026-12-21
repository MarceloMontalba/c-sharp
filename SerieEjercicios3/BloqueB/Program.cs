using Ejercicio1.Migraciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BloqueB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (AppDbContext db = new AppDbContext())
            {
                //InsertarDatosIniciales(db);

                var listaCompleta = db.Departamentos
                                    .Include(d => d.Empleados).ToList();

                foreach (var d in listaCompleta) {
                    Console.WriteLine($"DEPARTAMENTO: {d.Nombre}");

                    foreach (var e in d.Empleados)
                    {
                        Console.WriteLine($"    EMPLEADO: {e.Nombre}; CARGO: {e.Cargo}; SUELDO: {e.Sueldo}; ");
                    }

                    Console.WriteLine("\n");
                }

                var listaCompleta2 = db.Departamentos
                                        .AsNoTracking()
                                        .Select(d => new
                                        {
                                            IdDepartamento = d.Id,
                                            NombreDepartamento = d.Nombre
                                        })
                                        .ToList();

                foreach(var fila in listaCompleta2)
                    Console.WriteLine($"ID: {fila.IdDepartamento}; DEPARTAMENTO: {fila.NombreDepartamento}");
            }
        }

        public static void InsertarDatosIniciales(AppDbContext db)
        {
            var departamentos = db.Departamentos;

            List<Departamento> nuevosDepartamentos = new List<Departamento>() {
                new Departamento(){Nombre="Dirección General"},
                new Departamento(){Nombre="Finanzas y Contabilidad"},
            };

            foreach (Departamento fila in nuevosDepartamentos)
            {
                departamentos.Add(fila);
            }

            db.SaveChanges();

            var empleados = db.Empleados;

            List<Empleado> nuevosEmpleados = new List<Empleado>() {
                    new Empleado(){Nombre="Camila Rojas", Cargo="Analista Financiero", Sueldo=3200, DepartamentoId=2},
                    new Empleado(){Nombre="Mateo Silva", Cargo="Desarrollador Backend", Sueldo=4500, DepartamentoId=1},
                    new Empleado(){Nombre="Valentina Muñoz", Cargo="Contadora General", Sueldo=3600, DepartamentoId=2},
                    new Empleado(){Nombre="Sebastián Castro", Cargo="Ingeniero DevOps", Sueldo=4800, DepartamentoId=2},
                    new Empleado(){Nombre="Sofía Morales", Cargo="Especialista en RR. HH.", Sueldo=2900, DepartamentoId=2},
                    new Empleado(){Nombre="Lucas Herrera", Cargo="Desarrollador Frontend", Sueldo=4100, DepartamentoId=2},
                };

            foreach (Empleado fila in nuevosEmpleados)
            {
                empleados.Add(fila);
            }

            db.SaveChanges();
        }
    }
}
