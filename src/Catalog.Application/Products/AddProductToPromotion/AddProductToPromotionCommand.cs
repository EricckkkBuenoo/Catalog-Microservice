using Common.Application.Interfaces;

namespace Catalog.Application.Products.AddProductToPromotion.cs;

public sealed record AddProductToPromotionCommand(Guid ProductId, Guid PromotionId) : ICommand<AddProductToPromotionResponse>;