using System;
using System.Collections.Generic;

namespace IPI_Link_SGBD_Async.Models;

public partial class Fonction
{
    public int Id { get; set; }

    public string Fname { get; set; } = null!;

    public virtual ICollection<Person> People { get; set; } = new List<Person>();
}
