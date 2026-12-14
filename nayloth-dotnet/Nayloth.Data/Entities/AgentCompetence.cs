using System;
using System.Collections.Generic;

namespace Nayloth.Data.Entities;

public partial class AgentCompetence
{
    public Guid IdAgentCompetence { get; set; }

    public Guid AgentId { get; set; }

    public Guid CompetenceId { get; set; }
}
