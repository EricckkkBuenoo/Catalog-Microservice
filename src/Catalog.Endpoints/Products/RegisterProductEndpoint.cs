using FastEndpoints;
using Catalog.Application.Products.RegisterProduct;

namespace Catalog.Endpoints.Products;

public class RegisterProductEndpoint : Endpoint<RegisterProductCommand,RegisterProductResponse>
{
    public override void Configure()
    {
        base.Configure();
    }
}