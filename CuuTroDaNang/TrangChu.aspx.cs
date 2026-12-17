using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class TrangChu : Page
    {
        protected List<XmlElement> CanhBao, DiemMo;
        protected Dictionary<string, string> KhuVuc;
        protected int CapCao, ConCho, DaHoTro;

        protected void Page_Load(object sender, EventArgs e)
        {
            CanhBao = NghiepVu.CanhBaoHieuLuc();
            CapCao = CanhBao.Count == 0 ? 0 : CanhBao[0].So("capDo");
            DiemMo = KhoXml.Tim("DiemSoTan", "trangThai='MoCua'");
            ConCho = DiemMo.Sum(x => x.So("sucChua") - x.So("soNguoi"));
            DaHoTro = KhoXml.Tim("YeuCau", "trangThai='HoanThanh'").Count;
            KhuVuc = KhoXml.TuDien("KhuVuc", "ten");
        }
    }
}
