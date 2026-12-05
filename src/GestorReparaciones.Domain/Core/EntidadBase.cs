namespace GestorReparaciones.Domain.Core;

/// <summary>
/// Clase abstracta raíz de todas las entidades del sistema.
/// Define la identidad y la auditoría común, y obliga a las clases
/// derivadas a implementar sus propias reglas de validación y su resumen.
/// </summary>
public abstract class EntidadBase
{
    public int Id { get; protected set; }
    public DateTime FechaCreacion { get; protected set; }
    public DateTime? FechaModificacion { get; protected set; }
    public bool Activo { get; protected set; } = true;

    // Constructor protegido: solo las clases derivadas pueden invocarlo.
    protected EntidadBase()
    {
        FechaCreacion = DateTime.UtcNow;
    }

    // Sobrecarga de constructor: permite crear la entidad con un Id conocido (semillas/pruebas).
    protected EntidadBase(int id) : this()
    {
        Id = id;
    }

    /// <summary>Método abstracto: cada entidad describe su propio resumen.</summary>
    public abstract string ObtenerResumen();

    /// <summary>Método abstracto: cada entidad define sus reglas de negocio.</summary>
    public abstract void Validar();

    protected void MarcarModificado() => FechaModificacion = DateTime.UtcNow;

    /// <summary>Método virtual: borrado lógico que las derivadas pueden especializar.</summary>
    public virtual void Desactivar()
    {
        Activo = false;
        MarcarModificado();
    }

    public override string ToString() => ObtenerResumen();
}
