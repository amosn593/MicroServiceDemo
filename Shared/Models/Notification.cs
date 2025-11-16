using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Shared.Models;

public class Notification
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    [Range(1, 10000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    [Required]
    [Column(TypeName = "nvarchar(100)")]
    public string CustomerName { get; set; }
    public DateTimeOffset NotificationDate { get; set; }
    public bool? IsSuccessful { get; set; }
    [Required]
    public Guid MessageId { get; set; }
    [Column(TypeName = "nvarchar(100)")]
    public string? TraceId { get; set; }
}
