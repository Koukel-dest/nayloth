using System;
using System.Collections.Generic;

namespace Nayloth.Data.Entities;

public partial class Agent
{
    public Guid IdAgent { get; set; }

    public Guid UserId { get; set; }

    public string? Telephone { get; set; }

    public DateTime? DateEntree { get; set; }

    public string? Notes { get; set; }
}
