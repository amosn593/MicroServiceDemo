using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Shared.Models;

public class Booking
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    [Column(TypeName = "nvarchar(100)")]
    public string CustomerName { get; set; }
    public DateTimeOffset Date { get; set; } = DateTimeOffset.UtcNow;
    [Required]
    [Range(1, 10000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    public bool? IsSuccessful { get; set; } = false;
    [Required]
    public Guid MessageId { get; set; }
    [Column(TypeName = "nvarchar(100)")]
    public string? TraceId { get; set; }

}


public class BookingDto
{
   
    [Required]
    [Column(TypeName = "nvarchar(100)")]
    public string CustomerName { get; set; }
    [Required]
    [Range(1, 10000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

}
