
var b = WebApplication.CreateBuilder(args);
var app = b.Build();
app.MapGet("/api/ledger", () => new[] { new { PaymentId="1", Status="Recorded" } });
app.Run();
