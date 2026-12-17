using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class QLDiemSoTan : TrangDanhMuc
    {
        public override string TenBang { get { return "DiemSoTan"; } }
        public override string MoTa { get { return "Cập nhật số người để trang người dân gợi ý đúng điểm còn chỗ."; } }
        public override string LoaiLoc { get { return "maKV"; } }
        public override O[] Os
        {
            get
            {
                return new[]
                {
                    new O("ten", "Tên điểm") { Rong = true },
                    new O("diaChi", "Địa chỉ") { Rong = true, TrenBang = false },
                    new O("maKV", "Khu vực") { Chon = DsKhuVuc },
                    new O("sdt", "Điện thoại") { Loai = "tel", GoiY = "10 chữ số" },
                    new O("sucChua", "Sức chứa") { Loai = "number", MacDinh = "100" },
                    new O("soNguoi", "Đang ở") { Loai = "number", MacDinh = "0", Hien = DangO },
                    new O("viDo", "Vĩ độ") { Loai = "number", MacDinh = "16.05", TrenBang = false },
                    new O("kinhDo", "Kinh độ") { Loai = "number", MacDinh = "108.20", TrenBang = false },
                    new O("trangThai", "Trạng thái") { Chon = () => O.Ds("MoCua", "DongCua") },
                };
            }
        }

        static string DangO(XmlElement e)
        {
            int sc = e.So("sucChua"), pt = sc == 0 ? 0 : e.So("soNguoi") * 100 / sc;
            return "<div class=\"o-cho\"><span>" + e.So("soNguoi") + "</span><div class=\"thanh-cho " + (pt >= 90 ? "day" : pt >= 70 ? "gan-day" : "") + "\"><i style=\"--p:" + pt + "%\"></i></div></div>";
        }

        protected override void KiemTraThem(Dictionary<string, string> v, string ma)
        {
            int sc, sn;
            if (int.TryParse(v["sucChua"], NumberStyles.None, CultureInfo.InvariantCulture, out sc) && int.TryParse(v["soNguoi"], NumberStyles.None, CultureInfo.InvariantCulture, out sn) && sn > sc)
                throw new LoiDuLieu("Số người đang ở không được lớn hơn sức chứa.");
        }
    }
}
