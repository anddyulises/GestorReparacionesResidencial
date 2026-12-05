namespace GestorReparaciones.Application.Dtos;

public record PrioridadDto(int Id, string Nombre, int Nivel, decimal RecargoPorcentaje, int TiempoRespuestaHoras);

public record ConteoDto(string Clave, int Cantidad);

public record ResumenDto(
    int TotalSolicitudes, int Abiertas, int Vencidas, int Completadas,
    decimal CostoTotalReparaciones, decimal CostoPromedio,
    IReadOnlyList<ConteoDto> PorEstado, IReadOnlyList<ConteoDto> PorPrioridad, IReadOnlyList<ConteoDto> PorCategoria,
    int TecnicosDisponibles, int Residentes);
