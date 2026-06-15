namespace GestionEstudiantes.Validators
{
    public static class RegexPatterns
    {
        // Solo letras, espacios, tildes y ñ (2 a 50 caracteres)
        public const string SoloLetras = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]{2,50}$";

        // Correo electrónico
        public const string Email = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

        // Teléfono: +56912345678 o 912345678
        public const string Telefono = @"^(\+569\d{8}|9\d{8})$";

        // RUT chileno: 12345678-9
        public const string Rut = @"^\d{7,8}-[\dkK]$";

        // Código postal: 5 dígitos
        public const string CodigoPostal = @"^\d{5}$";
    }
}