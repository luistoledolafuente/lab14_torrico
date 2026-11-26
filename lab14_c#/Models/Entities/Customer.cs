namespace lab14_c_.Models.Entities
{
    public class Customer : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;

        /// <summary>No está en el diagrama, pero lo pide el endpoint 6 (actualizar documento + email).</summary>
        public string? Email { get; set; }

        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
