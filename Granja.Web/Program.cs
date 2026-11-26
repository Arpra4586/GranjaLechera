using System.Text.Json.Serialization;
using Granja.Infrastructure;
using Granja.Infrastructure.Data;
using Granja.Services;
using Granja.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ---------- Inyección de dependencias (raíz de composición) ----------
builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration); // EF Core, repositorios, UnitOfWork, IClock
builder.Services.AddServices();                            // casos de uso + AutoMapper

// Manejo global de errores con ProblemDetails
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

await app.Services.InicializarBaseDeDatosAsync();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapControllers();

app.Run();

public partial class Program { }
