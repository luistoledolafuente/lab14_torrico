using lab14_c_.DTOs.Requests;
using lab14_c_.DTOs.Responses;
using lab14_c_.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace lab14_c_.Controllers.Api
{
    [ApiController]
    [Route("api/invoices")]
    [Produces("application/json")]
    public class InvoicesController(IInvoiceService invoiceService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<InvoiceResponse>>> GetAll(CancellationToken ct) =>
            Ok(await invoiceService.GetAllAsync(ct));

        [HttpGet("{id:int}")]
        [ProducesResponseType<InvoiceResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceResponse>> GetById(int id, CancellationToken ct) =>
            Ok(await invoiceService.GetByIdAsync(id, ct));

        /// <summary>5. Insertar Invoice</summary>
        [HttpPost]
        [ProducesResponseType<InvoiceResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<InvoiceResponse>> Create(CreateInvoiceRequest request, CancellationToken ct)
        {
            var invoice = await invoiceService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
        }

        /// <summary>10. Insertar detalle de factura (recalcula el Total)</summary>
        [HttpPost("{id:int}/details")]
        [ProducesResponseType<InvoiceResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceResponse>> AddDetails(int id, CreateInvoiceDetailsRequest request, CancellationToken ct)
        {
            var invoice = await invoiceService.AddDetailsAsync(id, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
        }
    }
}
