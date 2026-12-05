using System.Text.RegularExpressions;

namespace GestorReparaciones.Application.Validations;

/// <summary>
/// Clase abstracta para validar los DTOs de entrada campo por campo.
/// Las derivadas implementan DefinirReglas(); las reglas reutilizables usan sobrecarga.
/// </summary>
public abstract class ValidadorBase<T>
{
    private readonly List<string> _errores = new();

    public IReadOnlyList<string> Validar(T modelo)
    {
        _errores.Clear();
        if (modelo is null)
        {
            _errores.Add("No se recibieron datos.");
            return _errores.ToList();
        }
        DefinirReglas(modelo);
        return _errores.ToList();
    }

    /// <summary>Método abstracto con las reglas propias de cada DTO.</summary>
    protected abstract void DefinirReglas(T modelo);

    protected void Requerido(string? valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor)) _errores.Add($"El campo {campo} es obligatorio.");
    }

    // Sobrecarga: Requerido para identificadores numéricos.
    protected void Requerido(int valor, string campo)
    {
        if (valor <= 0) _errores.Add($"Debe seleccionar un valor válido para {campo}.");
    }

    // Sobrecarga: solo longitud máxima...
    protected void Longitud(string? valor, string campo, int maximo)
    {
        if (valor is not null && valor.Trim().Length > maximo)
            _errores.Add($"{campo} no puede superar {maximo} caracteres.");
    }

    // ...o rango mínimo-máximo.
    protected void Longitud(string? valor, string campo, int minimo, int maximo)
    {
        var largo = valor?.Trim().Length ?? 0;
        if (largo < minimo || largo > maximo)
            _errores.Add($"{campo} debe tener entre {minimo} y {maximo} caracteres.");
    }

    protected void Rango(decimal valor, string campo, decimal minimo, decimal maximo)
    {
        if (valor < minimo || valor > maximo)
            _errores.Add($"{campo} debe estar entre {minimo} y {maximo}.");
    }

    protected void Formato(string? valor, string campo, string patron, string ejemplo)
    {
        if (!string.IsNullOrWhiteSpace(valor) && !Regex.IsMatch(valor.Trim(), patron))
            _errores.Add($"{campo} no tiene un formato válido (ej.: {ejemplo}).");
    }

    protected void Cedula(string? valor) => Formato(valor, "Cédula", @"^\d{3}-?\d{7}-?\d$", "001-1234567-8");
    protected void Telefono(string? valor) => Formato(valor, "Teléfono", @"^\+?[\d\s\-()]{10,15}$", "809-555-1234");
    protected void Email(string? valor) => Formato(valor, "Correo", @"^[^@\s]+@[^@\s]+\.[^@\s]+$", "nombre@correo.com");

    protected void EnumValido<TEnum>(TEnum valor, string campo) where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(valor)) _errores.Add($"El valor de {campo} no es válido.");
    }
}
