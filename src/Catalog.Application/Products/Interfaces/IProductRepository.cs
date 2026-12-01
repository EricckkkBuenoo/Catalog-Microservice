using Common.Domain;
using Catalog.Domain.Products;

namespace Catalog.Application.Products.Interfaces;

public interface IProductRepository
{
    public Task<Product?> GetProductById(ProductId id, CancellationToken cancellationToken);
    public void Create(Product product);
}