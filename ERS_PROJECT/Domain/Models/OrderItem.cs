namespace Domain.Models;

public class OrderItem
{
    public Guid RobotId { get; set; }
    public int Amount { get; set; }

    public OrderItem()
    {
        RobotId = Guid.Empty;
        Amount = 0;
    }

    public OrderItem(Guid robotId, int amount)
    {
        RobotId = robotId;
        Amount = amount;
    }
}
