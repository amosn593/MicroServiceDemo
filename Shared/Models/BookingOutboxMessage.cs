using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Shared.Models;

public class BookingOutboxMessage
{
    [Key]
    public Guid Id { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public string Type { get; set; } // e.g., "OrderCreatedEvent"
    [Required]
    public string Payload { get; set; } // The event serialized as JSON
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; } // When it was processed
    [Column(TypeName = "nvarchar(100)")]
    public string? TraceId { get; set; }
    [Column(TypeName = "nvarchar(100)")]
    public string? SpanId { get; set; }
    public byte? TraceFlags { get; set; }
}

public class PaymentOutboxMessage
{
    [Key]
    public Guid Id { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public string Type { get; set; } // e.g., "OrderCreatedEvent"
    [Required]
    public string Payload { get; set; } // The event serialized as JSON
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; } // When it was processed
    [Column(TypeName = "nvarchar(100)")]
    public string? TraceId { get; set; }
    [Column(TypeName = "nvarchar(100)")]
    public string? SpanId { get; set; }
    public byte? TraceFlags { get; set; }
}

public class NotificationOutboxMessage
{
    [Key]
    public Guid Id { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public string Type { get; set; } // e.g., "OrderCreatedEvent"
    [Required]
    public string Payload { get; set; } // The event serialized as JSON
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; } // When it was processed
    [Column(TypeName = "nvarchar(100)")]
    public string? TraceId { get; set; }
    [Column(TypeName = "nvarchar(100)")]
    public string? SpanId { get; set; }
    public byte? TraceFlags { get; set; }
}
