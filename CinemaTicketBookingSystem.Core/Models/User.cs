using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CinemaTicketBookingSystem.Core.Models;

[Table("USERS")]
[Index("Email", Name = "SYS_C008355", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("USER_ID", TypeName = "NUMBER")]
    public decimal UserId { get; set; }

    [Column("ROLE")]
    [StringLength(20)]
    [Unicode(false)]
    public string Role { get; set; } = null!;

    [Column("EMAIL")]
    [StringLength(200)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [Column("PASSWORD_HASH")]
    [StringLength(255)]
    [Unicode(false)]
    public string PasswordHash { get; set; } = null!;

    [Column("PHONE")]
    [StringLength(20)]
    [Unicode(false)]
    public string Phone { get; set; } = null!;

    [Column("FULLNAME")]
    [StringLength(100)]
    [Unicode(false)]
    public string Fullname { get; set; } = null!;

    [Column("CREATED_AT", TypeName = "DATE")]
    public DateTime CreatedAt { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
