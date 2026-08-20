var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
                 .WithLifetime(ContainerLifetime.Persistent)
                 .WithDataVolume();

var walletDb       = sql.AddDatabase("walletdb");
var marketDb       = sql.AddDatabase("marketdb");
var orchestratorDb = sql.AddDatabase("orchestratordb");
var auditDb        = sql.AddDatabase("auditdb");
var authDb         = sql.AddDatabase("authdb");

var rabbit = builder.AddRabbitMQ("rabbitmq")
                    .WithManagementPlugin()
                    .WithLifetime(ContainerLifetime.Persistent);

var wallet = builder.AddProject<Projects.Dracma_Wallet>("wallet")
                    .WithReference(walletDb).WaitFor(walletDb)
                    .WithReference(rabbit).WaitFor(rabbit);

var market = builder.AddProject<Projects.Dracma_Market>("market")
                    .WithReference(marketDb).WaitFor(marketDb)
                    .WithReference(rabbit).WaitFor(rabbit);

var orchestrator = builder.AddProject<Projects.Dracma_Orchestrator>("orchestrator")
                          .WithReference(orchestratorDb).WaitFor(orchestratorDb)
                          .WithReference(rabbit).WaitFor(rabbit);

var audit = builder.AddProject<Projects.Dracma_Audit>("audit")
                   .WithReference(auditDb).WaitFor(auditDb)
                   .WithReference(rabbit).WaitFor(rabbit);

var gateway = builder.AddProject<Projects.Dracma_Gateway>("gateway")
                     .WithReference(authDb).WaitFor(authDb)
                     .WithReference(rabbit)
                     .WithReference(wallet)
                     .WithReference(market)
                     .WithReference(orchestrator)
                     .WithReference(audit)
                     .WithExternalHttpEndpoints();

builder.AddNpmApp("web", "../../dracma-web", "dev")
       .WithReference(gateway).WaitFor(gateway)
       .WithHttpEndpoint(env: "PORT")
       .WithExternalHttpEndpoints();

builder.Build().Run();
