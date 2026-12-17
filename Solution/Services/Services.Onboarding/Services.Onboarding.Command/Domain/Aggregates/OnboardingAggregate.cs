using Services.Onboarding.Common.DomainEvents;
using Shared.EventSourcing.Persistance;
using static Services.Onboarding.Command.Features.OnBoarding.OnBoardingCreate;

namespace Services.Onboarding.Domain.Aggregates
{
    public class OnboardingAggregate : AggregateRoot
    {
        public bool Active { get; set; }

        public OnboardingAggregate()
        {
            
        }

        public OnboardingAggregate(OnboardingCreateCommand command)
        {
            var request = command.onboardingCreateRequest;
            var onboardingCreatedEvent = new OnboardingCreatedDomainEvent
            {
                Id = command.Id,
                ApplicantName = request.ApplicantName,
                ApplicantSurName = request.ApplicantSurName,
                ApplicantDateBirth = DateOnly.FromDateTime(request.ApplicantDateBirth),
                ApplicantAddressLine1 = request.ApplicantAddressLine1,
                ApplicantAddressCity = request.ApplicantAddressCity,
                ApplicantAddressZipCode = request.ApplicantAddressZipCode,
                ApplicantEmail = request.ApplicantEmail,
                ApplicantPhoneNumber = request.ApplicantPhoneNumber,
                ApplicantIdentityDocument = request.ApplicantIdentityDocument,
                ApplicantSubmitedDocumentPaths = request.ApplicantSubmitedDocumentPaths
            };

            RaiseEvent(onboardingCreatedEvent);
        }

        public void Apply(OnboardingCreatedDomainEvent @event)
        {
            _id = @event.Id;
            Active = true;
        }
    }
}
