using System.ComponentModel.DataAnnotations;

namespace lab14_c_.DTOs.Requests
{
    /// <summary>5. Insertar Invoice</summary>
    public class CreateInvoiceRequest
    {
        [Range(1, int.MaxValue)]
        public int CustomerId { get; init; }

        [Required]
        public DateTime Date { get; init; }

        [Required, StringLength(45, MinimumLength = 1)]
        public string InvoiceNumber { get; init; } = string.Empty;

        [Range(0, 999_999_999)]
        public decimal Total { get; init; }
    }

    /// <summary>Una factura dentro de la lista del endpoint 8 (el cliente va en la ruta).</summary>
    public class InvoiceItemRequest
    {
        [Required]
        public DateTime Date { get; init; }

        [Required, StringLength(45, MinimumLength = 1)]
        public string InvoiceNumber { get; init; } = string.Empty;

        [Range(0, 999_999_999)]
        public decimal Total { get; init; }
    }

    /// <summary>8. Insertar lista de facturas por cliente</summary>
    public class CreateCustomerInvoicesRequest
    {
        [Required, MinLength(1, ErrorMessage = "Debe enviar al menos una factura.")]
        public List<InvoiceItemRequest> Invoices { get; init; } = [];
    }

    /// <summary>Una línea de detalle. El precio se toma del producto, el subtotal se calcula.</summary>
    public class DetailItemRequest
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; init; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int Amount { get; init; }
    }

    /// <summary>10. Insertar detalle de factura</summary>
    public class CreateInvoiceDetailsRequest
    {
        [Required, MinLength(1, ErrorMessage = "Debe enviar al menos un detalle.")]
        public List<DetailItemRequest> Details { get; init; } = [];
    }
}
