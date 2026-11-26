using System.ComponentModel.DataAnnotations;

namespace lab14_c_.DTOs.Requests
{
    /// <summary>1. Insertar Product</summary>
    public class CreateProductRequest
    {
        [Required, StringLength(45, MinimumLength = 1)]
        public string Name { get; init; } = string.Empty;

        [Range(0.01, 999_999_999)]
        public decimal Price { get; init; }
    }

    /// <summary>7. Actualizar precio al producto (el Id va en la ruta)</summary>
    public class UpdateProductPriceRequest
    {
        [Range(0.01, 999_999_999)]
        public decimal Price { get; init; }
    }

    /// <summary>9. Eliminar lista de productos</summary>
    public class DeleteProductsRequest
    {
        [Required, MinLength(1, ErrorMessage = "Debe enviar al menos un Id de producto.")]
        public List<int> ProductIds { get; init; } = [];
    }
}
