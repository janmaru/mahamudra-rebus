using Rebus.Activation;
using Rebus.Config;
using Rebus.Routing.TypeBased;
using Rebus.SqlServer.Transport;
using RebusSample.Messages;

Console.WriteLine("=== Rebus Sender ===");
Console.WriteLine("Press any key to send a message, or 'Q' to quit\n");

var connectionString = "Server=localhost,1433;Database=RebusTest;User Id=sa;Password=RebusTest123!;TrustServerCertificate=True;";
var tableName = "RebusMessages";

using var activator = new BuiltinHandlerActivator();

var bus = Configure.With(activator)
    .Transport(t => t.UseSqlServer(new SqlServerTransportOptions(connectionString), "rebus-sample-sender"))
    .Routing(r => r.TypeBased().Map<OrderCreatedMessage>("rebus-sample-receiver"))
    .Start();

while (true)
{
    var key = Console.ReadKey(true);

    if (key.Key == ConsoleKey.Q)
    {
        Console.WriteLine("Exiting...");
        break;
    }

    var order = new OrderCreatedMessage
    {
        OrderId = Guid.NewGuid().ToString(),
        CustomerName = $"Customer_{Random.Shared.Next(1000, 9999)}",
        TotalAmount = Random.Shared.Next(10, 1000),
        OrderDate = DateTime.Now
    };

    await bus.Send(order);

    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Sent order: {order.OrderId} for {order.CustomerName} - ${order.TotalAmount}");
}
