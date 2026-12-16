
var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter(
    "postgres-password",
    secret: true);

var postgres = builder.AddPostgres("postgres")
    .WithPassword(postgresPassword)
    .WithDataVolume("transportcompany-lab4-postgres-data");

var database = postgres.AddDatabase("TransportCompanyDb");

builder.AddProject<Projects.TransportCompany_Api_Host>("api")
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
