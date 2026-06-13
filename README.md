# CashierSoft

Phần mềm quản lý bán hàng (POS - Point of Sale) dành cho cửa hàng bán lẻ, viết bằng C# WPF (.NET Framework). Ứng dụng hỗ trợ quét mã vạch, tính tiền, in thẻ giá, quản lý hàng hoá và thống kê doanh thu/lợi nhuận.

## Tính năng chính

- **Bán hàng / Quét mã vạch**: Quét hoặc nhập mã hàng, tự động tính tổng tiền, hiển thị danh sách hàng đã bán trong hoá đơn hiện tại.
- **Xác nhận thanh toán**: Cửa sổ xác nhận thanh toán, tính tiền thừa/trả lại cho khách.
- **Quản lý hàng hoá**:
  - Thêm hàng hoá mới (`AddGood`)
  - Sửa thông tin hàng hoá (`UpdateGood`)
  - Thay đổi số lượng hàng trong kho (`UpdateQuantum`)
  - Tìm kiếm hàng hoá theo mã hoặc tên
- **In thẻ giá**: Tạo và in thẻ giá cho hàng hoá (`PrintPriceTag`).
- **Thống kê & báo cáo**:
  - Thống kê số lượng hàng bán ra (`StatisticalWindow`)
  - Phân tích doanh thu, lợi nhuận theo ngày/khoảng thời gian (`AnalyzeStatistically`)
  - Tính doanh thu (`GetRevenue`), lợi nhuận (`GetProfit`) theo ngày hoặc khoảng thời gian
- **Âm thanh cảnh báo** khi quét mã hàng không tồn tại trong cơ sở dữ liệu.
- **Số hoá đơn tự động**: Tự sinh và lưu số hoá đơn theo ngày trong file cấu hình.

## Công nghệ sử dụng

- **Ngôn ngữ**: C#
- **Giao diện**: WPF (XAML), .NET Framework 4.5
- **Cơ sở dữ liệu**: Microsoft SQL Server (SQL Express)
- **Truy xuất dữ liệu**: LINQ to SQL (file `StoreData.dbml`)
- **IDE**: Visual Studio 2015

## Cấu trúc dự án

```
CashierSoft.sln              # Solution chứa 2 project
├── CashierSoft/              # Ứng dụng bán hàng (giao diện chính)
│   ├── MainWindow.xaml(.cs)  # Màn hình bán hàng / quét mã vạch
│   ├── AddGood.xaml(.cs)     # Thêm hàng hoá
│   ├── UpdateGood.xaml(.cs)  # Sửa hàng hoá
│   ├── UpdateQuantum.xaml(.cs)  # Cập nhật số lượng
│   ├── PayConfirm.xaml(.cs)  # Xác nhận thanh toán
│   ├── PrintPriceTag.xaml(.cs)  # In thẻ giá
│   ├── StatisticalWindow.xaml(.cs)   # Thống kê số lượng bán ra
│   ├── AnalyzeStatistically.xaml(.cs) # Phân tích doanh thu/lợi nhuận
│   └── ...
└── DatabaseAdmin/             # Lớp truy cập dữ liệu (data access layer)
    ├── Admin.cs               # Các hàm CRUD, thống kê (GetGood, AddGood, Search, GetRevenue, GetProfit, ...)
    ├── StoreData.dbml         # Sơ đồ cơ sở dữ liệu (LINQ to SQL)
    └── UpdateInfo.cs
```

### Cơ sở dữ liệu

Cơ sở dữ liệu `Store` gồm 2 bảng chính:

- `GoodsList` – thông tin hàng hoá (mã, tên, giá, số lượng, ...)
- `SoldList` – lịch sử các mặt hàng đã bán (dùng để thống kê doanh thu/lợi nhuận)

## Yêu cầu hệ thống

- Windows
- Visual Studio 2015 (hoặc mới hơn, có hỗ trợ .NET Framework 4.5)
- SQL Server / SQL Server Express
- .NET Framework 4.5

## Hướng dẫn cài đặt & chạy

1. Clone repository về máy.
2. Mở file `CashierSoft.sln` bằng Visual Studio.
3. Tạo cơ sở dữ liệu `Store` trên SQL Server theo cấu trúc trong `DatabaseAdmin/StoreData.dbml`.
4. Cập nhật connection string trong `DatabaseAdmin/App.config` để trỏ đến SQL Server của bạn (mục `StoreConnectionString`).
5. Build và chạy project `CashierSoft` (project khởi động).

## Ghi chú

- Đây là dự án cá nhân, được phát triển nhằm mục đích học tập và thực hành về WPF, LINQ to SQL.
- Giao diện và một số thông báo trong ứng dụng sử dụng tiếng Việt.
