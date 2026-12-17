using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class TrangDiemSoTan : Page
    {
        protected Dictionary<string, string> KhuVuc;
        protected List<XmlElement> DanhSach;
        protected List<GoiYSoTan> GoiY;
        protected string Kv;
        protected int SoNguoi = 1;

        protected void Page_Load(object sender, EventArgs e)
        {
            KhuVuc = KhoXml.TuDien("KhuVuc", "ten");
            DanhSach = KhoXml.Tim("DiemSoTan").OrderByDescending(x => x.Gt("trangThai") == "MoCua").ToList();
            Kv = Request.QueryString["kv"] ?? "";
            int n;
            if (int.TryParse(Request.QueryString["so"], out n)) SoNguoi = Math.Max(1, Math.Min(500, n));
            if (KhuVuc.ContainsKey(Kv)) GoiY = NghiepVu.GoiY(Kv, SoNguoi, 3);
        }
    }
}
