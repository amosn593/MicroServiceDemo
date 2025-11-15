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
    [Column(TypeName = "nvarchar(250)")]
    public string Payload { get; set; } // The event serialized as JSON
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; } // When it was processed
}

public class PaymentOutboxMessage
{
    [Key]
    public Guid Id { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public string Type { get; set; } // e.g., "OrderCreatedEvent"
    [Column(TypeName = "nvarchar(250)")]
    public string Payload { get; set; } // The event serialized as JSON
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; } // When it was processed
}

public class NotificationOutboxMessage
{
    [Key]
    public Guid Id { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public string Type { get; set; } // e.g., "OrderCreatedEvent"
    [Column(TypeName = "nvarchar(250)")]
    public string Payload { get; set; } // The event serialized as JSON
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; } // When it was processed
}
