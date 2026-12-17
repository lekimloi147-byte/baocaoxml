using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class TraCuu : Page
    {
        protected XmlElement Yc;
        protected string Loi, TenKV;
        protected bool Moi;
        protected int Buoc;
        protected List<GoiYSoTan> GoiY = new List<GoiYSoTan>();

        protected void Page_Load(object sender, EventArgs e)
        {
            string ma = null, sdt = null;
            if (IsPostBack) { ma = Request.Form["ma"]; sdt = Request.Form["sdt"]; }
            else if (Request.QueryString["moi"] == "1" && Session["traCuu"] != null)
            {
                var s = ((string)Session["traCuu"]).Split('|');
                ma = s[0]; sdt = s[1]; Moi = true;
            }
            if (ma == null) return;

            ma = ma.Trim().ToUpperInvariant();
            sdt = NghiepVu.ChuanSdt(sdt);
            Yc = KhoXml.Lay("YeuCau", ma);
            // Mã do phường cấp có thể khác mã ở trung tâm sau khi gộp file
            if (Yc == null || Yc.Gt("sdt") != sdt) Yc = GopYeuCau.TimTheoMaCu(ma, sdt);
            if (Yc == null)
            {
                // Không nói rõ sai mã hay sai số điện thoại để tránh bị dò tìm
                Yc = null; Moi = false;
                Loi = "Không tìm thấy yêu cầu nào khớp với mã và số điện thoại này.";
                return;
            }
            TenKV = KhoXml.Lay("KhuVuc", Yc.Gt("maKV")).Gt("ten");
            Buoc = Math.Max(0, Array.IndexOf(new[] { "ChoDuyet", "DaDuyet", "DangGiao", "HoanThanh" }, Yc.Gt("trangThai")));
            if (Buoc < 3) GoiY = NghiepVu.GoiY(Yc.Gt("maKV"), Yc.So("soNguoi"), 2);
        }
    }
}
