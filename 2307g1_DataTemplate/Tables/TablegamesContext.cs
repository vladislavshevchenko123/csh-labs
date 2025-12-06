using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace _2307g1_DataTemplate.Tables;

public partial class TablegamesContext : DbContext
{
    public TablegamesContext()
    {
    }

    public TablegamesContext(DbContextOptions<TablegamesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<GameCopy> GameCopies { get; set; }

    public virtual DbSet<GameSession> GameSessions { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Reservation> Reservations { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SessionPlayer> SessionPlayers { get; set; }

    public virtual DbSet<Table> Tables { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRating> UserRatings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog=tablegames; Integrated Security = true; TrustServerCertificate = true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Game__3214EC07112F7A80");

            entity.ToTable("Game");

            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.RulesUrl).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<GameCopy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GameCopy__3214EC07919A8F1B");

            entity.ToTable("GameCopy");

            entity.HasIndex(e => e.InventoryNumber, "UQ__GameCopy__D6D65CC81AAD6E12").IsUnique();

            entity.Property(e => e.Condition).HasDefaultValue(10);
            entity.Property(e => e.InventoryNumber).HasMaxLength(100);
            entity.Property(e => e.IsAvailable).HasDefaultValue(true);

            entity.HasOne(d => d.Game).WithMany(p => p.GameCopies)
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GameCopy__GameId__693CA210");
        });

        modelBuilder.Entity<GameSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GameSess__3214EC073ECBCCC1");

            entity.ToTable("GameSession");

            entity.HasIndex(e => new { e.StartTime, e.EndTime }, "IX_GameSession_Time");

            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("planned");

            entity.HasOne(d => d.GameCopy).WithMany(p => p.GameSessions)
                .HasForeignKey(d => d.GameCopyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GameSessi__GameC__787EE5A0");

            entity.HasOne(d => d.Moderator).WithMany(p => p.GameSessions)
                .HasForeignKey(d => d.ModeratorId)
                .HasConstraintName("FK__GameSessi__Moder__7A672E12");

            entity.HasOne(d => d.Table).WithMany(p => p.GameSessions)
                .HasForeignKey(d => d.TableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GameSessi__Table__797309D9");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Payment__3214EC07BA4A5A6C");

            entity.ToTable("Payment");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("pending");

            entity.HasOne(d => d.Reservation).WithMany(p => p.Payments)
                .HasForeignKey(d => d.ReservationId)
                .HasConstraintName("FK__Payment__Reserva__0B91BA14");

            entity.HasOne(d => d.Session).WithMany(p => p.Payments)
                .HasForeignKey(d => d.SessionId)
                .HasConstraintName("FK__Payment__Session__0C85DE4D");

            entity.HasOne(d => d.User).WithMany(p => p.Payments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payment__UserId__0A9D95DB");
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Reservat__3214EC074D82DF4E");

            entity.ToTable("Reservation");

            entity.HasIndex(e => new { e.StartTime, e.EndTime }, "IX_Reservation_Time");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("pending");

            entity.HasOne(d => d.Table).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.TableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reservati__Table__71D1E811");

            entity.HasOne(d => d.User).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reservati__UserI__72C60C4A");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Role__3214EC07F978F01B");

            entity.ToTable("Role");

            entity.HasIndex(e => e.Name, "UQ__Role__737584F683E70104").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<SessionPlayer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SessionP__3214EC0745D270B8");

            entity.ToTable("SessionPlayer");

            entity.HasIndex(e => e.UserId, "IX_SessionPlayer_User");

            entity.HasIndex(e => new { e.SessionId, e.UserId }, "UQ_SessionPlayer").IsUnique();

            entity.Property(e => e.IsWinner).HasDefaultValue(false);

            entity.HasOne(d => d.Session).WithMany(p => p.SessionPlayers)
                .HasForeignKey(d => d.SessionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SessionPl__Sessi__7F2BE32F");

            entity.HasOne(d => d.User).WithMany(p => p.SessionPlayers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SessionPl__UserI__00200768");
        });

        modelBuilder.Entity<Table>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Table__3214EC07B91DDABE");

            entity.ToTable("Table");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User__3214EC07DB6457A4");

            entity.ToTable("User");

            entity.HasIndex(e => e.Username, "UQ__User__536C85E4575A688C").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Username).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__User__RoleId__60A75C0F");
        });

        modelBuilder.Entity<UserRating>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserRati__3214EC07095ED4A2");

            entity.ToTable("UserRating");

            entity.HasIndex(e => e.GameId, "IX_UserRating_Game");

            entity.HasIndex(e => e.UserId, "IX_UserRating_User");

            entity.HasIndex(e => new { e.UserId, e.GameId }, "UQ_UserRating").IsUnique();

            entity.Property(e => e.EloRating).HasDefaultValue(1000);
            entity.Property(e => e.GamesPlayed).HasDefaultValue(0);

            entity.HasOne(d => d.Game).WithMany(p => p.UserRatings)
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserRatin__GameI__05D8E0BE");

            entity.HasOne(d => d.User).WithMany(p => p.UserRatings)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserRatin__UserI__04E4BC85");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
