using PizzaOrderingSystem.Models;

namespace PizzaOrderingSystem.Models
{
    public class CheeseDecorator : ToppingDecorator
    {
        public CheeseDecorator(IPizza pizza) : base(pizza) { }

        public override string Description => $"{_pizza.Description}, thêm Phô mai";
        public override double Price => _pizza.Price + 35000; // Thêm 35.000đ

        public override string GetDescription() => Description;
        public override double GetPrice() => Price;
    }
}
