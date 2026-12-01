using System.Collections.Generic;
using System.Linq;

namespace LINQWithJoin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Beer> cervezas = new List<Beer>()
            {
                new Beer(){Name = "Heineken Original", Brand = "Heineken", CodLocation = 0},
                new Beer(){Name = "Heineken 0.0", Brand = "Heineken", CodLocation = 0},
                new Beer(){Name = "Heineken Silver", Brand = "Heineken", CodLocation = 0},
                new Beer(){Name = "Bud Light", Brand = "Budweiser", CodLocation = 1},
                new Beer(){Name = "Budweiser Zero", Brand = "Budweiser", CodLocation = 1},
                new Beer(){Name = "Budweiser", Brand = "Budweiser", CodLocation = 2},
                new Beer(){Name = "Stella Artois Lager", Brand = "Stella Artois", CodLocation = 3},
                new Beer(){Name = "Stella Artois Liberté (0,0%)", Brand = "Stella Artois", CodLocation = 3},
                new Beer(){Name = "Stella Artois Unfiltered", Brand = "Stella Artois", CodLocation = 3},
                new Beer(){Name = "Torobayo", Brand = "Kunstmann", CodLocation = 4},
                new Beer(){Name = "Lager", Brand = "Kunstmann", CodLocation = 4},
                new Beer(){Name = "Gran Torobayo", Brand = "Kunstmann ", CodLocation = 4},
                new Beer(){Name = "Bock", Brand = "Kunstmann ", CodLocation = 4},
                new Beer(){Name = "Cristal Lager", Brand = "Cristal", CodLocation = 5},
            };

            List<City> ciudades = new List<City>()
            {
                new City(){CodLocation = 0, Name = "Ámsterdam", Country= "Países Bajos "},
                new City(){CodLocation = 1, Name = "San Luis", Country= "Estados Unidos"},
                new City(){CodLocation = 2, Name = "Misuri", Country= "Estados Unidos"},
                new City(){CodLocation = 3, Name = "Lovaina", Country= "Bélgica"},
                new City(){CodLocation = 4, Name = "Valdivia", Country= "Chile"},
                new City(){CodLocation = 5, Name = "Santiago", Country= "Chile"},
            };

            var datosCruzados = from b in cervezas
                                join c in ciudades on b.CodLocation equals c.CodLocation
                                orderby b.Name
                                select new
                                {
                                    Cerveza = b.Name,
                                    Marca   = b.Brand,
                                    Ciudad  = c.Name,
                                    País    = c.Country
                                };

            foreach(var fila in datosCruzados)
                Console.WriteLine($"Cerveza : {fila.Cerveza}, Marca : {fila.Marca}, Ciudad : {fila.Ciudad}, País : {fila.País}");

            Console.WriteLine("\n=============================================================\n");

            var cervezasChilenas = from b in cervezas
                                join c in ciudades on b.CodLocation equals c.CodLocation
                                orderby b.Name
                                where b.CodLocation == 4 || b.CodLocation == 5  // Solo cervezas chilenas
                                select new
                                {
                                    Cerveza = b.Name,
                                    Marca = b.Brand,
                                    Ciudad = c.Name,
                                    País = c.Country
                                };

            foreach (var fila in cervezasChilenas)
                Console.WriteLine($"Cerveza : {fila.Cerveza}, Marca : {fila.Marca}, Ciudad : {fila.Ciudad}, País : {fila.País}");
        }
    }

    public class Beer
    {
        public string Name { get; set; }
        public string Brand { get; set; }
        public int CodLocation { get; set; }
    }

    public class City
    {
        public int CodLocation { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
    }
}
