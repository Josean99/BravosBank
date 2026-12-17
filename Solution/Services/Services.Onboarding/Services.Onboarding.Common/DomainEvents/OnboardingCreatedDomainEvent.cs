using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Shared.EventSourcing.Communications.Events;

namespace Services.Onboarding.Common.DomainEvents
{
    public class OnboardingCreatedDomainEvent : DomainEvent
    {

        public OnboardingCreatedDomainEvent() : base(nameof(OnboardingCreatedDomainEvent))
        {

        }

        public string ApplicantName { get; set; } = string.Empty;
        public string ApplicantSurName { get; set; } = string.Empty;
        public DateOnly ApplicantDateBirth { get; set; }
        public string ApplicantAddressLine1 { get; set; } = string.Empty;
        public string ApplicantAddressCity { get; set; } = string.Empty;
        public string ApplicantAddressZipCode { get; set; } = string.Empty;
        public string ApplicantEmail { get; set; } = string.Empty;
        public string ApplicantPhoneNumber { get; set; } = string.Empty;
        public string ApplicantIdentityDocument { get; set; } = string.Empty;

        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public List<Guid> ApplicantSubmitedDocumentPaths { get; set; } = [];
    }
}
