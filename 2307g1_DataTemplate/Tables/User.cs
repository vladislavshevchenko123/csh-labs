using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace _2307g1_DataTemplate.Tables;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FullName { get; set; }

    public int RoleId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<SessionPlayer> SessionPlayers { get; set; } = new List<SessionPlayer>();

    public virtual ICollection<UserRating> UserRatings { get; set; } = new List<UserRating>();
}
