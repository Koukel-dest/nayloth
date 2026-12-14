using System;
using System.Collections.Generic;

namespace Nayloth.Data.Entities;

public partial class Contrat
{
    public Guid IdContrat { get; set; }

    public string Titre { get; set; } = null!;

    public string StatutContrat { get; set; } = null!;

    public int QuotaAgents { get; set; }

    public DateTime DateDebut { get; set; }

    public DateTime? DateFin { get; set; }

    public Guid ClientId { get; set; }

    public Guid AdminId { get; set; }

    public Guid ManagerId { get; set; }
}
