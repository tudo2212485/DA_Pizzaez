# 🍕 Pizza Ordering System - WPF Application

## Mô tả
Hệ thống đặt Pizza đơn giản được xây dựng bằng C# WPF (.NET 8.0) với mô hình MVVM và các Design Pattern.

## Design Patterns được sử dụng

### 1. Decorator Pattern
- **Mục đích**: Thêm topping vào Pizza một cách linh hoạt
- **Các class**: `IPizza`, `BasePizza`, `ToppingDecorator`, `CheeseDecorator`, `PepperoniDecorator`
- **Ví dụ**: Pizza cơ bản → Pizza + Phô mai → Pizza + Phô mai + Xúc xích

### 2. Strategy Pattern
- **Mục đích**: Chọn phương thức vận chuyển khác nhau
- **Các class**: `IDeliveryStrategy`, `StandardDeliveryStrategy`, `ExpressDeliveryStrategy`, `FreeDeliveryStrategy`
- **Logic**: Tự động tính phí vận chuyển dựa trên tổng đơn hàng

### 3. Singleton Pattern
- **Mục đích**: Đảm bảo chỉ có 1 giỏ hàng trong toàn ứng dụng
- **Class**: `CartService`
- **Tính năng**: Quản lý danh sách pizza, tính tổng tiền, phí vận chuyển

## Cấu trúc thư mục

```
PizzaOrderingSystem/
├── Models/                          # Logic cốt lõi & Design Patterns
│   ├── IPizza.cs                    # Interface cho Pizza
│   ├── BasePizza.cs                 # Pizza cơ bản (50.000đ)
│   ├── ToppingDecorator.cs          # Abstract class cho topping
│   ├── CheeseDecorator.cs           # Topping phô mai (+15.000đ)
│   ├── PepperoniDecorator.cs        # Topping xúc xích (+20.000đ)
│   ├── IDeliveryStrategy.cs         # Interface cho vận chuyển
│   ├── StandardDeliveryStrategy.cs  # Giao hàng tiêu chuẩn (15.000đ)
│   ├── ExpressDeliveryStrategy.cs   # Giao hàng hỏa tốc (30.000đ)
│   ├── FreeDeliveryStrategy.cs      # Miễn phí vận chuyển (>200k)
│   └── CartService.cs               # Singleton cho giỏ hàng
├── ViewModels/                      # ViewModels theo MVVM
│   ├── BaseViewModel.cs             # Base class với INotifyPropertyChanged
│   └── MainViewModel.cs             # ViewModel chính
├── Views/                           # Giao diện người dùng
│   ├── MainWindow.xaml              # Giao diện chính
│   └── MainWindow.xaml.cs           # Code-behind
├── App.xaml                         # Application definition
├── App.xaml.cs                      # Application code-behind
├── PizzaOrderingSystem.csproj       # Project file
└── README.md                        # Hướng dẫn này
```

## Cách sử dụng

### 1. Chạy ứng dụng
```bash
dotnet run
```

### 2. Sử dụng giao diện

#### Cột 1: Chọn Pizza & Topping
- **Thêm Pizza Cơ bản**: Thêm một chiếc pizza cơ bản (50.000đ) vào giỏ hàng
- **Thêm Phô mai**: Thêm phô mai (+15.000đ) vào pizza cuối cùng trong giỏ
- **Thêm Xúc xích**: Thêm xúc xích pepperoni (+20.000đ) vào pizza cuối cùng

#### Cột 2: Giỏ hàng
- Hiển thị danh sách pizza đã chọn với mô tả và giá
- Hiển thị tổng tiền hàng

#### Cột 3: Vận chuyển & Thanh toán
- **Chọn phương thức vận chuyển**:
  - Giao hàng Tiêu chuẩn: 15.000đ
  - Giao hàng Hỏa tốc: 30.000đ
  - Miễn phí Vận chuyển: Miễn phí nếu đơn hàng ≥ 200.000đ
- **Tổng thanh toán**: Tổng tiền hàng + phí vận chuyển
- **Xóa Giỏ hàng**: Xóa tất cả pizza khỏi giỏ hàng

## Tính năng nổi bật

### 🎨 Giao diện đẹp mắt
- Thiết kế hiện đại với màu sắc hài hòa
- Icons emoji tạo cảm giác thân thiện
- Layout responsive với 3 cột rõ ràng

### 🔧 Kiến trúc tốt
- **MVVM Pattern**: Tách biệt UI và logic nghiệp vụ
- **Design Patterns**: Decorator, Strategy, Singleton
- **Data Binding**: Tự động cập nhật UI khi data thay đổi
- **Commands**: Xử lý user actions một cách clean

### 💰 Tính toán thông minh
- Tự động tính phí vận chuyển dựa trên chiến lược được chọn
- Cập nhật real-time tổng thanh toán
- Logic miễn phí vận chuyển cho đơn hàng lớn

## Mở rộng trong tương lai

### Thêm topping mới
1. Tạo class kế thừa từ `ToppingDecorator`
2. Implement `GetDescription()` và `GetPrice()`
3. Thêm command trong `MainViewModel`

### Thêm phương thức vận chuyển mới
1. Implement `IDeliveryStrategy`
2. Thêm vào `DeliveryOptions` trong `MainViewModel`

### Thêm tính năng khác
- Lưu đơn hàng vào database
- In hóa đơn
- Quản lý menu pizza
- Hệ thống đăng nhập
- Lịch sử đơn hàng

## Yêu cầu hệ thống
- .NET 8.0 SDK
- Windows 10/11
- Visual Studio 2022 hoặc VS Code

---

**Chúc bạn coding vui vẻ! 🚀**





