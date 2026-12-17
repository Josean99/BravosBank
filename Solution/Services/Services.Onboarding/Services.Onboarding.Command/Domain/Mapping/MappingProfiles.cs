using AutoMapper;
using Services.Onboarding.Common.DomainEvents;
using System;
using System.Collections.Generic;
using System.Text;
using static Services.Onboarding.Command.Features.OnBoarding.OnBoardingCreate;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Services.Onboarding.Command.Domain.Mapping
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<DateTime, DateOnly>().ConvertUsing(src => DateOnly.FromDateTime(src));
            CreateMap<OnboardingCreateRequest, OnboardingCreatedDomainEvent>();
        }
    }
}
