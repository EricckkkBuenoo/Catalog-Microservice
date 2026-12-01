using Common.Application.Interfaces;
using Common.Domain;
using Common.Domain.Errors;
using Microsoft.Extensions.DependencyInjection;
using Catalog.Application.Products.AddProductToPromotion.cs;
using Catalog.Application.Products.Interfaces;
using Catalog.Application.Promotions.Interfaces;
using Catalog.Domain.Errors;
using Catalog.Domain.Products;
using Catalog.Domain.Promotions;

namespace Catalog.Application.Products.AddProductToPromotion;


public class AddProductToPromotionCommandHandler(IPromotionRepository promotionRepository, IProductRepository productRepository, [FromKeyedServices("catalog")] IUnitOfWork unitOfWork) : ICommandHandler<AddProductToPromotionCommand, AddProductToPromotionResponse>
{
    private readonly IPromotionRepository _promotionRepository = promotionRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IProductRepository _productRepository = productRepository;
    public async Task<Result<AddProductToPromotionResponse>> Handle(AddProductToPromotionCommand command, CancellationToken cancellationToken)
    {
        var promotionId = PromotionId.Create(command.PromotionId);
        var promotion = await _promotionRepository.GetPromotionById(promotionId, cancellationToken);
        if (promotion is null)
        {
            return PromotionErrors.PromotionNotExists;
        }
        if (!promotion.Active)
        {
            return PromotionErrors.IsDisabled;
        }

        var productId = ProductId.Create(command.ProductId);
        var product = await _productRepository.GetProductById(productId, cancellationToken);
        if (product is null)
        {
            return ProductErrors.ProductNotExists;
        }

        if (product.AssignPromotion(promotion) is DomainError error)
        {
            return error;
        }

        await _unitOfWork.SaveChanges(cancellationToken: cancellationToken);
        return new AddProductToPromotionResponse(productId.Value);
    }
}