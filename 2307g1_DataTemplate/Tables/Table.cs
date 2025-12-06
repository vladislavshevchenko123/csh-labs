using System;
using System.Collections.Generic;

namespace _2307g1_DataTemplate.Tables;

public partial class Table
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Capacity { get; set; }

    public int? PositionX { get; set; }

    public int? PositionY { get; set; }

    public string ShapePolygon { get; set; } = null!;

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
