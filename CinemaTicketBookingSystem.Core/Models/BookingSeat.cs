using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CinemaTicketBookingSystem.Core.Models;

[Table("BOOKING_SEAT")]
[Index("BookingId", "SeatId", Name = "UQ_BOOKING_SEAT", IsUnique = true)]
public partial class BookingSeat
{
    [Key]
    [Column("BOOKING_SEAT_ID", TypeName = "NUMBER")]
    public decimal BookingSeatId { get; set; }

    [Column("BOOKING_ID", TypeName = "NUMBER")]
    public decimal BookingId { get; set; }

    [Column("SHOWTIME_ID", TypeName = "NUMBER")]
    public decimal ShowtimeId { get; set; }

    [Column("SEAT_ID", TypeName = "NUMBER")]
    public decimal SeatId { get; set; }

    [Required]
    [Column("IS_ACTIVE", TypeName = "NUMBER(1)")]
    public bool? IsActive { get; set; }

    [ForeignKey("BookingId, ShowtimeId")]
    [InverseProperty("BookingSeats")]
    public virtual Booking Booking { get; set; } = null!;

    [ForeignKey("SeatId")]
    [InverseProperty("BookingSeats")]
    public virtual Seat Seat { get; set; } = null!;
}
