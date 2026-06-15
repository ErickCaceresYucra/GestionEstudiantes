namespace GestionEstudiantes.Exceptions
{
    public class ValidationException : Exception
    {
        public ValidationException(string message)
            : base($"Error de validación: {message}") { }
    }
}