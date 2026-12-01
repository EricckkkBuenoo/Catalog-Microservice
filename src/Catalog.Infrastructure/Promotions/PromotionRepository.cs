using Microsoft.EntityFrameworkCore;
using Catalog.Application.Promotions.Interfaces;
using Catalog.Domain.Promotions;
using Catalog.Infrastructure.Context;

namespace Catalog.Infrastructure.Promotions;

public class PromotionRepository(CatalogDbContext dbContext) : IPromotionRepository
{
    private readonly CatalogDbContext _dbContext = dbContext;

    public async Task<Promotion?> GetPromotionById(
        PromotionId promotionId,
        CancellationToken cancellationToken
    ) =>
        await _dbContext.Promotions.FirstOrDefaultAsync(
            promotion => promotion.Id == promotionId,
            cancellationToken
        );
}
