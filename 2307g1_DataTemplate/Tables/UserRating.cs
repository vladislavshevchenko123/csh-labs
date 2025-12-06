using System;
using System.Collections.Generic;
using _2307g1_DataTemplate.Models.Entities;

namespace _2307g1_DataTemplate.Tables;

public partial class UserRating
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int GameId { get; set; }

    public int EloRating { get; set; }

    public int? GamesPlayed { get; set; }

    public DateTime? LastPlayed { get; set; }

    public virtual Game Game { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
