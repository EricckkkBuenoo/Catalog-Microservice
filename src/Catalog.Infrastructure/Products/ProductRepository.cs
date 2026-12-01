using Microsoft.EntityFrameworkCore;
using Catalog.Application.Products.Interfaces;
using Catalog.Domain.Products;
using Catalog.Infrastructure.Context;

namespace Catalog.Infrastructure.Products;

public class ProductRepository(CatalogDbContext dbContext) : IProductRepository
{
    private readonly CatalogDbContext _dbContext = dbContext;

    public void Create(Product product) => _dbContext.Products.Add(product);

    public async Task<Product?> GetProductById(ProductId id, CancellationToken cancellationToken) =>
        await _dbContext.Products.FirstOrDefaultAsync(
            product => product.Id == id,
            cancellationToken
        );
}
