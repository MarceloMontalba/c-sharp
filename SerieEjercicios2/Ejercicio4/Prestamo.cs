using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio4
{
    public class Prestamo
    {
        // Id, LibroId, NombreSocio, Devuelto
        public int Id { get; set; }
        public int LibroId { get; set; }
        public string NombreSocio { get; set; }
        public bool Devuelto { get; set; }

        public Prestamo(int id, int libroId, string nombreSocio, bool devuelto)
        {
            Id = id;
            LibroId = libroId;
            NombreSocio = nombreSocio;
            Devuelto = devuelto;
        }
    }
}
