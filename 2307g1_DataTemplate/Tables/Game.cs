using System;
using System.Collections.Generic;

namespace _2307g1_DataTemplate.Tables;

public partial class Game
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int? MinPlayers { get; set; }

    public int? MaxPlayers { get; set; }

    public int? Complexity { get; set; }

    public int? AvgDurationMinutes { get; set; }

    public string? RulesUrl { get; set; }

    public string? ImageUrl { get; set; }

    public virtual ICollection<GameCopy> GameCopies { get; set; } = new List<GameCopy>();

    public virtual ICollection<UserRating> UserRatings { get; set; } = new List<UserRating>();
}
