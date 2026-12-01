using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Catalog.Domain.Products;

namespace Catalog.Infrastructure.Context.Converters;

public class ProductIdConverter()
    : ValueConverter<ProductId, Guid>(id => id.Value, value =>  ProductId.Create(value));
