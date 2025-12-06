using System;
using System.Collections.Generic;

namespace _2307g1_DataTemplate.Tables;

public partial class Payment
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int? ReservationId { get; set; }

    public int? SessionId { get; set; }

    public decimal Amount { get; set; }

    public string? PaymentMethod { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? Description { get; set; }

    public virtual Reservation? Reservation { get; set; }

    public virtual GameSession? Session { get; set; }

    public virtual User User { get; set; } = null!;
}
