var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddPostgres("db").AddDatabase("CarvedRockPostgres");

var api = builder.AddProject<Projects.CarvedRock_Api>("api")
    .WithReference(db)
    .WaitFor(db);

builder.AddProject<Projects.CarvedRock_WebApp>("carvedrock-webapp")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
