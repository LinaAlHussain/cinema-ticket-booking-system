using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CinemaTicketBookingSystem.Core.Models;

[Table("MOVIE")]
public partial class Movie
{
    [Key]
    [Column("MOVIE_ID", TypeName = "NUMBER")]
    public decimal MovieId { get; set; }

    [Column("TITLE")]
    [StringLength(200)]
    [Unicode(false)]
    public string Title { get; set; } = null!;

    [Column("GENRE")]
    [StringLength(100)]
    [Unicode(false)]
    public string Genre { get; set; } = null!;

    [Column("DESCRIPTION")]
    [StringLength(2000)]
    [Unicode(false)]
    public string Description { get; set; } = null!;

    [Column("DURATION_MINUTES")]
    [Precision(4)]
    public byte DurationMinutes { get; set; }

    [Column("RELEASE_DATE", TypeName = "DATE")]
    public DateTime ReleaseDate { get; set; }

    [Column("AGE_RATING")]
    [StringLength(20)]
    [Unicode(false)]
    public string AgeRating { get; set; } = null!;

    [Column("POSTER")]
    [StringLength(500)]
    [Unicode(false)]
    public string Poster { get; set; } = null!;

    [Column("MOVIE_STATUS")]
    [StringLength(30)]
    [Unicode(false)]
    public string MovieStatus { get; set; } = null!;

    [Required]
    [Column("IS_FEATURED", TypeName = "NUMBER(1)")]
    public bool? IsFeatured { get; set; }

    [Required]
    [Column("IS_DELETED", TypeName = "NUMBER(1)")]
    public bool? IsDeleted { get; set; }

    [InverseProperty("Movie")]
    public virtual ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();
}
