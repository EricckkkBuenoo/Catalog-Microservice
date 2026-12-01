using Common.Application.Interfaces;
using Mediator;
using Microsoft.Extensions.DependencyInjection;
using Catalog.Domain.Products.Events;
using Catalog.IntegrationEvents.Products;

namespace Catalog.Application.IntegrationEventHandlers;


public class PublishProductCreatedIntegrationEventHandler([FromKeyedServices("Catalog")] IOutboxWriter outboxWriter) 
: INotificationHandler<ProductCreatedDomainEvent>
{
    private readonly IOutboxWriter _outboxWriter = outboxWriter;
    public async ValueTask Handle(ProductCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var productCreatedIntegrationEvent = new ProductCreatedIntegrationEvent(notification.Id.Value);
        await _outboxWriter.Write(productCreatedIntegrationEvent, "Product", notification.Id, cancellationToken);
    }
}