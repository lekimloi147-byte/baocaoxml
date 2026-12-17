using System;
using System.Linq;

namespace CuuTroDaNang
{
    public enum Kieu { Chu, So, ThapPhan, DungSai, NgayGio }

    /// <summary>Một trường dữ liệu: tương ứng một thẻ con trong XML và một cột trong SQL.</summary>
    public class Truong
    {
        public string Ten;
        public Kieu Kieu;
        public int DoDai;
        /// <summary>Tên bảng mà trường này tham chiếu tới (khóa ngoại), null nếu không có.</summary>
        public string ThamChieu;
        /// <summary>Giá trị mặc định trong SQL, cho trường được bổ sung về sau.</summary>
        public string MacDinhSql;

        public Truong(string ten, Kieu kieu = Kieu.Chu, int doDai = 150, string thamChieu = null)
        {
            Ten = ten; Kieu = kieu; DoDai = thamChieu == null ? doDai : 10; ThamChieu = thamChieu;
        }
    }

    public class Bang
    {
        public string Ten, Nut, TienTo, TieuDe;
        public Truong[] Truongs;
        public string Goc { get { return "danhSach" + Ten; } }

        public Bang(string ten, string tieuDe, string nut, string tienTo, params Truong[] truongs)
        {
            Ten = ten; TieuDe = tieuDe; Nut = nut; TienTo = tienTo; Truongs = truongs;
        }
    }

    /// <summary>Mô tả cấu trúc các bảng, dùng chung cho phần XML và phần đồng bộ SQL.</summary>
    public static class LuocDo
    {
        // Thứ tự: bảng được tham chiếu đứng trước, để chèn vào SQL không vướng khóa ngoại.
        public static readonly Bang[] TatCa =
        {
            new Bang("KhuVuc", "Khu vực", "khuVuc", "KV",
                new Truong("ten"), new Truong("viDo", Kieu.ThapPhan), new Truong("kinhDo", Kieu.ThapPhan)),
            new Bang("TaiKhoan", "Tài khoản", "taiKhoan", "TK",
                new Truong("tenDangNhap", Kieu.Chu, 30), new Truong("hoTen"), new Truong("vaiTro", Kieu.Chu, 20),
                new Truong("trangThai", Kieu.Chu, 20), new Truong("muoi", Kieu.Chu, 64), new Truong("matKhauBam", Kieu.Chu, 128)),
            new Bang("TinhNguyenVien", "Tình nguyện viên", "tinhNguyenVien", "TNV",
                new Truong("hoTen"), new Truong("gioiTinh", Kieu.Chu, 10), new Truong("sdt", Kieu.Chu, 10),
                new Truong("maKV", thamChieu: "KhuVuc"), new Truong("kyNang", Kieu.Chu, 1000), new Truong("trangThai", Kieu.Chu, 20)),
            new Bang("CanhBao", "Cảnh báo thiên tai", "canhBao", "CB",
                new Truong("loai", Kieu.Chu, 30), new Truong("tieuDe"), new Truong("noiDung", Kieu.Chu, 1000), new Truong("capDo", Kieu.So),
                new Truong("maKV", thamChieu: "KhuVuc"), new Truong("batDau", Kieu.NgayGio), new Truong("ketThuc", Kieu.NgayGio),
                new Truong("hieuLuc", Kieu.DungSai), new Truong("nguoiTao", thamChieu: "TaiKhoan")),
            new Bang("DiemSoTan", "Điểm sơ tán", "diemSoTan", "ST",
                new Truong("ten"), new Truong("diaChi"), new Truong("maKV", thamChieu: "KhuVuc"), new Truong("sucChua", Kieu.So),
                new Truong("soNguoi", Kieu.So), new Truong("viDo", Kieu.ThapPhan), new Truong("kinhDo", Kieu.ThapPhan),
                new Truong("sdt", Kieu.Chu, 10), new Truong("trangThai", Kieu.Chu, 20)),
            new Bang("HangHoa", "Hàng cứu trợ", "hangHoa", "HH",
                new Truong("ten"), new Truong("nhom", Kieu.Chu, 30), new Truong("donVi"), new Truong("tonKho", Kieu.So),
                new Truong("nguongBao", Kieu.So), new Truong("dinhMuc", Kieu.ThapPhan)),
            new Bang("YeuCau", "Yêu cầu cứu trợ", "yeuCau", "YC",
                new Truong("hoTen"), new Truong("sdt", Kieu.Chu, 10), new Truong("maKV", thamChieu: "KhuVuc"), new Truong("diaChi"),
                new Truong("soNguoi", Kieu.So), new Truong("treEm", Kieu.So), new Truong("nguoiGia", Kieu.So), new Truong("nguoiBenh", Kieu.So),
                new Truong("nhuCau"), new Truong("ngayGui", Kieu.NgayGio), new Truong("trangThai", Kieu.Chu, 20), new Truong("ghiChu", Kieu.Chu, 1000),
                new Truong("nguon", Kieu.Chu, 20) { MacDinhSql = "N'Web'" }, new Truong("maGoc", Kieu.Chu, 32) { MacDinhSql = "LOWER(REPLACE(CONVERT(NVARCHAR(36), NEWID()), '-', ''))" }),
            new Bang("PhieuCap", "Phiếu cấp phát", "phieuCap", "PC",
                new Truong("maYC", thamChieu: "YeuCau"), new Truong("maTNV", thamChieu: "TinhNguyenVien"),
                new Truong("nguoiLap", thamChieu: "TaiKhoan"), new Truong("ngayLap", Kieu.NgayGio), new Truong("trangThai", Kieu.Chu, 20)),
            new Bang("NhatKy", "Nhật ký thao tác", "nhatKy", "NK",
                new Truong("thoiGian", Kieu.NgayGio), new Truong("taiKhoan"), new Truong("hanhDong"), new Truong("noiDung", Kieu.Chu, 1000)),
        };

        public static Bang Lay(string ten)
        {
            var b = TatCa.FirstOrDefault(x => x.Ten == ten);
            if (b == null) throw new LoiDuLieu("Không có bảng dữ liệu: " + ten);
            return b;
        }
    }

    /// <summary>Lỗi nghiệp vụ, nội dung hiển thị được cho người dùng.</summary>
    public class LoiDuLieu : Exception
    {
        public LoiDuLieu(string thongBao) : base(thongBao) { }
    }
}
