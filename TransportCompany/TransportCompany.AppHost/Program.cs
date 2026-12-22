var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter(
    "postgres-password",
    "postgres",
    secret: true);

var postgres = builder.AddPostgres("postgres")
    .WithPassword(postgresPassword)
    .WithDataVolume("transportcompany-lab4-postgres-data-v2");

var database = postgres.AddDatabase("TransportCompanyDb");

var nats = builder.AddNats("nats")
    .WithJetStream()
    .WithDataVolume("transportcompany-lab4-nats-data");

var api = builder.AddProject<Projects.TransportCompany_Api_Host>("api")
    .WithReference(database)
    .WithReference(nats)
    .WaitFor(database)
    .WaitFor(nats)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.TransportCompany_Generator_Nats>("generator")
    .WithReference(nats)
    .WaitFor(nats)
    .WaitFor(api);

builder.AddProject<Projects.TransportCompany_Wasm>("wasm")
    .WaitFor(api);

builder.AddContainer(
        "nats-nui",
        "ghcr.io/nats-nui/nui:latest")
    .WithHttpEndpoint(
        targetPort: 31311,
        name: "http")
    .WithBindMount(
        "./nats-contexts",
        "/nats-cli-contexts",
        isReadOnly: true)
    .WithArgs("--nats-cli-contexts=/nats-cli-contexts")
    .WaitFor(nats);

builder.Build().Run();