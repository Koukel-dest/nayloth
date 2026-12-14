using System;
using System.Collections.Generic;

namespace Nayloth.Data.Entities;

public partial class Notification
{
    public Guid IdNotification { get; set; }

    public string Message { get; set; } = null!;

    public DateTime CreeLe { get; set; }

    public Guid UserId { get; set; }
}
