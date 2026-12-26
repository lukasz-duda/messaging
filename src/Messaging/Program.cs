using Messaging.Orders;

var builder = WebApplication.CreateBuilder(args);

await builder.Services.AddOrders();

var app = builder.Build();

app.Run();
