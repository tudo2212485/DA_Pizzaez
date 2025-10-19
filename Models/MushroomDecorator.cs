using PizzaOrderingSystem.Models;

namespace PizzaOrderingSystem.Models
{
    public class MushroomDecorator : ToppingDecorator
    {
        public MushroomDecorator(IPizza pizza) : base(pizza) { }

        public override string Description => $"{_pizza.Description}, thêm Nấm";
        public override double Price => _pizza.Price + 20000; // Thêm 20.000đ

        public override string GetDescription() => Description;
        public override double GetPrice() => Price;
    }
}


