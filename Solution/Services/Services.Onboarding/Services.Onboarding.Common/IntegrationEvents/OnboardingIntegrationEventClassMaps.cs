using MongoDB.Bson.Serialization;

namespace Services.Onboarding.Common.IntegrationEvents
{
    /// <summary>
    /// Every integration event must be registered here: the API writes them to the outbox and the Worker reads them back
    /// </summary>
    public static class OnboardingIntegrationEventClassMaps
    {
        public static void Register()
        {
            BsonClassMap.RegisterClassMap<OnboardingCreatedIntegrationEvent>();
        }
    }
}
