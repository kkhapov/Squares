using Microsoft.EntityFrameworkCore;
using SquaresBackend.Entities;

namespace SquaresBackend;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<GameMetaInfo> GameMetaInfos => Set<GameMetaInfo>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<SessionPlayer> SessionPlayers => Set<SessionPlayer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GameMetaInfo>(entity =>
        {
            entity.ToTable("game_meta_info", table => table.HasCheckConstraint(
                "ck_game_players",
                "min_players > 0 AND max_players >= min_players"));

            entity.HasKey(game => game.Id);

            entity.Property(game => game.Id)
                .HasColumnName("id")
                .HasMaxLength(64);

            entity.Property(game => game.Title)
                .HasColumnName("title")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(game => game.Description)
                .HasColumnName("description")
                .HasMaxLength(2000);

            entity.Property(game => game.MinPlayers)
                .HasColumnName("min_players")
                .HasDefaultValue((short)2);

            entity.Property(game => game.MaxPlayers)
                .HasColumnName("max_players")
                .HasDefaultValue((short)2);

            entity.Property(game => game.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);

            entity.HasIndex(game => game.IsActive);

            entity.HasData(new GameMetaInfo
            {
                Id = "squares",
                Title = "Squares",
                Description = null,
                MinPlayers = 2,
                MaxPlayers = 2,
                IsActive = true,
            });
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("app_user");

            entity.HasKey(user => user.Id);

            entity.Property(user => user.Id)
                .HasColumnName("id");

            entity.Property(user => user.DisplayName)
                .HasColumnName("display_name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(user => user.IsGuest)
                .HasColumnName("is_guest")
                .HasDefaultValue(true);
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.ToTable("session", table => table.HasCheckConstraint(
                "ck_session_status",
                "status IN ('waiting', 'in_progress', 'finished')"));

            entity.HasKey(session => session.Id);

            entity.Property(session => session.Id)
                .HasColumnName("id");

            entity.Property(session => session.GameId)
                .HasColumnName("game_id")
                .HasMaxLength(64)
                .IsRequired();

            entity.Property(session => session.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasDefaultValue("waiting")
                .IsRequired();

            entity.Property(session => session.GameState)
                .HasColumnName("game_state")
                .HasColumnType("jsonb")
                .HasDefaultValueSql("'{}'::jsonb")
                .IsRequired();

            entity.HasOne<GameMetaInfo>()
                .WithMany()
                .HasForeignKey(session => session.GameId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(session => new { session.GameId, session.Status });
        });

        modelBuilder.Entity<SessionPlayer>(entity =>
        {
            entity.ToTable("session_player");

            entity.HasKey(player => new { player.SessionId, player.Seat });

            entity.Property(player => player.SessionId)
                .HasColumnName("session_id");

            entity.Property(player => player.UserId)
                .HasColumnName("user_id");

            entity.Property(player => player.Seat)
                .HasColumnName("seat");

            entity.HasOne<Session>()
                .WithMany()
                .HasForeignKey(player => player.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(player => player.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(player => new { player.SessionId, player.UserId })
                .IsUnique();
        });
    }
}
