using Shared.EventSourcing.Communications.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Common.DomainEvents
{
    public class OnboardingCreatedDomainEvent : DomainEvent
    {

        public OnboardingCreatedDomainEvent() : base(nameof(OnboardingCreatedDomainEvent))
        {

        }
    }
}
