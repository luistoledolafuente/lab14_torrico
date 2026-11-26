using lab14_c_.DTOs.Requests;
using lab14_c_.DTOs.Responses;

namespace lab14_c_.Services.Interfaces
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct);
        Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct);
        Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct);
        Task<ProductResponse> UpdatePriceAsync(int id, UpdateProductPriceRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
        Task<BulkOperationResponse> DeleteManyAsync(DeleteProductsRequest request, CancellationToken ct);
    }

    public interface ICustomerService
    {
        Task<IReadOnlyList<CustomerResponse>> GetAllAsync(CancellationToken ct);
        Task<CustomerResponse> GetByIdAsync(int id, CancellationToken ct);
        Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct);
        Task<CustomerResponse> UpdateDocumentAsync(int id, UpdateCustomerDocumentRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }

    public interface IInvoiceService
    {
        Task<IReadOnlyList<InvoiceResponse>> GetAllAsync(CancellationToken ct);
        Task<InvoiceResponse> GetByIdAsync(int id, CancellationToken ct);
        Task<IReadOnlyList<InvoiceResponse>> GetByCustomerAsync(int customerId, CancellationToken ct);
        Task<InvoiceResponse> CreateAsync(CreateInvoiceRequest request, CancellationToken ct);
        Task<IReadOnlyList<InvoiceResponse>> CreateForCustomerAsync(int customerId, CreateCustomerInvoicesRequest request, CancellationToken ct);
        Task<InvoiceResponse> AddDetailsAsync(int invoiceId, CreateInvoiceDetailsRequest request, CancellationToken ct);
    }
}
