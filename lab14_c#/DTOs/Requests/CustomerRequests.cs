using System.ComponentModel.DataAnnotations;

namespace lab14_c_.DTOs.Requests
{
    /// <summary>3. Insertar Customer</summary>
    public class CreateCustomerRequest
    {
        [Required, StringLength(45, MinimumLength = 1)]
        public string FirstName { get; init; } = string.Empty;

        [Required, StringLength(45, MinimumLength = 1)]
        public string LastName { get; init; } = string.Empty;

        [Required, StringLength(45, MinimumLength = 1)]
        public string DocumentNumber { get; init; } = string.Empty;
    }

    /// <summary>6. Actualizar número de documento del cliente (el Id va en la ruta)</summary>
    public class UpdateCustomerDocumentRequest
    {
        [Required, StringLength(45, MinimumLength = 1)]
        public string DocumentNumber { get; init; } = string.Empty;

        [EmailAddress, StringLength(100)]
        public string? Email { get; init; }
    }
}
