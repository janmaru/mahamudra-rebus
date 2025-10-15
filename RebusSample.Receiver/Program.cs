using Rebus.Activation;
using Rebus.Config;
using Rebus.Handlers;
using Rebus.SqlServer.Transport;
using RebusSample.Messages;

Console.WriteLine("=== Rebus Receiver ===");
Console.WriteLine("Waiting for messages... Press Ctrl+C to exit\n");

var connectionString = "Server=localhost,1433;Database=RebusTest;User Id=sa;Password=RebusTest123!;TrustServerCertificate=True;";

using var activator = new BuiltinHandlerActivator();

activator.Register(() => new OrderCreatedMessageHandler());

var bus = Configure.With(activator)
    .Transport(t => t.UseSqlServer(new SqlServerTransportOptions(connectionString), "rebus-sample-receiver"))
    .Start();

Console.WriteLine("Receiver is running. Waiting for messages...");

await Task.Delay(Timeout.Infinite);

public class OrderCreatedMessageHandler : IHandleMessages<OrderCreatedMessage>
{
    public Task Handle(OrderCreatedMessage message)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Received order: {message.OrderId}");
        Console.WriteLine($"  Customer: {message.CustomerName}");
        Console.WriteLine($"  Amount: ${message.TotalAmount}");
        Console.WriteLine($"  Date: {message.OrderDate:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();

        return Task.CompletedTask;
    }
}
