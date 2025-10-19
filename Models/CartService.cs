using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace PizzaOrderingSystem.Models
{
    // Dùng Singleton để đảm bảo chỉ có 1 giỏ hàng trong toàn ứng dụng
    public class CartService : INotifyPropertyChanged
    {
        private static readonly CartService _instance = new CartService();
        public static CartService Instance => _instance;

        public ObservableCollection<IPizza> Items { get; private set; }
        public IDeliveryStrategy SelectedDeliveryStrategy { get; set; }

        private double _itemsTotal;
        public double ItemsTotal
        {
            get => _itemsTotal;
            private set 
            { 
                _itemsTotal = value; 
                OnPropertyChanged(nameof(ItemsTotal)); 
                OnPropertyChanged(nameof(GrandTotal)); 
            }
        }

        public double DeliveryFee => SelectedDeliveryStrategy?.CalculateFee(ItemsTotal) ?? 0;
        public double GrandTotal => ItemsTotal + DeliveryFee;

        private CartService()
        {
            Items = new ObservableCollection<IPizza>();
            SelectedDeliveryStrategy = new StandardDeliveryStrategy(); // Mặc định
            Items.CollectionChanged += (s, e) => UpdateTotals();
        }

        public void AddPizza(IPizza pizza)
        {
            Items.Add(pizza);
        }

        public void ClearCart()
        {
            Items.Clear();
        }

        private void UpdateTotals()
        {
            ItemsTotal = Items.Sum(p => p.Price);
            OnPropertyChanged(nameof(DeliveryFee));
            OnPropertyChanged(nameof(GrandTotal));
            
            // Thông báo thay đổi tên của delivery strategy nếu nó là FreeDeliveryStrategy
            if (SelectedDeliveryStrategy is FreeDeliveryStrategy)
            {
                OnPropertyChanged(nameof(SelectedDeliveryStrategy));
            }
        }

        public void SetDeliveryStrategy(IDeliveryStrategy strategy)
        {
            SelectedDeliveryStrategy = strategy;
            OnPropertyChanged(nameof(SelectedDeliveryStrategy));
            OnPropertyChanged(nameof(DeliveryFee));
            OnPropertyChanged(nameof(GrandTotal));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
