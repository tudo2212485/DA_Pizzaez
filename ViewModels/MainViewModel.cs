using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows;
using PizzaOrderingSystem.Models;

namespace PizzaOrderingSystem.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public CartService Cart { get; } = CartService.Instance;
        
        public ObservableCollection<IDeliveryStrategy> DeliveryOptions { get; }

        private IDeliveryStrategy? _selectedDeliveryOption;
        public IDeliveryStrategy? SelectedDeliveryOption
        {
            get => _selectedDeliveryOption;
            set
            {
                _selectedDeliveryOption = value;
                if (value != null)
                    Cart.SetDeliveryStrategy(value);
                OnPropertyChanged();
            }
        }

        public ICommand AddBasePizzaCommand { get; }
        public ICommand AddCheeseCommand { get; }
        public ICommand AddPepperoniCommand { get; }
        public ICommand AddSeafoodCommand { get; }
        public ICommand AddMushroomCommand { get; }
        public ICommand ClearCartCommand { get; }
        public ICommand PlaceOrderCommand { get; }
        public ICommand RemovePizzaCommand { get; }
        public ICommand RemoveLastToppingCommand { get; }

        public MainViewModel()
        {
            // Khởi tạo danh sách các phương thức vận chuyển
            DeliveryOptions = new ObservableCollection<IDeliveryStrategy>
            {
                new StandardDeliveryStrategy(),
                new ExpressDeliveryStrategy(),
                new FreeDeliveryStrategy()
            };

            // Thiết lập phương thức vận chuyển mặc định
            SelectedDeliveryOption = DeliveryOptions[0];

            // Khởi tạo các command
            AddBasePizzaCommand = new RelayCommand(AddBasePizza);
            AddCheeseCommand = new RelayCommand(AddCheese, CanAddTopping);
            AddPepperoniCommand = new RelayCommand(AddPepperoni, CanAddTopping);
            AddSeafoodCommand = new RelayCommand(AddSeafood, CanAddTopping);
            AddMushroomCommand = new RelayCommand(AddMushroom, CanAddTopping);
            ClearCartCommand = new RelayCommand(ClearCart);
            PlaceOrderCommand = new RelayCommand(PlaceOrder, CanPlaceOrder);
            RemovePizzaCommand = new RelayCommand<IPizza>(RemovePizza, CanRemovePizza);
            RemoveLastToppingCommand = new RelayCommand(RemoveLastTopping, CanRemoveLastTopping);
        }

        private void AddBasePizza()
        {
            Cart.AddPizza(new BasePizza());
        }

        private void AddCheese()
        {
            if (Cart.Items.Count > 0)
            {
                var lastPizza = Cart.Items[Cart.Items.Count - 1];
                var decoratedPizza = new CheeseDecorator(lastPizza);
                Cart.Items[Cart.Items.Count - 1] = decoratedPizza;
            }
        }

        private void AddPepperoni()
        {
            if (Cart.Items.Count > 0)
            {
                var lastPizza = Cart.Items[Cart.Items.Count - 1];
                var decoratedPizza = new PepperoniDecorator(lastPizza);
                Cart.Items[Cart.Items.Count - 1] = decoratedPizza;
            }
        }

        private void AddSeafood()
        {
            if (Cart.Items.Count > 0)
            {
                var lastPizza = Cart.Items[Cart.Items.Count - 1];
                var decoratedPizza = new SeafoodDecorator(lastPizza);
                Cart.Items[Cart.Items.Count - 1] = decoratedPizza;
            }
        }

        private void AddMushroom()
        {
            if (Cart.Items.Count > 0)
            {
                var lastPizza = Cart.Items[Cart.Items.Count - 1];
                var decoratedPizza = new MushroomDecorator(lastPizza);
                Cart.Items[Cart.Items.Count - 1] = decoratedPizza;
            }
        }

        private void ClearCart()
        {
            Cart.ClearCart();
        }

        private bool CanAddTopping()
        {
            return Cart.Items.Count > 0;
        }

        private void PlaceOrder()
        {
            if (Cart.Items.Count > 0)
            {
                var totalAmount = Cart.GrandTotal;
                var deliveryMethod = SelectedDeliveryOption?.Name ?? "Không xác định";
                
                MessageBox.Show($"🎉 ĐẶT HÀNG THÀNH CÔNG! 🎉\n\n" +
                              $"📦 Số lượng pizza: {Cart.Items.Count}\n" +
                              $"🚚 Phương thức vận chuyển: {deliveryMethod}\n" +
                              $"💰 Tổng thanh toán: {totalAmount:N0} VNĐ\n\n" +
                              $"Cảm ơn bạn đã sử dụng dịch vụ! 😊", 
                              "Đặt hàng thành công", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
                
                // Xóa giỏ hàng sau khi đặt hàng thành công
                Cart.ClearCart();
            }
        }

        private bool CanPlaceOrder()
        {
            return Cart.Items.Count > 0;
        }

        private void RemovePizza(IPizza pizza)
        {
            Cart.Items.Remove(pizza);
        }

        private bool CanRemovePizza(IPizza pizza)
        {
            return Cart.Items.Contains(pizza);
        }

        private void RemoveLastTopping()
        {
            if (Cart.Items.Count > 0)
            {
                var lastPizza = Cart.Items[Cart.Items.Count - 1];
                
                // Nếu pizza có topping (là decorator), xóa topping cuối cùng
                if (lastPizza is ToppingDecorator decorator)
                {
                    // Thay thế pizza hiện tại bằng pizza bên trong decorator
                    Cart.Items[Cart.Items.Count - 1] = decorator.InnerPizza;
                }
            }
        }

        private bool CanRemoveLastTopping()
        {
            if (Cart.Items.Count > 0)
            {
                var lastPizza = Cart.Items[Cart.Items.Count - 1];
                return lastPizza is ToppingDecorator;
            }
            return false;
        }
    }

    // Simple RelayCommand implementation
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke() ?? true;
        }

        public void Execute(object? parameter)
        {
            _execute();
        }
    }

    // Generic RelayCommand implementation
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool>? _canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke((T)parameter!) ?? true;
        }

        public void Execute(object? parameter)
        {
            _execute((T)parameter!);
        }
    }
}
