using System;
using System.Collections.Generic;

namespace Nayloth.Data.Entities;

public partial class Facture
{
    public Guid IdFacture { get; set; }

    public decimal MontantTtc { get; set; }

    public DateTime DateEcheance { get; set; }

    public string StatutPaiement { get; set; } = null!;

    public Guid ContratId { get; set; }
}
