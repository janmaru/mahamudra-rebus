using Rebus.Activation;
using Rebus.Config;
using Rebus.Handlers;
using Rebus.Routing.TypeBased;
using Rebus.Transport.InMem;
using RebusSample.Messages;

Console.WriteLine("=== Rebus In-Memory Example ===");
Console.WriteLine("Combined Sender and Receiver");
Console.WriteLine("Press any key to send a message, or 'Q' to quit\n");

// Crea una rete in-memory condivisa
var network = new InMemNetwork();

// Setup Receiver
using var receiverActivator = new BuiltinHandlerActivator();
receiverActivator.Register(() => new OrderCreatedMessageHandler());

var receiver = Configure.With(receiverActivator)
    .Transport(t => t.UseInMemoryTransport(network, "rebus-sample-queue"))
    .Start();

Console.WriteLine("Receiver started and listening...\n");

// Setup Sender
using var senderActivator = new BuiltinHandlerActivator();

var sender = Configure.With(senderActivator)
    .Transport(t => t.UseInMemoryTransportAsOneWayClient(network))
    .Routing(r => r.TypeBased().Map<OrderCreatedMessage>("rebus-sample-queue"))
    .Start();

Console.WriteLine("Sender ready. Press any key to send messages.\n");

// Loop per inviare messaggi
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

    await sender.Send(order);

    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] SENT: Order {order.OrderId} for {order.CustomerName} - ${order.TotalAmount}");

    // Dai un attimo al receiver di processare
    await Task.Delay(100);
}

public class OrderCreatedMessageHandler : IHandleMessages<OrderCreatedMessage>
{
    public Task Handle(OrderCreatedMessage message)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] RECEIVED: Order {message.OrderId}");
        Console.WriteLine($"  Customer: {message.CustomerName}");
        Console.WriteLine($"  Amount: ${message.TotalAmount}");
        Console.WriteLine($"  Date: {message.OrderDate:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();

        return Task.CompletedTask;
    }
}
