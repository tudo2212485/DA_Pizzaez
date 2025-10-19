using PizzaOrderingSystem.Models;

namespace PizzaOrderingSystem.Models
{
    // Đây là chiếc pizza cơ bản, chưa có gì
    public class BasePizza : IPizza
    {
        public string Description => "Đế Pizza cơ bản";
        public double Price => 60000; // Giá 60.000đ
        
        public string GetDescription() => Description;
        public double GetPrice() => Price;
    }
}
