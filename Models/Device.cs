using System;
using System.Collections.Generic;

namespace TeknikServisTakip.Models;

public partial class Device
{
    public int DeviceId { get; set; }

    public int OwnerId { get; set; }

    public int CategoryId { get; set; }

    public string Brand { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string SerialNumber { get; set; } = null!;

    public DateOnly? WarrantyEndDate { get; set; }

    public virtual DeviceCategory Category { get; set; } = null!;

    public virtual User Owner { get; set; } = null!;

    public virtual ICollection<ServiceTicket> ServiceTickets { get; set; } = new List<ServiceTicket>();
}
