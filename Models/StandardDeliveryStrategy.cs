using PizzaOrderingSystem.Models;

namespace PizzaOrderingSystem.Models
{
    public class StandardDeliveryStrategy : IDeliveryStrategy
    {
        public string Name => "Giao hàng Tiêu chuẩn";
        public double CalculateFee(double orderTotal) => 15000; // Phí cố định 15.000đ
    }
}


