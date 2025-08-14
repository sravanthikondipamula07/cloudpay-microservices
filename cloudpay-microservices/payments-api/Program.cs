
var b = WebApplication.CreateBuilder(args);
var app = b.Build();
app.MapPost("/api/payments", (Payment p) => Results.Accepted("/api/payments/1", p));
app.Run();
public record Payment(string Id, decimal Amount, string Currency);
