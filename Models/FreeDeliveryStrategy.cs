using PizzaOrderingSystem.Models;

namespace PizzaOrderingSystem.Models
{
    public class FreeDeliveryStrategy : IDeliveryStrategy
    {
        private double _currentOrderTotal = 0;
        
        public string Name 
        { 
            get 
            {
                if (_currentOrderTotal >= 200000)
                    return "✅ Miễn phí vận chuyển (Đã đủ điều kiện)";
                else
                    return $"🚚 Miễn phí vận chuyển (Cần thêm {200000 - _currentOrderTotal:N0} VNĐ)";
            }
        }
        
        public double CalculateFee(double orderTotal) 
        {
            _currentOrderTotal = orderTotal;
            // Chỉ miễn phí ship khi đơn hàng >= 200.000đ
            return orderTotal >= 200000 ? 0 : 15000; // Nếu chưa đủ 200k thì phí ship 15k
        }
    }
}

