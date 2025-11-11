using Common.Messaging;
using Common.Messaging.Rabbit;
using NotificationService.Email;
using NotificationService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var rabbitOptions = new RabbitOptions();
builder.Configuration.GetSection("Rabbit").Bind(rabbitOptions);
builder.Services.AddSingleton(rabbitOptions);
builder.Services.AddSingleton<IMessageBus, RabbitMqMessageBus>();

builder.Services.AddSingleton<INotificationRepository, InMemoryNotificationRepository>();
builder.Services.AddSingleton<IEmailSender, ConsoleEmailSender>();
builder.Services.AddSingleton<SubmissionCompletedConsumer>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

await app.SubscribeConsumers();

app.Run();