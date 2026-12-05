using GestorReparaciones.Domain.Enums;

namespace GestorReparaciones.Application.Dtos;

public record TecnicoDto(
    int Id, string Nombre, string Apellido, string NombreCompleto, string Cedula,
    string Telefono, string? Email, Especialidad Especialidad, decimal TarifaPorHora,
    bool Disponible, bool Activo, int TrabajosActivos);

public class CrearTecnicoDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Email { get; set; }
    public Especialidad Especialidad { get; set; }
    public decimal? TarifaPorHora { get; set; } // Si no se indica se usa la tarifa por defecto
}

public class ActualizarTecnicoDto : CrearTecnicoDto
{
    public bool Disponible { get; set; } = true;
}

public record CotizacionDto(
    int TecnicoId, string Tecnico, decimal Horas, decimal Materiales,
    decimal SoloManoObra, decimal ManoObraYMateriales, string? Prioridad, decimal? TotalConRecargo);
