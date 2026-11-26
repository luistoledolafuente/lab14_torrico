using lab14_c_.Common.Exceptions;
using lab14_c_.Data;
using lab14_c_.DTOs.Requests;
using lab14_c_.DTOs.Responses;
using lab14_c_.Models.Entities;
using lab14_c_.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace lab14_c_.Services
{
    public class InvoiceService(AppDbContext db) : IInvoiceService
    {
        public async Task<IReadOnlyList<InvoiceResponse>> GetAllAsync(CancellationToken ct) =>
            await ProjectInvoices(ActiveInvoicesWithDetails()).ToListAsync(ct);

        public async Task<InvoiceResponse> GetByIdAsync(int id, CancellationToken ct) =>
            await ProjectInvoices(ActiveInvoicesWithDetails().Where(i => i.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException($"La factura {id} no existe.");

        public async Task<IReadOnlyList<InvoiceResponse>> GetByCustomerAsync(int customerId, CancellationToken ct)
        {
            await EnsureCustomerExistsAsync(customerId, ct);
            return await ProjectInvoices(ActiveInvoicesWithDetails().Where(i => i.CustomerId == customerId)).ToListAsync(ct);
        }

        public async Task<InvoiceResponse> CreateAsync(CreateInvoiceRequest request, CancellationToken ct)
        {
            await EnsureCustomerExistsAsync(request.CustomerId, ct);

            var number = request.InvoiceNumber.Trim();
            await EnsureInvoiceNumbersAreFreeAsync([number], ct);

            var invoice = new Invoice
            {
                CustomerId = request.CustomerId,
                Date = request.Date,
                InvoiceNumber = number,
                Total = request.Total
            };

            db.Invoices.Add(invoice);
            await db.SaveChangesAsync(ct);
            return ToResponse(invoice);
        }

        public async Task<IReadOnlyList<InvoiceResponse>> CreateForCustomerAsync(
            int customerId, CreateCustomerInvoicesRequest request, CancellationToken ct)
        {
            await EnsureCustomerExistsAsync(customerId, ct);

            var numbers = request.Invoices.Select(i => i.InvoiceNumber.Trim()).ToList();

            var repeatedInRequest = numbers.GroupBy(n => n).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            if (repeatedInRequest.Count > 0)
                throw new BusinessException($"Números de factura repetidos en la solicitud: {string.Join(", ", repeatedInRequest)}.");

            await EnsureInvoiceNumbersAreFreeAsync(numbers, ct);

            var invoices = request.Invoices.Select(i => new Invoice
            {
                CustomerId = customerId,
                Date = i.Date,
                InvoiceNumber = i.InvoiceNumber.Trim(),
                Total = i.Total
            }).ToList();

            // Un solo SaveChanges = una sola transacción: se insertan todas o ninguna.
            db.Invoices.AddRange(invoices);
            await db.SaveChangesAsync(ct);

            return invoices.Select(ToResponse).ToList();
        }

        public async Task<InvoiceResponse> AddDetailsAsync(int invoiceId, CreateInvoiceDetailsRequest request, CancellationToken ct)
        {
            var invoice = await db.Invoices.FirstOrDefaultAsync(i => i.Id == invoiceId, ct)
                ?? throw new NotFoundException($"La factura {invoiceId} no existe.");

            var productIds = request.Details.Select(d => d.ProductId).Distinct().ToList();
            var products = await db.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, ct);

            var missing = productIds.Where(id => !products.ContainsKey(id)).ToList();
            if (missing.Count > 0)
                throw new NotFoundException($"No existen (o fueron eliminados) los productos: {string.Join(", ", missing)}.");

            // El precio se toma del producto (no del cliente) y el subtotal se calcula en el servidor.
            var newDetails = request.Details.Select(d =>
            {
                var price = products[d.ProductId].Price;
                return new Detail
                {
                    InvoiceId = invoice.Id,
                    ProductId = d.ProductId,
                    Amount = d.Amount,
                    Price = price,
                    SubTotal = price * d.Amount
                };
            }).ToList();

            db.Details.AddRange(newDetails);

            // El total de la factura = suma de todos sus detalles activos.
            var existingSubTotal = await db.Details
                .Where(d => d.InvoiceId == invoice.Id)
                .SumAsync(d => (decimal?)d.SubTotal, ct) ?? 0m;

            invoice.Total = existingSubTotal + newDetails.Sum(d => d.SubTotal);

            await db.SaveChangesAsync(ct);
            return await GetByIdAsync(invoice.Id, ct);
        }

        // ---------- helpers ----------

        /// <summary>
        /// Se ignoran los filtros globales para que los detalles de un producto eliminado
        /// sigan apareciendo en facturas antiguas; el filtro de activos se aplica a mano.
        /// </summary>
        private IQueryable<Invoice> ActiveInvoicesWithDetails() =>
            db.Invoices
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(i => i.IsActive)
                .OrderBy(i => i.Id);

        private static IQueryable<InvoiceResponse> ProjectInvoices(IQueryable<Invoice> query) =>
            query.Select(i => new InvoiceResponse(
                i.Id,
                i.CustomerId,
                i.Date,
                i.InvoiceNumber,
                i.Total,
                i.Details
                    .Where(d => d.IsActive)
                    .OrderBy(d => d.Id)
                    .Select(d => new DetailResponse(d.Id, d.ProductId, d.Product.Name, d.Amount, d.Price, d.SubTotal))
                    .ToList()));

        private async Task EnsureCustomerExistsAsync(int customerId, CancellationToken ct)
        {
            if (!await db.Customers.AnyAsync(c => c.Id == customerId, ct))
                throw new NotFoundException($"El cliente {customerId} no existe.");
        }

        private async Task EnsureInvoiceNumbersAreFreeAsync(IReadOnlyCollection<string> numbers, CancellationToken ct)
        {
            var taken = await db.Invoices
                .Where(i => numbers.Contains(i.InvoiceNumber))
                .Select(i => i.InvoiceNumber)
                .ToListAsync(ct);

            if (taken.Count > 0)
                throw new BusinessException($"Ya existen facturas con los números: {string.Join(", ", taken)}.");
        }

        private static InvoiceResponse ToResponse(Invoice i) =>
            new(i.Id, i.CustomerId, i.Date, i.InvoiceNumber, i.Total, []);
    }
}
