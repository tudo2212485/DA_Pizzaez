using PizzaOrderingSystem.Models;

namespace PizzaOrderingSystem.Models
{
    public class SeafoodDecorator : ToppingDecorator
    {
        public SeafoodDecorator(IPizza pizza) : base(pizza) { }

        public override string Description => $"{_pizza.Description}, thêm Hải sản";
        public override double Price => _pizza.Price + 40000; // Thêm 40.000đ

        public override string GetDescription() => Description;
        public override double GetPrice() => Price;
    }
}


