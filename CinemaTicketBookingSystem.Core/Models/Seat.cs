using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CinemaTicketBookingSystem.Core.Models;

[Table("SEAT")]
[Index("HallId", "RowLabel", "SeatNumber", Name = "UQ_SEAT_HALL_POS", IsUnique = true)]
public partial class Seat
{
    [Key]
    [Column("SEAT_ID", TypeName = "NUMBER")]
    public decimal SeatId { get; set; }

    [Column("HALL_ID", TypeName = "NUMBER")]
    public decimal HallId { get; set; }

    [Column("ROW_LABEL")]
    [StringLength(2)]
    [Unicode(false)]
    public string RowLabel { get; set; } = null!;

    [Column("SEAT_NUMBER")]
    [Precision(3)]
    public byte SeatNumber { get; set; }

    [InverseProperty("Seat")]
    public virtual ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();

    [ForeignKey("HallId")]
    [InverseProperty("Seats")]
    public virtual CinemaHall Hall { get; set; } = null!;
}
