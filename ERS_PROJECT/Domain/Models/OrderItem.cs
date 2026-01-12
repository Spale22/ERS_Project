namespace Domain.Models;

public class OrderItem
{
    public Robot Robot { get; set; }
    public int Amount { get; set; }

    public OrderItem()
    {
        Robot = new Robot();
        Amount = 0;
    }

    public OrderItem(Robot robot, int amount)
    {
        Robot = robot;
        Amount = amount;
    }
}
