using System;
using System.Collections.Generic;

namespace IPI_Link_SGBD_Async.Models;

public partial class Person
{
    public int Id { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    /// <summary>
    /// linked to fonction.pkey
    /// </summary>
    public int Fct { get; set; }

    public virtual Fonction FctNavigation { get; set; } = null!;
}
