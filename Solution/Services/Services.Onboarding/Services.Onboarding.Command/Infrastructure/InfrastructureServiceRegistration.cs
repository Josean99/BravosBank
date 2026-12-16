using EventSourcing.Common.Communications.Producers.Interfaces;
using FluentValidation;
using HR.Command.Infrastructure.Persistance;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Services.Onboarding.Command.Domain.Mapping;
using Services.Onboarding.Command.Features.OnBoarding;
using Services.Onboarding.Command.Infrastructure.Behaviors;
using Services.Onboarding.Command.Infrastructure.EventSourcings;
using Services.Onboarding.Command.Infrastructure.Outbox;
using Services.Onboarding.Command.Infrastructure.Outbox.Interfaces;
using Services.Onboarding.Command.Infrastructure.Persistance;
using Services.Onboarding.Command.Infrastructure.Persistance.Interfaces;
using Services.Onboarding.Command.Infrastructure.Repositories;
using Services.Onboarding.Command.Infrastructure.Repositories.Interfaces;
using Services.Onboarding.Common.DomainEvents;
using Services.Onboarding.Common.IntegrationEvents;
using Services.Onboarding.Domain.Aggregates;
using Shared.EventSourcing.Communications.Events;
using Shared.EventSourcing.Communications.Events.Base;
using Shared.EventSourcing.Persistance;
using Shared.EventSourcing.Persistance.Repositories;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;
using Shared.EventSourcing.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Onboarding.Command.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration confifuration)
        {
            //Bson Mappers
            BsonClassMap.RegisterClassMap<BaseEvent>();
            BsonClassMap.RegisterClassMap<OnboardingCreatedDomainEvent>();
            BsonClassMap.RegisterClassMap<OnboardingCreatedIntegrationEvent>();

            //Register MongoDb Client
            services.AddSingleton<IMongoClient, MongoClient>(sp =>
                new MongoClient(confifuration.GetConnectionString("MongoDb"))
                );

            //Register Unit of Work
            services.AddScoped<IUnitOfWork, MongoUnitOfWork>();

            //Register Repositories
            services.AddScoped(typeof(IMongoRepository<>), typeof(MongoRepository<>));
            services.AddScoped(typeof(IEventModelRepository), typeof(EventModelRepository));
            services.AddScoped(typeof(IIntegrationEventRepository), typeof(IntegrationEventRepository));

            //Register Event Sourcing
            services.AddScoped<IEventStore, EventStore>();
            services.AddSingleton<IEventTopicFactory, EventTopicFactory>();
            services.AddScoped<IEventSourcingHandler<OnboardingAggregate>, OnboardingEventSourcingHandler>();
            services.AddSingleton<IIntegrationEventMapper, OnboardingIntegrationEventMapper>();
            services.AddScoped<IIntegrationEventOutbox, IntegrationEventOutbox>();

            //Register Kafka Event Producers
            services.AddScoped<IEventProducer, KafkaEventProducer>();

            //Register Hosted Services
            services.AddHostedService<MongoIndexInitializer>();
            services.AddHostedService<OutboxRelay>();

            //Register Settings
            services.Configure<MongoSettings>(confifuration.GetSection("MongoSettings"));
            services.Configure<KafkaSettings>(confifuration.GetSection("KafkaSettings"));
            services.Configure<KafkaTopicSettings>(confifuration.GetSection("KafkaTopicSettings"));
            services.Configure<OutboxSettings>(confifuration.GetSection("OutboxSettings"));

            //Register MediatR
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(InfrastructureServiceRegistration).Assembly);
                cfg.AddOpenBehavior(typeof(TransactionBehavior<,>));
            });

            //Register FluentValidation
            services.AddValidatorsFromAssembly(typeof(InfrastructureServiceRegistration).Assembly);

            //Register AutoMapper
            services.AddAutoMapper(cfg => { }, typeof(MappingProfiles).Assembly);
            return services;
        }
    }
}
