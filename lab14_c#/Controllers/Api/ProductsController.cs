using lab14_c_.DTOs.Requests;
using lab14_c_.DTOs.Responses;
using lab14_c_.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace lab14_c_.Controllers.Api
{
    [ApiController]
    [Route("api/products")]
    [Produces("application/json")]
    public class ProductsController(IProductService productService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll(CancellationToken ct) =>
            Ok(await productService.GetAllAsync(ct));

        [HttpGet("{id:int}")]
        [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductResponse>> GetById(int id, CancellationToken ct) =>
            Ok(await productService.GetByIdAsync(id, ct));

        /// <summary>1. Insertar Product</summary>
        [HttpPost]
        [ProducesResponseType<ProductResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductResponse>> Create(CreateProductRequest request, CancellationToken ct)
        {
            var product = await productService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        /// <summary>2. Eliminar Product (eliminación lógica)</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await productService.DeleteAsync(id, ct);
            return NoContent();
        }

        /// <summary>7. Actualizar precio al producto</summary>
        [HttpPatch("{id:int}/price")]
        [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductResponse>> UpdatePrice(int id, UpdateProductPriceRequest request, CancellationToken ct) =>
            Ok(await productService.UpdatePriceAsync(id, request, ct));

        /// <summary>9. Eliminar lista de productos (eliminación lógica, todo o nada)</summary>
        [HttpPost("bulk-delete")]
        [ProducesResponseType<BulkOperationResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BulkOperationResponse>> DeleteMany(DeleteProductsRequest request, CancellationToken ct) =>
            Ok(await productService.DeleteManyAsync(request, ct));
    }
}
