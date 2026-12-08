using EventSourcing.Common.Communications.Producers.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Services.Onboarding.Command.Infrastructure.Persistance.Interfaces;
using Services.Onboarding.Domain.Aggregates;
using Shared.EventSourcing.MinimalAPIs;

namespace Services.Onboarding.Command.Features.OnBoarding
{
    public sealed class OnBoardingCreate : IMinimalApi
    {
        public void AddEndpoint(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapPost("/onboarding", async (OnboardingCreateRequest ticketCreateRequest, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var id = Guid.CreateVersion7(DateTimeOffset.UtcNow).ToString();
                var command = new OnboardingCreateCommand(id, ticketCreateRequest);
                var result = await mediator.Send(command, cancellationToken);
                return Results.Ok(result);
            });
        }

        #region Request
        public sealed class OnboardingCreateRequest(
            string applicantName, 
            string applicantSurName, 
            DateTime applicantDateBirth,
            string applicantAddressLine1, 
            string applicantAddressCity, 
            string applicantAddressZipCode, 
            string applicantEmail, 
            string applicantPhoneNumber, 
            string applicantIdentityDocument, 
            List<Guid> applicantSubmitedDocumentPaths)
        {
            public int Status { get; set; } = 0;
            public required string ApplicantName { get; set; } = applicantName;
            public string ApplicantSurName { get; set; } = applicantSurName;
            public DateTime ApplicantDateBirth { get; set; } = applicantDateBirth;
            public string ApplicantAddressLine1 { get; set; } = applicantAddressLine1;
            public string ApplicantAddressCity { get; set; } = applicantAddressCity;
            public string ApplicantAddressZipCode { get; set; } = applicantAddressZipCode;
            public string ApplicantEmail { get; set; } = applicantEmail;
            public string ApplicantPhoneNumber { get; set; } = applicantPhoneNumber;
            public string ApplicantIdentityDocument { get; set; } = applicantIdentityDocument;
            public List<Guid> ApplicantSubmitedDocumentPaths { get; set; } = applicantSubmitedDocumentPaths;
        }


        public class OnboardingCreateValidator : AbstractValidator<OnboardingCreateRequest>
        {
            public OnboardingCreateValidator()
            {
                RuleFor(x => x.ApplicantEmail)
                    .NotEmpty().WithMessage("Email is required.")
                    .EmailAddress().WithMessage("Must be an email");
            }
        }

#endregion

        #region Command
        public record OnboardingCreateCommand(string Id, OnboardingCreateRequest onboardingCreateRequest) : IRequest<bool>;

        public class OnboardingCreateCommandValidator : AbstractValidator<OnboardingCreateCommand>
        {
            public OnboardingCreateCommandValidator()
            {
                RuleFor(x => x.Id)
                    .NotEmpty().WithMessage("Id is required.");

                RuleFor(x => x.onboardingCreateRequest).SetValidator(new OnboardingCreateValidator());//Refactor: Once the validator is registered, this process is not automatic?
            }
        }
        #endregion

        #region Handler
        public sealed class OnboardingCreateCommandHandler(IDomainEventSourcingHandler<OnboardingAggregate> eventSourcingHandler, IIntegrationEventPublisher integrationEventPublisher) : IRequestHandler<OnboardingCreateCommand, bool>
        {
            private readonly IDomainEventSourcingHandler<OnboardingAggregate> _eventSourcingHandler = eventSourcingHandler;
            private readonly IIntegrationEventPublisher _integrationEventPublisher = integrationEventPublisher;

            public async Task<bool> Handle(OnboardingCreateCommand request, CancellationToken cancellationToken)
            {
                var onboardingAggregate = new OnboardingAggregate(request);
                await _eventSourcingHandler.SaveAsync(onboardingAggregate, cancellationToken);
                await _integrationEventPublisher.PublishEventsAsync(onboardingAggregate.Id, cancellationToken);
                return true;
            }

            #endregion

        }
    }

    
}
