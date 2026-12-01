using System.Runtime.CompilerServices;
using Catalog.Domain.Promotions;

namespace Catalog.Application.Promotions.Interfaces;

public interface IPromotionRepository
{
    public Task<Promotion?> GetPromotionById(PromotionId promotionId, CancellationToken cancellationToken);
}