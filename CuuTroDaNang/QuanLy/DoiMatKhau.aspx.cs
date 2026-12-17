using System.Collections.Generic;

namespace CuuTroDaNang
{
    public partial class DoiMatKhau : TrangQuanLy
    {
        protected override void XuLy(string viec, string khoa)
        {
            if (viec != "doi") return;
            string cu = Request.Unvalidated.Form["cu"] ?? "", moi = Request.Unvalidated.Form["moi"] ?? "";
            if (cu.Length > 100 || !MatKhau.Dung(cu, NguoiDung.Gt("muoi"), NguoiDung.Gt("matKhauBam"))) throw new LoiDuLieu("Mật khẩu hiện tại không đúng.");
            MatKhau.KiemTraDoManh(moi);
            if (moi != Request.Unvalidated.Form["lai"]) throw new LoiDuLieu("Hai lần nhập mật khẩu mới không giống nhau.");
            string muoi = MatKhau.TaoMuoi(), bam = MatKhau.Bam(moi, muoi);
            KhoXml.GiaoDich(p =>
            {
                p.Sua("TaiKhoan", NguoiDung.Ma(), new Dictionary<string, string> { { "muoi", muoi }, { "matKhauBam", bam } });
                NghiepVu.GhiNhatKy(p, TenDN, "Đổi mật khẩu", NguoiDung.Ma());
            });
            Xong("Đã đổi mật khẩu.");
        }
    }
}
