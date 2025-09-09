# ProductManagementApp

ASP.NET Core MVC (net8.0) đọc dữ liệu sản phẩm từ file text `Data/products.txt` và hiển thị ở `/Products`.

## Yêu cầu
- .NET SDK 8.0 (LTS)
- Visual Studio 2022 (17.8+) hoặc Visual Studio Code + C# Dev Kit

## Chạy nhanh
```bash
dotnet restore
dotnet run
# Mở trình duyệt tới: https://localhost:5001/Products (hoặc http://localhost:5000/Products)
```
> Nếu cổng khác, xem thông báo trong console.

## Cấu trúc
- `Models/Product.cs` — model sản phẩm
- `Data/ProductDataAccess.cs` — đọc `Data/products.txt`
- `Controllers/ProductsController.cs` — controller MVC
- `Views/Products/Index.cshtml`, `Details.cshtml` — view hiển thị
- `Views/Shared/_Layout.cshtml` — layout (Bootstrap 5)

## Ghi chú
- Định dạng mỗi dòng trong `products.txt`: `Id,Name,Price,Category,ReleaseDate`
- Price dùng dấu chấm làm phân tách thập phân (invariant culture).