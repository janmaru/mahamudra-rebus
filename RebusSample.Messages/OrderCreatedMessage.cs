namespace RebusSample.Messages;

public class OrderCreatedMessage
{
    public string? OrderId { get; set; }
    public string? CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }
}
