using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CinemaTicketBookingSystem.Core.Models;

[Table("SHOWTIME")]
public partial class Showtime
{
    [Key]
    [Column("SHOWTIME_ID", TypeName = "NUMBER")]
    public decimal ShowtimeId { get; set; }

    [Column("MOVIE_ID", TypeName = "NUMBER")]
    public decimal MovieId { get; set; }

    [Column("HALL_ID", TypeName = "NUMBER")]
    public decimal HallId { get; set; }

    [Column("TICKET_PRICE", TypeName = "NUMBER(10,2)")]
    public decimal TicketPrice { get; set; }

    [Column("START_DATETIME", TypeName = "DATE")]
    public DateTime StartDatetime { get; set; }

    [Column("SHOWTIME_STATUS")]
    [StringLength(20)]
    [Unicode(false)]
    public string ShowtimeStatus { get; set; } = null!;

    [InverseProperty("Showtime")]
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    [ForeignKey("HallId")]
    [InverseProperty("Showtimes")]
    public virtual CinemaHall Hall { get; set; } = null!;

    [ForeignKey("MovieId")]
    [InverseProperty("Showtimes")]
    public virtual Movie Movie { get; set; } = null!;
}
