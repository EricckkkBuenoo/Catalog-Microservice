using Common.Application.Interfaces;

namespace Catalog.Application.Products.RegisterProduct;

public sealed record RegisterProductCommand(
    string Name,
    decimal Price
) : ICommand<RegisterProductResponse>;

