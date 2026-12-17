using MongoDB.Bson.Serialization;

namespace Services.Onboarding.Common.DomainEvents
{
    /// <summary>
    /// Every domain event must be registered here: the API writes them to the event store and the Worker reads them back
    /// </summary>
    public static class OnboardingDomainEventClassMaps
    {
        public static void Register()
        {
            BsonClassMap.RegisterClassMap<OnboardingCreatedDomainEvent>();
        }
    }
}
