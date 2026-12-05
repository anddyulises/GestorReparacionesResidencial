namespace GestorReparaciones.Application.Dtos;

public record ResidenteDto(
    int Id, string Nombre, string Apellido, string NombreCompleto, string Cedula,
    string Telefono, string? Email, string Direccion, string Unidad, string? Sector,
    bool Activo, int TotalSolicitudes);

public class CrearResidenteDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Direccion { get; set; } = string.Empty;
    public string Unidad { get; set; } = string.Empty;
    public string? Sector { get; set; }
}

public class ActualizarResidenteDto : CrearResidenteDto { }
