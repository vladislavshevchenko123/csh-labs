using System;
using System.Collections.Generic;

namespace _2307g1_DataTemplate.Tables;

public partial class GameSession
{
    public int Id { get; set; }

    public int GameCopyId { get; set; }

    public int TableId { get; set; }

    public int? ModeratorId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public virtual GameCopy GameCopy { get; set; } = null!;

    public virtual User? Moderator { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<SessionPlayer> SessionPlayers { get; set; } = new List<SessionPlayer>();

    public virtual Table Table { get; set; } = null!;
}
