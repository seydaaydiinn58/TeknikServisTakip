using System;
using System.Collections.Generic;

namespace TeknikServisTakip.Models;

public partial class ServiceLog
{
    public int LogId { get; set; }

    public int TicketId { get; set; }

    public int AuthorId { get; set; }

    public string Note { get; set; } = null!;

    public string? PartsUsed { get; set; }

    public decimal? ServiceFee { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User Author { get; set; } = null!;

    public virtual ServiceTicket Ticket { get; set; } = null!;
}
