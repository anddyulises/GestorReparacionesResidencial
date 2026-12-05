using GestorReparaciones.Application.Dtos;

namespace GestorReparaciones.Application.Validations;

public class ResidenteValidador : ValidadorBase<CrearResidenteDto>
{
    protected override void DefinirReglas(CrearResidenteDto m)
    {
        Requerido(m.Nombre, "Nombre"); Longitud(m.Nombre, "Nombre", 60);
        Requerido(m.Apellido, "Apellido"); Longitud(m.Apellido, "Apellido", 60);
        Requerido(m.Cedula, "Cédula"); Cedula(m.Cedula);
        Requerido(m.Telefono, "Teléfono"); Telefono(m.Telefono);
        Email(m.Email); Longitud(m.Email, "Correo", 120);
        Requerido(m.Direccion, "Dirección"); Longitud(m.Direccion, "Dirección", 200);
        Requerido(m.Unidad, "Unidad"); Longitud(m.Unidad, "Unidad", 20);
        Longitud(m.Sector, "Sector", 80);
    }
}

public class TecnicoValidador : ValidadorBase<CrearTecnicoDto>
{
    protected override void DefinirReglas(CrearTecnicoDto m)
    {
        Requerido(m.Nombre, "Nombre"); Longitud(m.Nombre, "Nombre", 60);
        Requerido(m.Apellido, "Apellido"); Longitud(m.Apellido, "Apellido", 60);
        Requerido(m.Cedula, "Cédula"); Cedula(m.Cedula);
        Requerido(m.Telefono, "Teléfono"); Telefono(m.Telefono);
        Email(m.Email); Longitud(m.Email, "Correo", 120);
        EnumValido(m.Especialidad, "Especialidad");
        if (m.TarifaPorHora.HasValue) Rango(m.TarifaPorHora.Value, "Tarifa por hora", 1, 20000);
    }
}

public class SolicitudValidador : ValidadorBase<CrearSolicitudDto>
{
    protected override void DefinirReglas(CrearSolicitudDto m)
    {
        Requerido(m.ResidenteId, "Residente");
        Requerido(m.PrioridadId, "Prioridad");
        Requerido(m.Titulo, "Título"); Longitud(m.Titulo, "Título", 5, 100);
        Requerido(m.Descripcion, "Descripción"); Longitud(m.Descripcion, "Descripción", 10, 1000);
        EnumValido(m.Categoria, "Categoría");
    }
}

public class CompletarSolicitudValidador : ValidadorBase<CompletarSolicitudDto>
{
    protected override void DefinirReglas(CompletarSolicitudDto m)
    {
        Rango(m.HorasTrabajadas, "Horas trabajadas", 0.25m, 200);
        Rango(m.CostoMateriales, "Costo de materiales", 0, 1_000_000);
        Longitud(m.Observaciones, "Observaciones", 500);
    }
}
