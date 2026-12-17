using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class QLYeuCau : TrangQuanLy
    {
        protected string Tt = "";
        protected List<XmlElement> TatCa, DanhSach, PhieuCuaXem;
        protected Dictionary<string, string> KhuVuc;
        protected List<GoiYSoTan> GoiY;
        protected XmlElement Xem;
        Dictionary<string, int> cap;

        protected int Diem(XmlElement y) { return NghiepVu.DiemUuTien(y, cap); }
        protected int Dem(string tt) { return tt == "" ? TatCa.Count : TatCa.Count(y => y.Gt("trangThai") == tt); }

        // Nạp sau khi xử lý nút bấm để luôn hiện dữ liệu mới nhất
        protected override void OnPreRender(EventArgs e)
        {
            Tt = Request.QueryString["tt"] ?? "";
            if (NghiepVu.Nhan(Tt) == Tt) Tt = "";
            cap = NghiepVu.CapTheoKhuVuc();
            KhuVuc = KhoXml.TuDien("KhuVuc", "ten");
            TatCa = KhoXml.Tim("YeuCau");
            DanhSach = TatCa.Where(y => Tt == "" || y.Gt("trangThai") == Tt)
                .OrderBy(y => y.Gt("trangThai") == "HoanThanh" || y.Gt("trangThai") == "TuChoi").ThenByDescending(Diem).ToList();
            Xem = KhoXml.Lay("YeuCau", Request.QueryString["xem"]);
            if (Xem != null)
            {
                GoiY = NghiepVu.GoiY(Xem.Gt("maKV"), Xem.So("soNguoi"), 2);
                PhieuCuaXem = KhoXml.Tim("PhieuCap", "maYC=" + KhoXml.Chuoi(Xem.Ma()));
            }
            base.OnPreRender(e);
        }

        protected override void XuLy(string viec, string khoa)
        {
            string ve = "YeuCau.aspx" + (Request.QueryString["tt"] != null ? "?tt=" + Uri.EscapeDataString(Request.QueryString["tt"]) : "");
            if (viec == "duyet")
            {
                KhoXml.GiaoDich(p =>
                {
                    if (p.Lay("YeuCau", khoa).Gt("trangThai") != "ChoDuyet") throw new LoiDuLieu("Yêu cầu " + khoa + " đã được người khác xử lý.");
                    p.Dat("YeuCau", khoa, "trangThai", "DaDuyet");
                    NghiepVu.GhiNhatKy(p, TenDN, "Duyệt yêu cầu", khoa);
                });
                Xong("Đã duyệt " + khoa + ". Bước tiếp theo là lập phiếu cấp phát.", ve);
            }
            else if (viec == "tuChoi")
            {
                string lyDo = F("lyDo");
                if (lyDo == "") throw new LoiDuLieu("Hãy nhập lý do từ chối để người gửi biết.");
                KhoXml.GiaoDich(p =>
                {
                    if (p.Lay("YeuCau", khoa).Gt("trangThai") != "ChoDuyet") throw new LoiDuLieu("Yêu cầu " + khoa + " đã được người khác xử lý.");
                    p.Sua("YeuCau", khoa, new Dictionary<string, string> { { "trangThai", "TuChoi" }, { "ghiChu", lyDo } });
                    NghiepVu.GhiNhatKy(p, TenDN, "Từ chối yêu cầu", khoa + ": " + lyDo);
                });
                Xong("Đã từ chối " + khoa + ".", ve);
            }
        }
    }
}
