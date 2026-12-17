using System;
using System.Web.UI;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class Default : Page
    {
        /// <summary>Các cảnh báo đang hiệu lực ở dạng XML, để JavaScript trong trang đọc bằng XPath.</summary>
        protected string XmlCanhBao { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (TrangQuanLy.TaiKhoanHienTai(Context) != null) { Response.Redirect("~/QuanLy/TongQuan.aspx", true); return; }

            var kv = KhoXml.TuDien("KhuVuc", "ten");
            var doc = new XmlDocument();
            var goc = doc.AppendChild(doc.CreateElement("danhSachCanhBao"));
            foreach (var cb in NghiepVu.CanhBaoHieuLuc())
            {
                var n = (XmlElement)goc.AppendChild(doc.CreateElement("canhBao"));
                n.SetAttribute("ma", cb.Ma());
                n.SetAttribute("hieuLuc", "true");
                n.AppendChild(doc.CreateElement("loai")).InnerText = cb.Gt("loai");
                n.AppendChild(doc.CreateElement("khuVuc")).InnerText = kv[cb.Gt("maKV")];
                n.AppendChild(doc.CreateElement("capDo")).InnerText = cb.Gt("capDo");
            }
            XmlCanhBao = doc.OuterXml;
        }
    }
}
