using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class TongQuan : TrangQuanLy
    {
        protected TinhHinh Th;
        protected List<XmlElement> CanXuLy;
        protected Dictionary<string, string> KhuVuc;
        protected string BieuDoTrangThai, BieuDoKhuVuc, BieuDoHang;
        Dictionary<string, int> cap;

        protected int Diem(XmlElement y) { return NghiepVu.DiemUuTien(y, cap); }

        protected void Page_Load(object sender, EventArgs e)
        {
            Th = TinhHinh.Lay();
            cap = NghiepVu.CapTheoKhuVuc();
            KhuVuc = KhoXml.TuDien("KhuVuc", "ten");
            var yc = KhoXml.Tim("YeuCau");
            CanXuLy = yc.Where(y => y.Gt("trangThai") == "ChoDuyet" || y.Gt("trangThai") == "DaDuyet").OrderByDescending(Diem).Take(5).ToList();

            BieuDoTrangThai = Ve("BieuDoTron", "Yêu cầu theo trạng thái", "yêu cầu",
                new[] { "ChoDuyet", "DaDuyet", "DangGiao", "HoanThanh", "TuChoi" }.Select(t => new[] { NghiepVu.Nhan(t), yc.Count(y => y.Gt("trangThai") == t).ToString(CultureInfo.InvariantCulture), "m-" + NghiepVu.Lop(t) }));

            BieuDoKhuVuc = Ve("BieuDoCot", "Số người cần giúp theo khu vực", "người",
                yc.Where(y => y.Gt("trangThai") != "HoanThanh" && y.Gt("trangThai") != "TuChoi").GroupBy(y => y.Gt("maKV"))
                  .Select(g => new { Ten = KhuVuc[g.Key], N = g.Sum(y => y.So("soNguoi")) }).OrderByDescending(x => x.N).Take(6)
                  .Select(x => new[] { x.Ten, x.N.ToString(CultureInfo.InvariantCulture), "" }));

            var hang = KhoXml.Tim("HangHoa").ToDictionary(h => h.Ma(), h => h.Gt("ten"));
            BieuDoHang = Ve("BieuDoCot", "Hàng đã cấp phát", "",
                KhoXml.Tim("PhieuCap", "trangThai!='DaHuy'").SelectMany(p => p.SelectNodes("chiTiet/dong").Cast<XmlElement>()).GroupBy(d => d.GetAttribute("maHang"))
                  .Select(g => new { Ten = hang[g.Key], N = g.Sum(d => int.Parse(d.GetAttribute("soLuong"), CultureInfo.InvariantCulture)) }).OrderByDescending(x => x.N).Take(6)
                  .Select(x => new[] { x.Ten.Length > 22 ? x.Ten.Substring(0, 21) + "…" : x.Ten, x.N.ToString(CultureInfo.InvariantCulture), "hai" }));
        }

        /// <summary>Đổi số liệu thành XML rồi để XSLT vẽ ra SVG.</summary>
        static string Ve(string xslt, string ten, string donVi, IEnumerable<string[]> mucs)
        {
            var doc = new XmlDocument();
            var goc = (XmlElement)doc.AppendChild(doc.CreateElement("thongKe"));
            goc.SetAttribute("ten", ten);
            goc.SetAttribute("donVi", donVi);
            foreach (var m in mucs)
            {
                var n = (XmlElement)goc.AppendChild(doc.CreateElement("muc"));
                n.SetAttribute("nhan", m[0]); n.SetAttribute("giaTri", m[1]); n.SetAttribute("lop", m[2]);
            }
            return goc.HasChildNodes ? Xslt.Doi(xslt, doc) : "<p class=\"trong\">Chưa có số liệu.</p>";
        }
    }
}
