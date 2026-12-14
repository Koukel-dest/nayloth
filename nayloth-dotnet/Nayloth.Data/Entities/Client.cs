using System;
using System.Collections.Generic;

namespace Nayloth.Data.Entities;

public partial class Client
{
    public Guid IdClient { get; set; }

    public string Nom { get; set; } = null!;

    public string Siret { get; set; } = null!;

    public string ContactEmail { get; set; } = null!;
}
