using System;
using System.Collections.Generic;

namespace Nayloth.Data.Entities;

public partial class User
{
    public Guid IdUser { get; set; }

    public string Prenom { get; set; } = null!;

    public string Nom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Pwd { get; set; } = null!;

    public string URole { get; set; } = null!;
}
