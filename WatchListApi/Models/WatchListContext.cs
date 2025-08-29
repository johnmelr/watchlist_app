using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WatchListApi.Models;

public partial class WatchListContext : DbContext
{
    public WatchListContext()
    {
    }

    public WatchListContext(DbContextOptions<WatchListContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Anime> Animes { get; set; }

    public virtual DbSet<AnimeList> AnimeLists { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<MoviesList> MoviesLists { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<WatchListUser> WatchListUsers { get; set; }

//     protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
// #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//         => optionsBuilder.UseSqlServer("Server=localhost;Database=WatchList;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Anime>(entity =>
        {
            entity.HasKey(e => e.AnimeId).HasName("PK__Anime__AF82110A7D85BD9C");

            entity.ToTable("Anime");

            entity.Property(e => e.AnimeId).HasColumnName("AnimeID");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Language)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rating).HasColumnType("decimal(3, 1)");
            entity.Property(e => e.Studio)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasMany(d => d.Genres).WithMany(p => p.Animes)
                .UsingEntity<Dictionary<string, object>>(
                    "AnimeGenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("GenreId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__AnimeGenr__Genre__534D60F1"),
                    l => l.HasOne<Anime>().WithMany()
                        .HasForeignKey("AnimeId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__AnimeGenr__Anime__52593CB8"),
                    j =>
                    {
                        j.HasKey("AnimeId", "GenreId").HasName("PK__AnimeGen__5FBA415F0E87BA1E");
                        j.ToTable("AnimeGenres");
                        j.IndexerProperty<int>("AnimeId").HasColumnName("AnimeID");
                        j.IndexerProperty<int>("GenreId").HasColumnName("GenreID");
                    });
        });

        modelBuilder.Entity<AnimeList>(entity =>
        {
            entity.HasKey(e => e.WatchListId).HasName("PK__AnimeLis__9C4DA35E98C190FA");

            entity.ToTable("AnimeList");

            entity.Property(e => e.WatchListId).HasColumnName("WatchListID");
            entity.Property(e => e.AnimeId).HasColumnName("AnimeID");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Anime).WithMany(p => p.AnimeLists)
                .HasForeignKey(d => d.AnimeId)
                .HasConstraintName("FK__AnimeList__Anime__45F365D3");

            entity.HasOne(d => d.User).WithMany(p => p.AnimeLists)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AnimeList__UserI__440B1D61");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.GenreId).HasName("PK__Genres__0385055E5B35D113");

            entity.HasIndex(e => e.GenreName, "UQ__Genres__BBE1C339907C827B").IsUnique();

            entity.Property(e => e.GenreId).HasColumnName("GenreID");
            entity.Property(e => e.GenreName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.MovieId).HasName("PK__Movies__4BD2943A8CC74F49");

            entity.Property(e => e.MovieId).HasColumnName("MovieID");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Director)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Language)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rating).HasColumnType("decimal(3, 1)");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasMany(d => d.Genres).WithMany(p => p.Movies)
                .UsingEntity<Dictionary<string, object>>(
                    "MovieGenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("GenreId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__MovieGenr__Genre__4F7CD00D"),
                    l => l.HasOne<Movie>().WithMany()
                        .HasForeignKey("MovieId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__MovieGenr__Movie__4E88ABD4"),
                    j =>
                    {
                        j.HasKey("MovieId", "GenreId").HasName("PK__MovieGen__BBEAC46F1167BB98");
                        j.ToTable("MovieGenres");
                        j.IndexerProperty<int>("MovieId").HasColumnName("MovieID");
                        j.IndexerProperty<int>("GenreId").HasColumnName("GenreID");
                    });
        });

        modelBuilder.Entity<MoviesList>(entity =>
        {
            entity.HasKey(e => e.MoviesListId).HasName("PK__MoviesLi__93865C06F955093F");

            entity.ToTable("MoviesList");

            entity.Property(e => e.MoviesListId).HasColumnName("MoviesListID");
            entity.Property(e => e.MovieId).HasColumnName("MovieID");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Movie).WithMany(p => p.MoviesLists)
                .HasForeignKey(d => d.MovieId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MoviesLis__Movie__412EB0B6");

            entity.HasOne(d => d.User).WithMany(p => p.MoviesLists)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MoviesLis__UserI__403A8C7D");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("PK__Status__C8EE204309F79414");

            entity.ToTable("Status");

            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.StatusName).HasMaxLength(20);
        });

        modelBuilder.Entity<WatchListUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__WatchLis__1788CCAC390F6642");

            entity.ToTable("WatchListUser");

            entity.HasIndex(e => e.Username, "UQ__WatchLis__536C85E449A7D823").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
