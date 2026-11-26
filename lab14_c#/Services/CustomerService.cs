using lab14_c_.Common.Exceptions;
using lab14_c_.Data;
using lab14_c_.DTOs.Requests;
using lab14_c_.DTOs.Responses;
using lab14_c_.Models.Entities;
using lab14_c_.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace lab14_c_.Services
{
    public class CustomerService(AppDbContext db) : ICustomerService
    {
        public async Task<IReadOnlyList<CustomerResponse>> GetAllAsync(CancellationToken ct) =>
            await db.Customers
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .Select(c => new CustomerResponse(c.Id, c.FirstName, c.LastName, c.DocumentNumber, c.Email))
                .ToListAsync(ct);

        public async Task<CustomerResponse> GetByIdAsync(int id, CancellationToken ct) =>
            ToResponse(await FindAsync(id, ct));

        public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct)
        {
            var document = request.DocumentNumber.Trim();
            await EnsureDocumentIsFreeAsync(document, excludeId: null, ct);

            var customer = new Customer
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                DocumentNumber = document
            };

            db.Customers.Add(customer);
            await db.SaveChangesAsync(ct);
            return ToResponse(customer);
        }

        public async Task<CustomerResponse> UpdateDocumentAsync(int id, UpdateCustomerDocumentRequest request, CancellationToken ct)
        {
            var customer = await FindAsync(id, ct);
            var document = request.DocumentNumber.Trim();
            await EnsureDocumentIsFreeAsync(document, excludeId: id, ct);

            customer.DocumentNumber = document;
            customer.Email = string.IsNullOrWhiteSpace(request.Email) ? customer.Email : request.Email.Trim();

            await db.SaveChangesAsync(ct);
            return ToResponse(customer);
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var customer = await FindAsync(id, ct);
            db.Customers.Remove(customer); // AppDbContext lo convierte en eliminación lógica
            await db.SaveChangesAsync(ct);
        }

        private async Task EnsureDocumentIsFreeAsync(string documentNumber, int? excludeId, CancellationToken ct)
        {
            var exists = await db.Customers.AnyAsync(
                c => c.DocumentNumber == documentNumber && (excludeId == null || c.Id != excludeId), ct);

            if (exists)
                throw new BusinessException($"Ya existe un cliente con el documento {documentNumber}.");
        }

        private async Task<Customer> FindAsync(int id, CancellationToken ct) =>
            await db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException($"El cliente {id} no existe.");

        private static CustomerResponse ToResponse(Customer c) =>
            new(c.Id, c.FirstName, c.LastName, c.DocumentNumber, c.Email);
    }
}
