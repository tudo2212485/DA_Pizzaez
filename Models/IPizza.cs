namespace PizzaOrderingSystem.Models
{
    public interface IPizza
    {
        string Description { get; }
        double Price { get; }
        string GetDescription();
        double GetPrice();
    }
}
