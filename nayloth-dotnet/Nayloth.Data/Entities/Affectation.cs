using System;
using System.Collections.Generic;

namespace Nayloth.Data.Entities;

public partial class Affectation
{
    public Guid IdAffectation { get; set; }

    public DateTime DateDebut { get; set; }

    public DateTime? DateFin { get; set; }

    public string StatutAffectation { get; set; } = null!;

    public Guid ContratId { get; set; }

    public Guid AgentId { get; set; }

    public Guid ManagerId { get; set; }
}
