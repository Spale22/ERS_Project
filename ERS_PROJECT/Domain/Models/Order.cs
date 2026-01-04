using Domain.Enumerations;

namespace Domain.Models;

public class Order
{
    public Guid Id { get; set; }
    public SaleType SaleType { get; set; }
    public PaymentType PaymentType { get; set; }
    public int Amount { get; set; }
    public double TotalValue { get; set; }
    public List<Guid> RobotIds { get; set; } = new();

    public Order()
    {
        Id = Guid.Empty;
        SaleType = SaleType.Unknown;
        PaymentType = PaymentType.Unknown;
        Amount = 0;
        TotalValue = 0;
    }
    public Order(SaleType saleType, PaymentType paymentType, int amount, double totalValue)
    {
        Id = Guid.NewGuid();
        SaleType = saleType;
        PaymentType = paymentType;
        Amount = amount;
        TotalValue = totalValue;
    }
}
