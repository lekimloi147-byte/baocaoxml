using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;

namespace CuuTroDaNang
{
    public partial class QLCanhBao : TrangDanhMuc
    {
        public override string TenBang { get { return "CanhBao"; } }
        public override string MoTa { get { return "Cảnh báo đang phát hiện ngay trên trang người dân, nguồn RSS và đổi sức bão ở trang đăng nhập."; } }
        public override string LoaiLoc { get { return "maKV"; } }
        public override O[] Os
        {
            get
            {
                return new[]
                {
                    new O("tieuDe", "Tiêu đề") { Rong = true },
                    new O("loai", "Loại") { Chon = () => O.Ds("Bão", "Lũ lụt", "Mưa lớn", "Ngập lụt", "Sạt lở đất", "Triều cường", "Dông lốc") },
                    new O("capDo", "Cấp") { Chon = () => Enumerable.Range(1, 5).Select(i => new KeyValuePair<string, string>(i.ToString(CultureInfo.InvariantCulture), "Cấp " + i + " (" + NghiepVu.TenCap(i) + ")")), MacDinh = "3",
                        Hien = e => "<span class=\"o-cap nho nen-cap-" + e.So("capDo") + "\">" + e.So("capDo") + "</span>" },
                    new O("maKV", "Khu vực") { Chon = DsKhuVuc },
                    new O("batDau", "Bắt đầu") { Loai = "datetime-local", TrenBang = false, MacDinh = DateTime.Now.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture) },
                    new O("ketThuc", "Kết thúc") { Loai = "datetime-local", MacDinh = DateTime.Now.AddDays(2).ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture) },
                    new O("noiDung", "Nội dung và hướng dẫn") { Loai = "textarea", Rong = true, TrenBang = false },
                    new O("hieuLuc", "Phát cảnh báo") { Loai = "checkbox", MacDinh = "true", Rong = true, Hien = TinhTrang },
                };
            }
        }

        static string TinhTrang(XmlElement e)
        {
            if (NghiepVu.DangHieuLuc(e)) return "<span class=\"the-nho luc\">Đang phát</span>";
            return e.Dung("hieuLuc") && e.Ngay("batDau") > DateTime.Now ? "<span class=\"the-nho lam\">Chờ đến giờ</span>" : "<span class=\"the-nho xam\">Đã tắt</span>";
        }

        protected override void KiemTraThem(Dictionary<string, string> v, string ma)
        {
            DateTime a, b;
            if (!DateTime.TryParse(v["batDau"], CultureInfo.InvariantCulture, DateTimeStyles.None, out a) || !DateTime.TryParse(v["ketThuc"], CultureInfo.InvariantCulture, DateTimeStyles.None, out b))
                throw new LoiDuLieu("Ngày giờ không hợp lệ.");
            if (b <= a) throw new LoiDuLieu("Thời gian kết thúc phải sau thời gian bắt đầu.");
            if (ma == "") v["nguoiTao"] = NguoiDung.Ma();
        }
    }
}
