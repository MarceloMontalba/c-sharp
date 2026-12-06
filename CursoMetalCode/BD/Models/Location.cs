using System;
using System.Collections.Generic;

namespace BD.Models;

public partial class Location
{
    public int Id { get; set; }

    public string City { get; set; } = null!;

    public string Country { get; set; } = null!;

    public virtual ICollection<Person> People { get; set; } = new List<Person>();
}
