using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Catalog.Domain.Promotions;

namespace Catalog.Infrastructure.Context.Converters;

public class PromotionIdConverter()
    : ValueConverter<PromotionId, Guid>(id => id.Value, value => PromotionId.Create(value));
