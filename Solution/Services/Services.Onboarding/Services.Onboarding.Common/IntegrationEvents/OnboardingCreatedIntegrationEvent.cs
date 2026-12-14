using Shared.EventSourcing.Communications.Events;

namespace Services.Onboarding.Common.IntegrationEvents
{
    public class OnboardingCreatedIntegrationEvent : IntegrationEvent
    {
        public OnboardingCreatedIntegrationEvent() : base(nameof(OnboardingCreatedIntegrationEvent))
        {

        }

        public string OnboardingId { get; set; } = string.Empty;
    }
}
