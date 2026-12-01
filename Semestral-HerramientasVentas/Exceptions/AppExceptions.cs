namespace HerramientasVentas.Exceptions;

/// <summary>El recurso solicitado no existe (HTTP 404).</summary>
public class NoEncontradoException : Exception
{
    public NoEncontradoException(string mensaje) : base(mensaje) { }
}

/// <summary>Regla de negocio incumplida, ej. duplicado (HTTP 409).</summary>
public class ConflictoException : Exception
{
    public ConflictoException(string mensaje) : base(mensaje) { }
}

/// <summary>Datos de entrada inválidos (HTTP 400).</summary>
public class ValidacionException : Exception
{
    public ValidacionException(string mensaje) : base(mensaje) { }
}
