using System;
using System.Collections.Generic;
using System.Text;

namespace BaseDeDatos
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int LocationId { get; set; }

        public Person(int id, string name, int age, int locationId)
        {
            this.Id         = id;
            this.Name       = name;
            this.Age        = age;
            this.LocationId = locationId;
        }

        public Person(string name, int age, int locationId)
        {
            this.Name = name;
            this.Age = age;
            this.LocationId = locationId;
        }
    }
}
