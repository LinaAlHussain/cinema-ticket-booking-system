using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CinemaTicketBookingSystem.Core.Models;

[Table("CINEMA_HALLS")]
[Index("HallName", Name = "SYS_C008380", IsUnique = true)]
public partial class CinemaHall
{
    [Key]
    [Column("HALL_ID", TypeName = "NUMBER")]
    public decimal HallId { get; set; }

    [Column("HALL_NAME")]
    [StringLength(200)]
    [Unicode(false)]
    public string HallName { get; set; } = null!;

    [Column("ROW_COUNT")]
    [Precision(3)]
    public byte RowCount { get; set; }

    [Column("COL_COUNT")]
    [Precision(3)]
    public byte ColCount { get; set; }

    [Column("CAPACITY", TypeName = "NUMBER")]
    public decimal? Capacity { get; set; }

    [Required]
    [Column("IS_DELETED", TypeName = "NUMBER(1)")]
    public bool? IsDeleted { get; set; }

    [InverseProperty("Hall")]
    public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();

    [InverseProperty("Hall")]
    public virtual ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();
}
