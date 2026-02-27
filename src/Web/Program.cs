var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { service = "Sinistros.Web", status = "running" }));
app.MapHealthChecks("/health");

app.Run();

public partial class Program;
