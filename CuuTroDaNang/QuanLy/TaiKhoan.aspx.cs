using System.Collections.Generic;

namespace CuuTroDaNang
{
    public partial class QLTaiKhoan : TrangDanhMuc
    {
        protected override bool ChiQuanTri { get { return true; } }
        public override string TenBang { get { return "TaiKhoan"; } }
        public override string MoTa { get { return "Mật khẩu chỉ lưu dạng băm nên không xem lại được, chỉ đặt lại được."; } }
        public override bool CoIn { get { return false; } }
        public override O[] Os
        {
            get
            {
                return new[]
                {
                    new O("tenDangNhap", "Tên đăng nhập") { GoiY = "Chữ thường không dấu, số, dấu chấm hoặc gạch dưới" },
                    new O("hoTen", "Họ tên"),
                    new O("vaiTro", "Vai trò") { Chon = () => O.Ds("CanBo", "QuanTri"), Hien = e => TheTrangThai(e.Gt("vaiTro")) },
                    new O("trangThai", "Trạng thái") { Chon = () => O.Ds("HoatDong", "Khoa") },
                    new O("matKhauMoi", "Mật khẩu") { Loai = "password", BatBuoc = false, TrenBang = false, Rong = true, GoiY = "Ít nhất 8 ký tự. Khi sửa, để trống nếu giữ mật khẩu cũ." },
                };
            }
        }

        protected override void KiemTraThem(Dictionary<string, string> v, string ma)
        {
            // Lấy nguyên văn, không cắt khoảng trắng, để khớp với lúc đăng nhập
            string mk = Request.Unvalidated.Form["f_matKhauMoi"] ?? "";
            v.Remove("matKhauMoi");
            foreach (var tk in KhoXml.Tim("TaiKhoan", "tenDangNhap=" + KhoXml.Chuoi(v["tenDangNhap"])))
                if (tk.Ma() != ma) throw new LoiDuLieu("Tên đăng nhập \"" + v["tenDangNhap"] + "\" đã có người dùng.");
            if (ma == NguoiDung.Ma() && (v["vaiTro"] != "QuanTri" || v["trangThai"] != "HoatDong" || v["tenDangNhap"] != TenDN))
                throw new LoiDuLieu("Bạn không thể tự đổi tên đăng nhập, hạ quyền hoặc khóa tài khoản đang dùng.");
            if (ma == "" || mk != "")
            {
                MatKhau.KiemTraDoManh(mk);
                v["muoi"] = MatKhau.TaoMuoi();
                v["matKhauBam"] = MatKhau.Bam(mk, v["muoi"]);
            }
        }

        protected override void TruocKhiXoa(PhienXml p, string ma)
        {
            if (ma == NguoiDung.Ma()) throw new LoiDuLieu("Bạn không thể xóa tài khoản đang dùng.");
        }
    }
}
