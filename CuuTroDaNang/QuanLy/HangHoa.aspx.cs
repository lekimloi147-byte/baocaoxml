using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class QLHangHoa : TrangDanhMuc
    {
        public override string TenBang { get { return "HangHoa"; } }
        public override string MoTa { get { return "Hàng chạm ngưỡng báo được tô đỏ để kịp nhập thêm."; } }
        public override string LoaiLoc { get { return "nhom"; } }
        public override O[] Os
        {
            get
            {
                return new[]
                {
                    new O("ten", "Tên hàng") { Rong = true },
                    new O("nhom", "Nhóm") { Chon = () => O.Ds("Nước uống", "Lương thực", "Y tế", "Cứu sinh", "Sinh hoạt") },
                    new O("donVi", "Đơn vị") { GoiY = "Ví dụ: thùng, kg, chiếc" },
                    new O("tonKho", "Tồn kho") { Loai = "number", MacDinh = "0", Hien = TonKho },
                    new O("nguongBao", "Ngưỡng báo") { Loai = "number", MacDinh = "50", GoiY = "Còn từ mức này trở xuống sẽ cảnh báo" },
                    new O("dinhMuc", "Định mức mỗi người") { Loai = "number", MacDinh = "0", TrenBang = false, GoiY = "Dùng để gợi ý số lượng khi lập phiếu, ví dụ 0.25" },
                };
            }
        }

        static string TonKho(XmlElement e)
        {
            int ton = e.So("tonKho"), nguong = e.So("nguongBao");
            return ton <= nguong ? "<span class=\"the-nho do\">" + ton + " sắp hết</span>" : ton.ToString(CultureInfo.InvariantCulture);
        }

        public override string NutThem(XmlElement e)
        {
            return "<button type=\"button\" class=\"nut phu nho\" data-nhap=\"" + e.Ma() + "\" data-ten=\"" + HttpUtility.HtmlAttributeEncode(e.Gt("ten") + ", đang còn " + e.Gt("tonKho") + " " + e.Gt("donVi")) + "\">Nhập kho</button>";
        }

        protected override void XuLy(string viec, string khoa)
        {
            if (viec != "nhapKho") { base.XuLy(viec, khoa); return; }
            int n;
            if (!int.TryParse(F("soNhap"), NumberStyles.None, CultureInfo.InvariantCulture, out n) || n < 1 || n > 100000) throw new LoiDuLieu("Số lượng nhập phải từ 1 đến 100.000.");
            KhoXml.GiaoDich(p =>
            {
                p.Dat("HangHoa", khoa, "tonKho", p.Lay("HangHoa", khoa).So("tonKho") + n);
                NghiepVu.GhiNhatKy(p, TenDN, "Nhập kho", khoa + " thêm " + n);
            });
            Xong("Đã nhập thêm " + n + " vào " + khoa + ".");
        }
    }
}
