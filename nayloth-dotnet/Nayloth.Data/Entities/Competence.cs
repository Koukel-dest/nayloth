using System;
using System.Collections.Generic;

namespace Nayloth.Data.Entities;

public partial class Competence
{
    public Guid IdCompetence { get; set; }

    public string Nom { get; set; } = null!;

    public string? Description { get; set; }
}
