# Quản lý cứu trợ và sơ tán thiên tai thành phố Đà Nẵng

Đồ án môn Công nghệ XML, Trường Đại học Sư phạm Kỹ thuật, Đại học Đà Nẵng.

- Giảng viên hướng dẫn: ThS. Ngô Lê Quân
- Sinh viên thực hiện: Lê Kim Lợi (nhóm trưởng), Huỳnh Ngọc Huy
- Lớp: 126CNX01
- Video: https://drive.google.com/file/d/1pPIyEDQt4ugDyYb6GUgIDYrOm2xnXWCG/view

Website ASP.NET Web Forms (.NET Framework 4.8, C#), lưu dữ liệu bằng XML. Mọi dữ liệu trong bài là mô phỏng.

## Chạy

1. Tải về và để ở đường dẫn ngắn, ví dụ `D:\CuuTroDaNang`.
2. Mở `CuuTroDaNang.sln` bằng Visual Studio, có cài nhóm "ASP.NET and web development".
3. Nhấn **F5**. Trang mở ở `http://localhost:52080`.

Không cần cài thêm gói nào. Lần chạy đầu, chương trình tự tạo `App_Data/DuLieu` từ bộ mẫu `App_Data/Mau`.

Tài khoản dùng thử, kịch bản thuyết trình và vị trí từng phần kiến thức XML nằm trong [HUONG-DAN.md](HUONG-DAN.md).

## Cấu trúc

| Thư mục | Nội dung |
|---|---|
| `CuuTroDaNang/App_Data/LuocDo` | Lược đồ XSD |
| `CuuTroDaNang/App_Data/Mau` | 9 file XML dữ liệu mẫu |
| `CuuTroDaNang/App_Data/Xslt` | Các bản XSLT: in, biểu đồ, RSS, CAP |
| `CuuTroDaNang/Code` | Xử lý XML, kiểm tra XSD, đồng bộ SQL, nghiệp vụ |
| `CuuTroDaNang/QuanLy` | Các trang quản lý |
| `CuuTroDaNang/*.aspx` | Các trang dành cho người dân |
