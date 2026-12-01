using Common.Domain;
using Common.Endpoints;
using FastEndpoints;
using Catalog.Application.Promotions.ActivatePromotion;
using Commands = Common.Application.Interfaces;
namespace Catalog.Endpoints.Promotions;

public class ActivatePromotionEndpoint(Commands.ICommandHandler<ActivatePromotionCommand, Unit> handler) 
: Endpoint<ActivatePromotionCommand, Unit>
{
    public override void Configure()
    {
        Patch("promotion/{PromotionId:guid}/activate");
        Group<CatalogGroup>();
    }

    public override async Task HandleAsync(
        ActivatePromotionCommand command,
        CancellationToken ct)
    {
        var result = await handler.Handle(command, ct);
        await Send.Respond(result, ct);
    }

}