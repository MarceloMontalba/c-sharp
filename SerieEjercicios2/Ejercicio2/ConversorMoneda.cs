using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio2
{
    public class ConversorMoneda
    {
        public static int TotalOperacionesRealizadas = 0;

        public decimal Convertir(decimal montoClp, decimal tasaCambio)
        {
            TotalOperacionesRealizadas += 1;
            return Math.Round(montoClp / tasaCambio, 2);
        }

        public decimal Convertir(decimal montoClp, decimal tasaCambio, decimal comisionPorcentaje)
        {
            TotalOperacionesRealizadas += 1;

            decimal valorPorcentaje = montoClp * comisionPorcentaje / 100;
            return Math.Round((montoClp - valorPorcentaje) / tasaCambio, 2);
        }

        public decimal[] Convertir(decimal[] montosClp, decimal tasaCambio)
        {
            TotalOperacionesRealizadas += 1;
            decimal[] coleccionMontos = new decimal[montosClp.Length];

            for (int i=0; i<montosClp.Length; i++) coleccionMontos[i] = Math.Round(montosClp[i] / tasaCambio, 2);

            return coleccionMontos;
        }
    }
}
