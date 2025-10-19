using PizzaOrderingSystem.Models;

namespace PizzaOrderingSystem.Models
{
    public abstract class ToppingDecorator : IPizza
    {
        protected IPizza _pizza;
        public IPizza InnerPizza => _pizza;

        public ToppingDecorator(IPizza pizza)
        {
            _pizza = pizza;
        }

        public virtual string Description => _pizza.Description;
        public virtual double Price => _pizza.Price;

        public virtual string GetDescription() => _pizza.GetDescription();
        public virtual double GetPrice() => _pizza.GetPrice();
    }
}
