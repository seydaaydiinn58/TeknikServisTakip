using System;
using System.Collections.Generic;

namespace TeknikServisTakip.Models;

public partial class User
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Phone { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Device> Devices { get; set; } = new List<Device>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<ServiceLog> ServiceLogs { get; set; } = new List<ServiceLog>();

    public virtual ICollection<ServiceTicket> ServiceTicketConsumers { get; set; } = new List<ServiceTicket>();

    public virtual ICollection<ServiceTicket> ServiceTicketTechnicians { get; set; } = new List<ServiceTicket>();
}
