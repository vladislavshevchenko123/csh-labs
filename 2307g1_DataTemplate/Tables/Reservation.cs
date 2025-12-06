using System;
using System.Collections.Generic;

namespace _2307g1_DataTemplate.Tables;

public partial class Reservation
{
    public int Id { get; set; }

    public int TableId { get; set; }

    public int UserId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? Notes { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Table Table { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
