using System.Text.RegularExpressions;
using GestorReparaciones.Domain.Exceptions;

namespace GestorReparaciones.Domain.Core;

/// <summary>
/// Clase abstracta para las personas del sistema (Residente y Técnico).
/// Agrupa los datos de contacto comunes y declara el método abstracto ObtenerRol().
/// </summary>
public abstract class Persona : EntidadBase
{
    public string Nombre { get; protected set; } = string.Empty;
    public string Apellido { get; protected set; } = string.Empty;
    public string Cedula { get; protected set; } = string.Empty;
    public string Telefono { get; protected set; } = string.Empty;
    public string? Email { get; protected set; }

    public string NombreCompleto => $"{Nombre} {Apellido}";

    protected Persona() { }

    protected Persona(string nombre, string apellido, string cedula, string telefono)
    {
        Nombre = nombre?.Trim() ?? string.Empty;
        Apellido = apellido?.Trim() ?? string.Empty;
        Cedula = cedula?.Trim() ?? string.Empty;
        Telefono = telefono?.Trim() ?? string.Empty;
    }

    // Sobrecarga: mismo constructor pero con correo electrónico.
    protected Persona(string nombre, string apellido, string cedula, string telefono, string? email)
        : this(nombre, apellido, cedula, telefono)
    {
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
    }

    /// <summary>Cada tipo de persona indica su rol dentro del sistema.</summary>
    public abstract string ObtenerRol();

    // Sobrecarga de métodos: actualizar solo el teléfono...
    public void ActualizarContacto(string telefono)
    {
        Telefono = telefono.Trim();
        MarcarModificado();
        Validar();
    }

    // ...o teléfono y correo a la vez.
    public void ActualizarContacto(string telefono, string? email)
    {
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        ActualizarContacto(telefono);
    }

    public void ActualizarNombre(string nombre, string apellido)
    {
        Nombre = nombre.Trim();
        Apellido = apellido.Trim();
        MarcarModificado();
        Validar();
    }

    /// <summary>Validaciones comunes a toda persona; las derivadas las extienden con base.Validar().</summary>
    public override void Validar()
    {
        if (string.IsNullOrWhiteSpace(Nombre)) throw new DomainException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(Apellido)) throw new DomainException("El apellido es obligatorio.");
        if (!Regex.IsMatch(Cedula, @"^\d{3}-?\d{7}-?\d$"))
            throw new DomainException("La cédula debe tener el formato 000-0000000-0.");
        if (!Regex.IsMatch(Telefono, @"^\+?[\d\s\-()]{10,15}$"))
            throw new DomainException("El teléfono no es válido.");
        if (Email is not null && !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new DomainException("El correo electrónico no es válido.");
    }
}
