namespace lab14_c_.Common.Exceptions
{
    /// <summary>El recurso no existe (o fue eliminado lógicamente). → 404</summary>
    public class NotFoundException(string message) : Exception(message);

    /// <summary>Se violó una regla de negocio (duplicados, datos inconsistentes). → 409</summary>
    public class BusinessException(string message) : Exception(message);
}
