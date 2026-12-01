using Common.Application.Interfaces;
using Common.Domain;

namespace Catalog.Application.Promotions.ActivatePromotion;

public record ActivatePromotionCommand(
    Guid PromotionId
): ICommand<Unit>;