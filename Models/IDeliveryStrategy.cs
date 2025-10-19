namespace PizzaOrderingSystem.Models
{
    public interface IDeliveryStrategy
    {
        string Name { get; }
        double CalculateFee(double orderTotal);
    }
}


