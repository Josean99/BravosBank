using EventSourcing.Common.Communications.Producers.Interfaces;
using HR.Command.Infrastructure.Persistance;
using MongoDB.Driver;
using Services.Onboarding.Common.DomainEvents;
using Services.Onboarding.Common.IntegrationEvents;
using Shared.EventSourcing.Outbox;
using Shared.EventSourcing.Persistance.Repositories;
using Shared.EventSourcing.Persistance.Repositories.Interfaces;
using Shared.EventSourcing.Settings;

var builder = Host.CreateApplicationBuilder(args);

//Bson Mappers
OnboardingDomainEventClassMaps.Register();
OnboardingIntegrationEventClassMaps.Register();

//Register Settings
builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("MongoSettings"));
builder.Services.Configure<KafkaSettings>(builder.Configuration.GetSection("KafkaSettings"));
builder.Services.Configure<IntegrationEventRelaySettings>(builder.Configuration.GetSection("IntegrationEventRelaySettings"));
builder.Services.AddOptions<DomainEventRelaySettings>()
    .Bind(builder.Configuration.GetSection("DomainEventRelaySettings"))
    .Validate(x => !string.IsNullOrWhiteSpace(x.Topic), "DomainEventRelaySettings:Topic is required")
    .ValidateOnStart();

//Register MongoDb
builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(builder.Configuration.GetConnectionString("MongoDb")));
builder.Services.AddScoped<IUnitOfWork, MongoUnitOfWork>();
builder.Services.AddScoped<IDomainEventRepository, DomainEventRepository>();
builder.Services.AddScoped<IIntegrationEventRepository, IntegrationEventRepository>();

//Register Kafka
builder.Services.AddSingleton<IEventProducer, KafkaEventProducer>();

//Register Hosted Services
builder.Services.AddHostedService<IntegrationEventRelay>();
builder.Services.AddHostedService<DomainEventRelay>();

var host = builder.Build();
host.Run();
