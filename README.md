# Website Apple · Aura

Bản thực hành Lập trình web xây dựng bằng React, Vite và React Router (frontend) kết hợp ASP.NET Core Web API, Entity Framework Core và SQL Server (backend). Giao diện, hình ảnh và dữ liệu sản phẩm mẫu được chọn từ đồ án Website Apple (Aura).

## Cấu trúc thư mục

```text
.
├── src/            Frontend React (Vite)
├── public/         Ảnh sản phẩm, favicon
└── backend/
    └── AuraApi/    Backend ASP.NET Core Web API
```

## Chạy frontend

Yêu cầu Node.js 20 trở lên.

```bash
npm ci
npm run dev
```

| Trang | URL |
| --- | --- |
| Trang chủ | [http://localhost:3000](http://localhost:3000) |
| Sản phẩm | [http://localhost:3000/products](http://localhost:3000/products) |
| Giới thiệu | [http://localhost:3000/about-us](http://localhost:3000/about-us) |
| Quản lý sản phẩm (gọi API) | [http://localhost:3000/admin/products](http://localhost:3000/admin/products) |
| Đăng ký | [http://localhost:3000/register](http://localhost:3000/register) |
| Đăng nhập | [http://localhost:3000/login](http://localhost:3000/login) |
| Tài khoản | [http://localhost:3000/account](http://localhost:3000/account) |

Bấm **Giới thiệu** trong menu ở trang chủ, sau đó tải lại trang hoặc mở `/about-us` trực tiếp trong tab mới. Cả hai cách đều hiển thị trang Giới thiệu. `BrowserRouter` chọn trang theo URL và Vite ở chế độ SPA phục vụ `index.html` khi mở trực tiếp đường dẫn.

Chạy `npm run build` để tạo bản build trong `dist/`.

Địa chỉ API mặc định là `http://localhost:5080/api`. Muốn đổi, đặt `VITE_API_URL` trong `.env.local` rồi khởi động lại Vite. Dùng cùng hostname cho hai ứng dụng và khai báo đúng origin của frontend trong `Cors:AllowedOrigins` để trình duyệt gửi cookie.

## Chạy backend (ASP.NET Core + EF Core)

Yêu cầu: .NET SDK 10 (kiểm tra bằng `dotnet --version`) và một SQL Server đang chạy (SQL Server Express, Developer hoặc LocalDB).

```bash
cd backend/AuraApi

# 1. Sửa chuỗi kết nối "DefaultConnection" trong appsettings.json cho khớp máy của bạn
# 2. Cài công cụ dotnet-ef (chỉ làm một lần)
dotnet tool install --global dotnet-ef --version 10.0.15

# 3. Áp dụng các migration có sẵn
dotnet restore
dotnet ef database update

# 4. Chạy API tại http://localhost:5080
dotnet run
```

`InitialCreate` tạo bảng sản phẩm và thông số cùng bốn sản phẩm mẫu. `AddUsers` tạo bảng người dùng và chỉ mục email duy nhất. Database mặc định của nhánh nộp là `AuraPractice3`. Khi thay đổi model, chạy `dotnet ef migrations add TenThayDoi` rồi `dotnet ef database update`. [Migration trong EF Core](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)

Các gói NuGet đã được khai báo sẵn trong `AuraApi.csproj`. Nếu tự tạo project mới, cài bằng:

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
```

### Chuỗi kết nối thường gặp

| Trường hợp | ConnectionStrings:DefaultConnection |
| --- | --- |
| SQL Server mặc định, đăng nhập Windows | `Server=localhost;Database=AuraPractice3;Trusted_Connection=True;TrustServerCertificate=True;` |
| SQL Server Express (giá trị trong JSON) | `Server=.\\SQLEXPRESS;Database=AuraPractice3;Trusted_Connection=True;TrustServerCertificate=True;` |

Cũng có thể đặt biến môi trường `ConnectionStrings__DefaultConnection` để chọn instance và database khi chạy API hoặc EF CLI.

### Các endpoint

| Phương thức | URL | Mô tả | Mã trả về |
| --- | --- | --- | --- |
| GET | `/api/products` | Danh sách sản phẩm (có thể lọc `?category=Mac`) | 200 |
| GET | `/api/products/{id}` | Một sản phẩm | 200, 404 |
| POST | `/api/products` | Thêm sản phẩm | 201, 400, 409 |
| PUT | `/api/products/{id}` | Cập nhật sản phẩm | 200, 400, 404, 409 |
| DELETE | `/api/products/{id}` | Xóa sản phẩm | 204, 404 |
| POST | `/api/auth/register` | Đăng ký bằng email và mật khẩu | 201, 400, 409 |
| POST | `/api/auth/login` | Kiểm tra thông tin và cấp cookie phiên | 200, 400, 401 |
| GET | `/api/auth/me` | Đọc hồ sơ theo cookie hiện tại | 200, 401 |
| DELETE | `/api/auth/session` | Đăng xuất và xóa cookie | 204 |

Có thể thử nhanh bằng file `backend/AuraApi/AuraApi.http` (Visual Studio hoặc VS Code với REST Client).

## Thử luồng đăng ký và đăng nhập

1. Chạy API và Vite trong hai terminal. Mở `/register`, nhập email và mật khẩu dài 8–128 ký tự. API chuẩn hóa email để kiểm tra trùng và dùng `PasswordHasher<AppUser>` trước khi lưu vào SQL Server.
2. Sau khi đăng ký, trang đăng nhập điền sẵn email. Đăng nhập với mật khẩu vừa tạo. API truy vấn bảng `Users`, kiểm tra hash, cấp cookie HttpOnly và trả về `id`, `email`.
3. Tại `/account`, tải lại trang. React Context đọc hồ sơ từ khóa `aura.profile` trong localStorage và xác minh lại với `GET /api/auth/me` trước khi hiển thị tài khoản.
4. Bấm **Đăng xuất**, sau đó mở lại `/account`. Ứng dụng xóa hồ sơ lưu trong trình duyệt và chuyển về trang đăng nhập.

## Mã nguồn

- `index.html` chứa tài liệu HTML của ứng dụng. JSX của trang chủ nằm tại `src/pages/HomePage.jsx` và CSS tương ứng nằm tại `src/styles/home.css`.
- `src/main.jsx` khởi tạo `BrowserRouter`. `src/App.jsx` khai báo các tuyến và `src/components/SiteLayout.jsx` chứa menu dùng chung.
- `src/pages/ProductsPage.jsx` và `src/pages/AboutPage.jsx` triển khai hai trang còn lại.
- `src/api/http.js` tạo instance Axios dùng chung; `src/api/productsApi.js` gói bốn phương thức GET, POST, PUT, DELETE.
- `src/pages/ManageProductsPage.jsx` là trang gọi API: xem danh sách, thêm, sửa, xóa sản phẩm.
- `backend/AuraApi/Program.cs` đăng ký controller, DbContext, CORS. `Controllers/ProductsController.cs` chứa các endpoint, `Data/AppDbContext.cs` cấu hình EF Core, `Models/` là các entity, `Dtos/` là dữ liệu vào/ra của API.

## Nhánh nộp bài

Nhánh `codex/bai-thuc-hanh-3` kế thừa `bai-thuc-hanh-2` và thêm luồng tài khoản. Sau khi clone repository, chạy `git switch codex/bai-thuc-hanh-3` để mở bản nộp.
