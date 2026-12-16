using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio1.Migraciones
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Cargo { get; set; }
        public decimal Sueldo { get; set; }
        public int DepartamentoId {  get; set; }
        public Departamento Departamento { get; set; }
    }
}
