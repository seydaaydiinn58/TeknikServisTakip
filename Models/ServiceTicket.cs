using System;
using System.Collections.Generic;

namespace TeknikServisTakip.Models;

public partial class ServiceTicket
{
    public int TicketId { get; set; }

    public int DeviceId { get; set; }

    public int ConsumerId { get; set; }

    public int? TechnicianId { get; set; }

    public int StatusId { get; set; }

    public string IssueTitle { get; set; } = null!;

    public string IssueDescription { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int? ConsumerRating { get; set; }

    public string? ConsumerFeedback { get; set; }

    public virtual User Consumer { get; set; } = null!;

    public virtual Device Device { get; set; } = null!;

    public virtual ICollection<ServiceLog> ServiceLogs { get; set; } = new List<ServiceLog>();

    public virtual ServiceStatus Status { get; set; } = null!;

    public virtual User? Technician { get; set; }
}
