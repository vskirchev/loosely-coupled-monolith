using Sales;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<MessageProcessor>();
builder.Services.AddSalesServices();

builder.Services.AddCap(options =>
{
    options.UseInMemoryStorage();
    options.UseRabbitMQ("localhost");
});

IHost host = builder.Build();
host.Run();