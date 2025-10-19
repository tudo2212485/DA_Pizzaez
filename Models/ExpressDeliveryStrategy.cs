using PizzaOrderingSystem.Models;

namespace PizzaOrderingSystem.Models
{
    public class ExpressDeliveryStrategy : IDeliveryStrategy
    {
        public string Name => "Giao hàng Hỏa tốc";
        public double CalculateFee(double orderTotal) => 30000; // Phí cố định 30.000đ
    }
}


