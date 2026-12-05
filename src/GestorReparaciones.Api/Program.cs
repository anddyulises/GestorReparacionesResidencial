using System.Text.Json.Serialization;
using GestorReparaciones.Api.Middleware;
using GestorReparaciones.Application.Contract;
using GestorReparaciones.Application.Service;
using GestorReparaciones.Infrastructure;
using GestorReparaciones.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new() { Title = "Gestor de Solicitudes de Reparación Residencial", Version = "v1" }));

// CORS: el frontend corre en otro proceso/contenedor (arquitectura distribuida).
var origenes = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? new[] { "http://localhost:5173" };
builder.Services.AddCors(o => o.AddPolicy("Frontend", p => p.WithOrigins(origenes).AllowAnyHeader().AllowAnyMethod()));

// Capa de infraestructura (EF Core + SQL Server + repositorios)
builder.Services.AddInfraestructura(builder.Configuration);

// Capa de aplicación (servicios)
builder.Services.AddScoped<IResidenteService, ResidenteService>();
builder.Services.AddScoped<ITecnicoService, TecnicoService>();
builder.Services.AddScoped<ISolicitudService, SolicitudService>();
builder.Services.AddScoped<IPrioridadService, PrioridadService>();
builder.Services.AddScoped<IReporteService, ReporteService>();

var app = builder.Build();

app.UseMiddleware<ManejoErroresMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("Frontend");
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { estado = "ok", hora = DateTime.UtcNow }));

await DbInicializador.InicializarAsync(app.Services);

app.Run();
