using lab14_c_.DTOs.Requests;
using lab14_c_.DTOs.Responses;
using lab14_c_.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace lab14_c_.Controllers.Api
{
    [ApiController]
    [Route("api/customers")]
    [Produces("application/json")]
    public class CustomersController(ICustomerService customerService, IInvoiceService invoiceService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CustomerResponse>>> GetAll(CancellationToken ct) =>
            Ok(await customerService.GetAllAsync(ct));

        [HttpGet("{id:int}")]
        [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerResponse>> GetById(int id, CancellationToken ct) =>
            Ok(await customerService.GetByIdAsync(id, ct));

        /// <summary>3. Insertar Customer</summary>
        [HttpPost]
        [ProducesResponseType<CustomerResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CustomerResponse>> Create(CreateCustomerRequest request, CancellationToken ct)
        {
            var customer = await customerService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
        }

        /// <summary>4. Eliminar Customer (eliminación lógica)</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await customerService.DeleteAsync(id, ct);
            return NoContent();
        }

        /// <summary>6. Actualizar número de documento (y email) del cliente</summary>
        [HttpPatch("{id:int}/document")]
        [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CustomerResponse>> UpdateDocument(int id, UpdateCustomerDocumentRequest request, CancellationToken ct) =>
            Ok(await customerService.UpdateDocumentAsync(id, request, ct));

        [HttpGet("{id:int}/invoices")]
        public async Task<ActionResult<IReadOnlyList<InvoiceResponse>>> GetInvoices(int id, CancellationToken ct) =>
            Ok(await invoiceService.GetByCustomerAsync(id, ct));

        /// <summary>8. Insertar lista de facturas por cliente</summary>
        [HttpPost("{id:int}/invoices")]
        [ProducesResponseType<IReadOnlyList<InvoiceResponse>>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<IReadOnlyList<InvoiceResponse>>> CreateInvoices(
            int id, CreateCustomerInvoicesRequest request, CancellationToken ct)
        {
            var invoices = await invoiceService.CreateForCustomerAsync(id, request, ct);
            return CreatedAtAction(nameof(GetInvoices), new { id }, invoices);
        }
    }
}
