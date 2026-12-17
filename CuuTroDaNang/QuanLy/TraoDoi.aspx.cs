using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class TraoDoi : TrangQuanLy
    {
        protected Dictionary<string, string> KhuVuc;
        protected List<XmlElement> ChuaXuLy;
        protected List<LoiXml> LoiFile;
        protected List<GopYeuCau.Dong> Dongs;
        protected string TenFile;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            Form.Enctype = "multipart/form-data";
        }

        protected override void OnPreRender(EventArgs e)
        {
            KhuVuc = KhoXml.TuDien("KhuVuc", "ten");
            ChuaXuLy = KhoXml.Tim("YeuCau", "trangThai='ChoDuyet' or trangThai='DaDuyet'");
            base.OnPreRender(e);
        }

        protected override void XuLy(string viec, string khoa)
        {
            if (viec == "xem")
            {
                Session.Remove("goiXml");
                string xml = DocFileXml("fileXml", out TenFile);
                var loi = KiemTraXsd.KiemTra("YeuCau", xml);
                if (loi.Count > 0) { LoiFile = loi; return; }
                Session["goiXml"] = new[] { TenFile, xml };      // giữ lại để bước gộp không phải chọn file lần nữa
                Dongs = GopYeuCau.PhanTich(KhoXml.TuChuoi(xml));
            }
            else if (viec == "gop")
            {
                var goi = Session["goiXml"] as string[];
                if (goi == null) throw new LoiDuLieu("Hãy chọn và kiểm tra file trước khi gộp.");
                TenFile = goi[0];
                var file = KhoXml.TuChuoi(goi[1]);
                try
                {
                    int n = GopYeuCau.Gop(file, Request.Form.GetValues("chon") ?? new string[0], TenDN, TenFile);
                    Session.Remove("goiXml");
                    Xong("Đã gộp " + n + " yêu cầu từ " + TenFile + ".", "YeuCau.aspx?tt=ChoDuyet");
                }
                catch (LoiDuLieu) { Dongs = GopYeuCau.PhanTich(file); throw; }
            }
        }
    }
}
