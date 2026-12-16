using Services.Onboarding.Common.DomainEvents;
using Services.Onboarding.Common.IntegrationEvents;
using Shared.EventSourcing.Communications.Events;

namespace Services.Onboarding.Command.Features.OnBoarding
{
    public sealed class OnboardingIntegrationEventMapper : IIntegrationEventMapper
    {
        public IEnumerable<IntegrationEvent> Map(DomainEvent domainEvent) => domainEvent switch
        {
            OnboardingCreatedDomainEvent created => [new OnboardingCreatedIntegrationEvent { OnboardingId = created.Id }],
            _ => []
        };
    }
}
    