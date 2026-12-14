using System;
using System.Collections.Generic;

namespace Nayloth.Data.Entities;

public partial class Devi
{
    public Guid IdDevis { get; set; }

    public decimal MontantHt { get; set; }

    public string StatutDevis { get; set; } = null!;

    public DateTime CreeLe { get; set; }

    public Guid? ContratId { get; set; }
}
