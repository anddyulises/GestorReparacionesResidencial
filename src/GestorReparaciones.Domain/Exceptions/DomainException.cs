namespace GestorReparaciones.Domain.Exceptions;

/// <summary>Se lanza cuando una operación viola una regla de negocio.</summary>
public class DomainException : Exception
{
    public DomainException(string mensaje) : base(mensaje) { }
    public DomainException(string mensaje, Exception interna) : base(mensaje, interna) { }
}
