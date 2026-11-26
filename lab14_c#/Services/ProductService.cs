using lab14_c_.Common.Exceptions;
using lab14_c_.Data;
using lab14_c_.DTOs.Requests;
using lab14_c_.DTOs.Responses;
using lab14_c_.Models.Entities;
using lab14_c_.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace lab14_c_.Services
{
    public class ProductService(AppDbContext db) : IProductService
    {
        public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct) =>
            await db.Products
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .Select(p => new ProductResponse(p.Id, p.Name, p.Price))
                .ToListAsync(ct);

        public async Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct) =>
            ToResponse(await FindAsync(id, ct));

        public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct)
        {
            var product = new Product
            {
                Name = request.Name.Trim(),
                Price = request.Price
            };

            db.Products.Add(product);
            await db.SaveChangesAsync(ct);
            return ToResponse(product);
        }

        public async Task<ProductResponse> UpdatePriceAsync(int id, UpdateProductPriceRequest request, CancellationToken ct)
        {
            var product = await FindAsync(id, ct);
            product.Price = request.Price;
            await db.SaveChangesAsync(ct);
            return ToResponse(product);
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var product = await FindAsync(id, ct);
            db.Products.Remove(product); // AppDbContext lo convierte en eliminación lógica
            await db.SaveChangesAsync(ct);
        }

        public async Task<BulkOperationResponse> DeleteManyAsync(DeleteProductsRequest request, CancellationToken ct)
        {
            var ids = request.ProductIds.Distinct().ToList();
            var products = await db.Products.Where(p => ids.Contains(p.Id)).ToListAsync(ct);

            // Todo o nada: si falta alguno no se elimina ninguno.
            var missing = ids.Except(products.Select(p => p.Id)).ToList();
            if (missing.Count > 0)
                throw new NotFoundException($"No existen (o ya fueron eliminados) los productos: {string.Join(", ", missing)}.");

            db.Products.RemoveRange(products);
            await db.SaveChangesAsync(ct);
            return new BulkOperationResponse(products.Count, "Productos eliminados correctamente.");
        }

        private async Task<Product> FindAsync(int id, CancellationToken ct) =>
            await db.Products.FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException($"El producto {id} no existe.");

        private static ProductResponse ToResponse(Product p) => new(p.Id, p.Name, p.Price);
    }
}
