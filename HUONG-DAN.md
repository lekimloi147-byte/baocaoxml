# Quản lý cứu trợ và sơ tán thiên tai

Đồ án môn Công nghệ XML. ASP.NET Web Forms (.NET Framework 4.8), dữ liệu lưu bằng XML. Mọi dữ liệu trong bài là mô phỏng.

## Chạy

1. Để thư mục ở nơi có đường dẫn ngắn, ví dụ `D:\CuuTroDaNang`. Windows giới hạn đường dẫn 260 ký tự nên thư mục lồng quá sâu dễ gây lỗi.
2. Mở `CuuTroDaNang.sln` bằng Visual Studio, có cài nhóm "ASP.NET and web development".
3. Nhấn **F5**. Trang mở ở `http://localhost:52080`.

Lần chạy đầu, hệ thống tự tạo dữ liệu mẫu trong `App_Data/DuLieu`.

| Vai trò | Tên đăng nhập | Mật khẩu | Làm được |
|---|---|---|---|
| Quản trị | `quantri` | `QuanTri@2026` | Tất cả |
| Cán bộ | `canbo` | `CanBo@2026` | Điều phối và nguồn lực; không vào Tài khoản, Khu vực, Công cụ XML, Nhật ký |

Sai mật khẩu 5 lần thì phải đợi 5 phút.

## Kịch bản thuyết trình, khoảng 9 phút

Trước đó: đăng nhập `quantri`, vào **Công cụ XML**, bấm **Khôi phục dữ liệu mẫu** để thời gian các cảnh báo được làm mới.

1. Trang đăng nhập: bấm "Thử cấp bão" từ 1 đến 5 để biển đổi theo.
2. Mở hai cửa sổ: một bên **Tổng quan** của quản trị, một bên trang người dân.
3. Người dân gửi yêu cầu, có trẻ em và người bệnh. Trong 10 giây, Tổng quan báo yêu cầu mới và xếp theo điểm ưu tiên.
4. Duyệt, lập phiếu, bấm "Điền theo gợi ý", lập phiếu. Kho tự trừ.
5. Bấm "Đã giao". Người dân tra cứu thấy "Hoàn thành". In phiếu.
6. Công cụ XML: tải file hàng hóa có lỗi sẵn rồi kiểm tra, hệ thống chỉ đúng từng dòng lỗi.
7. Trao đổi dữ liệu: gộp file mẫu phường gửi về, giải thích vì sao không bị trùng.
8. Chạy vài mẫu XPath. Tạo cơ sở dữ liệu, bấm "XML sang SQL", rồi "So sánh".

## Khi mất mạng thì sao

| Tình huống | Cách xử lý | Thử ở đâu |
|---|---|---|
| Người dân mất mạng, còn gọi được | Cán bộ nhập hộ, có ghi ai báo tin và cảnh báo trùng số điện thoại | Nhập hộ yêu cầu |
| Mạng của người dân chập chờn | Yêu cầu cất trong máy, tự gửi khi có mạng. Trang đã từng mở thì xem lại được bản lưu | Gửi yêu cầu |
| Cả phường mất mạng | Phường chạy web trên máy riêng, xuất file XML, chép USB về trung tâm để kiểm tra theo XSD rồi gộp | Trao đổi dữ liệu |

Mỗi yêu cầu có một `maGoc` ngẫu nhiên, không trùng giữa các máy. Nhờ đó gửi lại hay gộp nhiều lần vẫn chỉ có một yêu cầu. Khi gộp, yêu cầu nhận mã mới của trung tâm, nhưng mã phường đã cấp vẫn tra cứu được.

Cách diễn mất mạng:

1. Mở trang Gửi yêu cầu bằng Chrome hoặc Edge, đợi vài giây.
2. Nhấn F12, vào thẻ **Network**, đổi "No throttling" thành **Offline**.
3. Tải lại trang: vẫn mở được, có dòng báo "Đang mất mạng". Điền và bấm gửi: yêu cầu nằm ở "đang chờ mạng".
4. Đổi lại "No throttling": yêu cầu tự gửi trong khoảng 20 giây.

Cách diễn gộp file: vào Trao đổi dữ liệu, tải file mẫu rồi chọn lại chính file đó. File có 1 yêu cầu mới, 1 đã có và 1 nghi trùng.

Giới hạn: nơi mất cả sóng điện thoại vẫn phải cử người đến. Trình duyệt chỉ lưu trang để xem khi mất mạng nếu web chạy ở `localhost` hoặc có HTTPS.

## Kiến thức XML nằm ở đâu

| Nội dung | Vị trí |
|---|---|
| XML, 9 bảng | `App_Data/DuLieu`, bản mẫu ở `App_Data/Mau` |
| XSD, có kiểu dùng chung và khóa | `App_Data/LuocDo` |
| XSLT: bản in, phiếu, biểu đồ SVG, RSS, CAP | `App_Data/Xslt` |
| DOM, XPath, thêm, sửa, xóa | `Code/KhoXml.cs` |
| Kiểm tra hợp lệ, báo dòng lỗi | `Code/KiemTraXsd.cs` |
| Trao đổi và gộp file XML giữa các máy | `Code/GopYeuCau.cs` |
| XML và SQL Server, hai chiều | `Code/DongBoSql.cs` |
| Dịch vụ web SOAP | `DichVu.asmx` |
| RSS 2.0 | `Rss.ashx` |
| CAP 1.2, chuẩn cảnh báo quốc tế | `Cap.ashx?ma=CB001` |

## Cách tính điểm ưu tiên

Điểm = số người (tối đa 20) + trẻ em × 3 + người già × 3 + người bệnh × 5 + cấp cảnh báo của khu vực × 4 + 6 nếu cần sơ tán. Tối đa 100. Xem hàm `DiemUuTien` trong `Code/NghiepVu.cs`. Từ 30 điểm là khẩn cấp, từ 15 điểm là cao.

## Đổi SQL Server

Mặc định dùng LocalDB đi kèm Visual Studio. Muốn dùng bản khác, sửa `Data Source` trong `Web.config`, ví dụ `.` hoặc `.\SQLEXPRESS`. Phần còn lại của web không cần SQL Server. Nếu trước đây đã tạo cơ sở dữ liệu từ bản cũ, bấm "Tạo cơ sở dữ liệu" một lần nữa để thêm cột mới, dữ liệu không mất.

## Cần biết

- Bản đồ và phông chữ cần mạng. Mất mạng thì phần còn lại vẫn chạy.
- Sao lưu tự động nằm ở `App_Data/SaoLuu`, giữ 10 bản gần nhất. Muốn lấy lại: tắt web, giải nén file zip đè vào `App_Data/DuLieu`.
