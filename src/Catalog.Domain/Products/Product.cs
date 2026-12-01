using Common.Domain;
using Catalog.Domain.Promotions;
using Catalog.Domain.Errors;
using Common.Domain.Extensions;
using Catalog.Domain.Products.Events;
using Common.Domain.ValueObjects;

namespace Catalog.Domain.Products;

public class Product : AggregateRoot<ProductId>
{
    public string Name { get; private set; } = string.Empty;
    public Price Price { get; private set; }
    public PromotionId? PromotionId { get; private set; }


    private Product(ProductId id, string name, Price price) : base(id)
    {
        Name = name;
        Price = price;
    }

    public static Result<Product> Create(string name, Price price) =>
     Result.Create((Name: name, Price: price))
             .Ensure(
                properties => !string.IsNullOrWhiteSpace(properties.Name),
                ProductErrors.ProductNameIsRequired)
             .Map(product =>
             {
                 var newProduct = new Product(ProductId.New(), product.Name, product.Price);
                 newProduct.Raise(new ProductCreatedDomainEvent(newProduct.Id));
                 return newProduct;
             });

    public Result<Unit> AssignPromotion(Promotion newPromotion) =>
        Result.Success
        .Ensure(_ => PromotionId == null, ProductErrors.ProductAlreadyHasAnActivePromotion)
        .Ensure(_ => newPromotion.Active, PromotionErrors.InvalidPromotion)
        .Tap(_ => PromotionId = newPromotion.Id);

    public Result<Unit> RemovePromotion() =>
    Result.Success
        .Ensure(_ => PromotionId != null, ProductErrors.ProductDoesNotHavePromotion)
        .Tap(_ => PromotionId = null);

}


public readonly record struct ProductId(Guid Value)
{
    public static ProductId New() => new(Guid.CreateVersion7());
    public static ProductId Create(Guid value) => new(value);
}

