using System.Diagnostics;
using System.Text.Json;
using System.Transactions;
using Azure.Core;
using BookingAPI.Worker;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scalar.AspNetCore;
using Shared;
using Shared.Data;
using Shared.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Configure("Booking");

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHostedService<WorkerBooking>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();


app.MapPost("/book", async ([FromBody] BookingDto bookingDto, ApplicationDbContext _dbContext, ILogger<Program> _logger) =>
{
    _logger.LogInformation(" Received Booking request: {@request}", JsonSerializer.Serialize(bookingDto));
    
    using var Transaction = await _dbContext.Database.BeginTransactionAsync();

    var MessageId = Guid.NewGuid();

    var booking = new Booking
    {
        Id = Guid.NewGuid(),
        CustomerName = bookingDto.CustomerName,
        Amount = bookingDto.Amount,
        Date = DateTimeOffset.UtcNow,
        IsSuccessful = true,
        MessageId = MessageId
    };

    _dbContext.Bookings.Add(booking);

    await _dbContext.SaveChangesAsync();

    var outboxMessage = new BookingOutboxMessage
    {
        Id = MessageId,
        Type = EventTypeEnum.BookingCreatedEvent.ToString(),
        Payload = JsonSerializer.Serialize(booking),
        OccurredAt = DateTimeOffset.UtcNow,
        TraceId = Activity.Current?.TraceId.ToString(),
        SpanId = Activity.Current?.SpanId.ToString(),
        TraceFlags = (byte)Activity.Current?.ActivityTraceFlags

    };

    _dbContext.BookingOutboxMessages.Add(outboxMessage);

    await _dbContext.SaveChangesAsync();

    await Transaction.CommitAsync();

    _logger.LogInformation(" Booking created: {@NewBooking}", JsonSerializer.Serialize(booking));

    return Results.Ok(booking);
})
.WithName("AddBooking");



app.Run();

