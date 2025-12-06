using System;
using System.Collections.Generic;

namespace _2307g1_DataTemplate.Tables;

public partial class SessionPlayer
{
    public int Id { get; set; }

    public int SessionId { get; set; }

    public int UserId { get; set; }

    public bool? IsWinner { get; set; }

    public int? Score { get; set; }

    public virtual GameSession Session { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
