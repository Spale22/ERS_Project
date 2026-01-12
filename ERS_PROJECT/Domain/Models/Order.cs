using Domain.Enumerations;

namespace Domain.Models;

public class Order
{
    public Guid Id { get; set; }
    public SaleType SaleType { get; set; }
    public PaymentType PaymentType { get; set; }
    public string DestinationAddress { get; set; }
    public double TotalValue => OrderItems.Sum(item => item.Robot.Price * item.Amount);

    public List<OrderItem> OrderItems { get; set; } = new();

    public Order()
    {
        Id = Guid.Empty;
        SaleType = SaleType.Unknown;
        PaymentType = PaymentType.Unknown;
        DestinationAddress = string.Empty;
    }
    public Order(string destinationAdress, SaleType saleType, PaymentType paymentType)
    {
        Id = Guid.NewGuid();
        SaleType = saleType;
        PaymentType = paymentType;
        DestinationAddress = destinationAdress;
    }
}
