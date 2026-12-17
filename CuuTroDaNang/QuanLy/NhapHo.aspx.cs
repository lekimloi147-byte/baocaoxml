using System;
using System.Collections.Specialized;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class NhapHo : TrangQuanLy
    {
        protected XmlElement Trung;

        /// <summary>Giữ nguyên qua các lần gửi lại form, để bấm hai lần cũng chỉ có một yêu cầu.</summary>
        protected string MaGoc
        {
            get { string m = Request.Form["maGoc"]; return m != null && Regex.IsMatch(m, "^[0-9a-f]{32}\\z") ? m : NghiepVu.MaGocMoi(); }
        }

        protected override void XuLy(string viec, string khoa)
        {
            if (viec != "nhapHo") return;
            string nguon = F("nguon"), nguoiBao = F("nguoiBao");
            if (!NghiepVu.NguonNhapHo.Contains(nguon)) throw new LoiDuLieu("Hãy chọn ai là người báo tin.");
            if (nguoiBao.Length > 80) throw new LoiDuLieu("Tên người báo quá dài.");

            var giong = NghiepVu.YeuCauCungSdt(F("sdt"));
            if (giong != null && giong.Gt("maGoc") != MaGoc && F("vanLuu") != giong.Ma()) { Trung = giong; return; }

            var f = new NameValueCollection(Request.Form);
            if (nguoiBao != "") f["ghiChu"] = ("Người báo: " + nguoiBao + ". " + F("ghiChu")).Trim();
            string ma = NghiepVu.TaoYeuCau(f, nguon, MaGoc, DateTime.Now, TenDN);
            Xong("Đã lưu " + ma + ". Hãy đọc mã này cho người báo để họ tra cứu sau.", "YeuCau.aspx?xem=" + ma);
        }
    }
}
