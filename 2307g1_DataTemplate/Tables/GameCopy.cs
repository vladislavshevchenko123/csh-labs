using System;
using System.Collections.Generic;

namespace _2307g1_DataTemplate.Tables;

public partial class GameCopy
{
    public int Id { get; set; }

    public int GameId { get; set; }

    public string InventoryNumber { get; set; } = null!;

    public int? Condition { get; set; }

    public bool? IsAvailable { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public string? Notes { get; set; }

    public virtual Game Game { get; set; } = null!;

    public virtual ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
}
