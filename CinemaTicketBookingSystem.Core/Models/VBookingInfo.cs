using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CinemaTicketBookingSystem.Core.Models;

[Keyless]
public partial class VBookingInfo
{
    [Column("BOOKING_ID", TypeName = "NUMBER")]
    public decimal BookingId { get; set; }

    [Column("BOOKING_REF")]
    [StringLength(50)]
    [Unicode(false)]
    public string BookingRef { get; set; } = null!;

    [Column("USER_ID", TypeName = "NUMBER")]
    public decimal UserId { get; set; }

    [Column("FULLNAME")]
    [StringLength(100)]
    [Unicode(false)]
    public string Fullname { get; set; } = null!;

    [Column("TITLE")]
    [StringLength(200)]
    [Unicode(false)]
    public string Title { get; set; } = null!;

    [Column("HALL_NAME")]
    [StringLength(200)]
    [Unicode(false)]
    public string HallName { get; set; } = null!;

    [Column("START_DATETIME", TypeName = "DATE")]
    public DateTime StartDatetime { get; set; }

    [Column("TOTAL_AMOUNT", TypeName = "NUMBER(10,2)")]
    public decimal TotalAmount { get; set; }

    [Column("BOOKING_STATUS")]
    [StringLength(20)]
    [Unicode(false)]
    public string BookingStatus { get; set; } = null!;

    [Column("BOOKING_DATE", TypeName = "DATE")]
    public DateTime BookingDate { get; set; }
}
