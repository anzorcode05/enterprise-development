using TransportCompany.Generator.Nats;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.AddNatsClient(
    "nats",
    options => options with
    {
        RetryOnInitialConnect = true
    });

builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();