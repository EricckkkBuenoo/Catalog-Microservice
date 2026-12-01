using Common.Application.Interfaces;
using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Catalog.Application.Promotions.Interfaces;
using Catalog.Domain.Errors;
using Catalog.Domain.Promotions;

namespace Catalog.Application.Promotions.DeactivatePromotion;

public class DeactivatePromotionCommandHandler(IPromotionRepository promotionRepository, [FromKeyedServices("catalog")]IUnitOfWork unitOfWork) : ICommandHandler<DeactivatePromotionCommand, Unit>
{
    private readonly IPromotionRepository _promotionRepository = promotionRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    public async Task<Result<Unit>> Handle(DeactivatePromotionCommand command, CancellationToken cancellationToken)
    {
        var promotionId = PromotionId.Create(command.PromotionId);
        var promotion = await _promotionRepository.GetPromotionById(promotionId, cancellationToken);
        if (promotion is null)
        {
            return PromotionErrors.PromotionNotExists;
        }
        promotion.Deactivate();

        await _unitOfWork.SaveChanges(cancellationToken);

        return Unit.Value;

    }
}