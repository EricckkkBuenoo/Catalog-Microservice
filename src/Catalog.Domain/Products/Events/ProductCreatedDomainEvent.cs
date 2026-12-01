using Common.Domain;
namespace Catalog.Domain.Products.Events;

public record ProductCreatedDomainEvent(ProductId Id) : DomainEvent();