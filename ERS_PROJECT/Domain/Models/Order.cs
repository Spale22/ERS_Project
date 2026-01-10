using Domain.Enumerations;

namespace Domain.Models;

public class Order
{
    public Guid Id { get; set; }
    public SaleType SaleType { get; set; }
    public PaymentType PaymentType { get; set; }
    public double TotalValue;
    public List<OrderItem> OrderItems { get; set; } = new();

    public Order()
    {
        Id = Guid.Empty;
        SaleType = SaleType.Unknown;
        PaymentType = PaymentType.Unknown;
        TotalValue = 0;
    }
    public Order(SaleType saleType, PaymentType paymentType, double totalValue)
    {
        Id = Guid.NewGuid();
        SaleType = saleType;
        PaymentType = paymentType;
        TotalValue = totalValue;
    }
}
