using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CinemaTicketBookingSystem.Core.Models;

[Table("BOOKING")]
[Index("BookingRef", Name = "SYS_C008410", IsUnique = true)]
[Index("BookingId", "ShowtimeId", Name = "UQ_BOOKING_SHOW", IsUnique = true)]
public partial class Booking
{
    [Key]
    [Column("BOOKING_ID", TypeName = "NUMBER")]
    public decimal BookingId { get; set; }

    [Column("USER_ID", TypeName = "NUMBER")]
    public decimal UserId { get; set; }

    [Column("SHOWTIME_ID", TypeName = "NUMBER")]
    public decimal ShowtimeId { get; set; }

    [Column("TOTAL_AMOUNT", TypeName = "NUMBER(10,2)")]
    public decimal TotalAmount { get; set; }

    [Column("BOOKING_STATUS")]
    [StringLength(20)]
    [Unicode(false)]
    public string BookingStatus { get; set; } = null!;

    [Column("BOOKING_DATE", TypeName = "DATE")]
    public DateTime BookingDate { get; set; }

    [Column("BOOKING_REF")]
    [StringLength(50)]
    [Unicode(false)]
    public string BookingRef { get; set; } = null!;

    [InverseProperty("Booking")]
    public virtual ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();

    [ForeignKey("ShowtimeId")]
    [InverseProperty("Bookings")]
    public virtual Showtime Showtime { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Bookings")]
    public virtual User User { get; set; } = null!;
}
