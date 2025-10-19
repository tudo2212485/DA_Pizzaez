using PizzaOrderingSystem.Models;

namespace PizzaOrderingSystem.Models
{
    public class PepperoniDecorator : ToppingDecorator
    {
        public PepperoniDecorator(IPizza pizza) : base(pizza) { }

        public override string Description => $"{_pizza.Description}, thêm Xúc xích Pepperoni";
        public override double Price => _pizza.Price + 30000; // Thêm 30.000đ

        public override string GetDescription() => Description;
        public override double GetPrice() => Price;
    }
}
