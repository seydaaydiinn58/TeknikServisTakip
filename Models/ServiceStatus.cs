using System;
using System.Collections.Generic;

namespace TeknikServisTakip.Models;

public partial class ServiceStatus
{
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<ServiceTicket> ServiceTickets { get; set; } = new List<ServiceTicket>();
}
