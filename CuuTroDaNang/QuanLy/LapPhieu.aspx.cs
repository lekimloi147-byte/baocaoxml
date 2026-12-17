using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class LapPhieu : TrangQuanLy
    {
        protected XmlElement Yc;
        protected string TenKV;
        protected Dictionary<string, string> KhuVuc;
        protected List<XmlElement> HangHoa, TinhNguyenVien;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            Yc = KhoXml.Lay("YeuCau", Request.QueryString["yc"]);
            if (Yc == null || (!IsPostBack && Yc.Gt("trangThai") != "DaDuyet")) { Response.Redirect("YeuCau.aspx", true); return; }
            KhuVuc = KhoXml.TuDien("KhuVuc", "ten");
            TenKV = KhuVuc[Yc.Gt("maKV")];
            HangHoa = KhoXml.Tim("HangHoa");
            // Người cùng khu vực với nơi nhận được xếp lên đầu
            TinhNguyenVien = KhoXml.Tim("TinhNguyenVien", "trangThai='SanSang'").OrderByDescending(t => t.Gt("maKV") == Yc.Gt("maKV")).ToList();
        }

        protected int GoiYSoLuong(XmlElement h) { return (int)Math.Ceiling(h.Thuc("dinhMuc") * Yc.So("soNguoi")); }

        /// <summary>Mặt hàng có đúng với nhu cầu người dân đã chọn không.</summary>
        protected bool HopNhuCau(XmlElement h)
        {
            string can = Yc.Gt("nhuCau"), nhom = h.Gt("nhom"), ten = h.Gt("ten").ToLower();
            return (can.Contains("Nước uống") && nhom == "Nước uống") || (can.Contains("Lương thực") && nhom == "Lương thực")
                || (can.Contains("Thuốc men") && nhom == "Y tế") || (can.Contains("Áo phao") && nhom == "Cứu sinh") || (can.Contains("Chăn màn") && ten.Contains("chăn"));
        }

        protected override void XuLy(string viec, string khoa)
        {
            if (viec != "lap") return;
            var hang = new Dictionary<string, int>();
            foreach (var h in HangHoa)
            {
                string s = F("sl_" + h.Ma());
                if (s == "" || s == "0") continue;
                int n;
                if (!int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out n) || n > 100000) throw new LoiDuLieu("Số lượng " + h.Gt("ten") + " không hợp lệ.");
                hang[h.Ma()] = n;
            }
            string ma = NghiepVu.LapPhieu(Yc.Ma(), F("maTNV"), NguoiDung.Ma(), TenDN, hang);
            Xong("Đã lập phiếu " + ma + " và trừ kho.", "PhieuCap.aspx");
        }
    }
}
