using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class TrangCanhBao : Page
    {
        protected List<XmlElement> DanhSach;
        protected Dictionary<string, string> KhuVuc;

        protected void Page_Load(object sender, EventArgs e)
        {
            KhuVuc = KhoXml.TuDien("KhuVuc", "ten");
            DanhSach = NghiepVu.CanhBaoHieuLuc();
            // Thêm các cảnh báo đã kết thúc ở cuối để tham khảo
            DanhSach.AddRange(KhoXml.Tim("CanhBao").Where(x => x.Ngay("batDau") <= DateTime.Now && !NghiepVu.DangHieuLuc(x)).OrderByDescending(x => x.Ngay("ketThuc")).Take(10));
        }
    }
}
