using System;
using System.Collections.Generic;

namespace BD.Models;

public partial class Person
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Age { get; set; }

    public int LocationId { get; set; }

    public virtual Location Location { get; set; } = null!;
}
