using System;
using System.Collections.Generic;
using CinemaTicketBookingSystem.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaTicketBookingSystem.Core.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<BookingSeat> BookingSeats { get; set; }

    public virtual DbSet<CinemaHall> CinemaHalls { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<Seat> Seats { get; set; }

    public virtual DbSet<Showtime> Showtimes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VBookingInfo> VBookingInfos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("Data Source=localhost:1521/XEPDB1;User Id=BookingSystem;Password=YOUR_PASSWORD;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("BOOKINGSYSTEM")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("SYS_C008409");

            entity.Property(e => e.BookingId).ValueGeneratedOnAdd();
            entity.Property(e => e.BookingDate).HasDefaultValueSql("SYSDATE ");
            entity.Property(e => e.BookingStatus).HasDefaultValueSql("'PENDING' ");

            entity.HasOne(d => d.Showtime).WithMany(p => p.Bookings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BOOKING_SHOWTIME");

            entity.HasOne(d => d.User).WithMany(p => p.Bookings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BOOKING_USER");
        });

        modelBuilder.Entity<BookingSeat>(entity =>
        {
            entity.HasKey(e => e.BookingSeatId).HasName("SYS_C008420");

            entity.Property(e => e.BookingSeatId).ValueGeneratedOnAdd();
            entity.Property(e => e.IsActive).HasDefaultValueSql("1 ");

            entity.HasOne(d => d.Seat).WithMany(p => p.BookingSeats)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BS_SEAT");

            entity.HasOne(d => d.Booking).WithMany(p => p.BookingSeats)
                .HasPrincipalKey(p => new { p.BookingId, p.ShowtimeId })
                .HasForeignKey(d => new { d.BookingId, d.ShowtimeId })
                .HasConstraintName("FK_BS_BOOKING");
        });

        modelBuilder.Entity<CinemaHall>(entity =>
        {
            entity.HasKey(e => e.HallId).HasName("SYS_C008379");

            entity.Property(e => e.HallId).ValueGeneratedOnAdd();
            entity.Property(e => e.Capacity).HasComputedColumnSql("\"ROW_COUNT\"*\"COL_COUNT\"", false);
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("0 ");
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.MovieId).HasName("SYS_C008371");

            entity.Property(e => e.MovieId).ValueGeneratedOnAdd();
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("0 ");
            entity.Property(e => e.IsFeatured).HasDefaultValueSql("0 ");
            entity.Property(e => e.MovieStatus).HasDefaultValueSql("'CURRENTLY_SHOWING' ");
        });

        modelBuilder.Entity<Seat>(entity =>
        {
            entity.HasKey(e => e.SeatId).HasName("SYS_C008386");

            entity.Property(e => e.SeatId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.Hall).WithMany(p => p.Seats)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SEAT_HALL");
        });

        modelBuilder.Entity<Showtime>(entity =>
        {
            entity.HasKey(e => e.ShowtimeId).HasName("SYS_C008397");

            entity.Property(e => e.ShowtimeId).ValueGeneratedOnAdd();
            entity.Property(e => e.ShowtimeStatus).HasDefaultValueSql("'ACTIVE' ");

            entity.HasOne(d => d.Hall).WithMany(p => p.Showtimes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SHOWTIME_HALL");

            entity.HasOne(d => d.Movie).WithMany(p => p.Showtimes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SHOWTIME_MOVIE");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("SYS_C008354");

            entity.Property(e => e.UserId).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSDATE ");
            entity.Property(e => e.Role).HasDefaultValueSql("'CUSTOMER' ");
        });

        modelBuilder.Entity<VBookingInfo>(entity =>
        {
            entity.ToView("V_BOOKING_INFO");

            entity.Property(e => e.BookingId).ValueGeneratedOnAdd();
        });
        modelBuilder.HasSequence("BOOKING_REF_SEQ");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

