using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;

namespace CuuTroDaNang
{
    /// <summary>
    /// Trao đổi yêu cầu giữa các máy không nối mạng bằng file XML: phường xuất ra USB, trung tâm kiểm tra rồi gộp.
    /// File trao đổi dùng chung lược đồ YeuCau.xsd với dữ liệu chính.
    /// </summary>
    public static class GopYeuCau
    {
        public enum Loai { Moi, NghiTrung, DaCo, KhongNhan }

        public class Dong
        {
            public XmlElement Yc;
            public Loai Loai;
            public string LyDo;
        }

        /// <summary>Lấy các yêu cầu phường chưa xử lý. Yêu cầu đã lập phiếu thì phường tự giao, không gửi đi nữa.</summary>
        public static XmlDocument Xuat(string maKV, out int so)
        {
            var doc = KhoXml.Doc("YeuCau");
            foreach (var e in doc.DocumentElement.ChildNodes.OfType<XmlElement>().ToList())
                if ((e.Gt("trangThai") != "ChoDuyet" && e.Gt("trangThai") != "DaDuyet") || (maKV != "" && e.Gt("maKV") != maKV))
                    doc.DocumentElement.RemoveChild(e);
            so = doc.DocumentElement.ChildNodes.OfType<XmlElement>().Count();
            return doc;
        }

        /// <summary>So từng yêu cầu trong file với dữ liệu ở máy này.</summary>
        public static List<Dong> PhanTich(XmlDocument file, XmlDocument hienCo = null)
        {
            var co = (hienCo ?? KhoXml.Doc("YeuCau")).DocumentElement.ChildNodes.OfType<XmlElement>().ToList();
            var theoGoc = co.ToDictionary(e => e.Gt("maGoc"));
            var kv = KhoXml.TuDien("KhuVuc", "ten");
            return file.DocumentElement.ChildNodes.OfType<XmlElement>().Select(e =>
            {
                var d = new Dong { Yc = e, Loai = Loai.Moi, LyDo = "Chưa có ở máy này" };
                XmlElement cu;
                if (theoGoc.TryGetValue(e.Gt("maGoc"), out cu)) { d.Loai = Loai.DaCo; d.LyDo = "Đã có, mã " + cu.Ma(); }
                else if (!kv.ContainsKey(e.Gt("maKV"))) { d.Loai = Loai.KhongNhan; d.LyDo = "Máy này không có khu vực " + e.Gt("maKV"); }
                else if (e.Gt("trangThai") != "ChoDuyet" && e.Gt("trangThai") != "DaDuyet") { d.Loai = Loai.KhongNhan; d.LyDo = "Nơi gửi đã xử lý: " + NghiepVu.Nhan(e.Gt("trangThai")).ToLower(); }
                else
                {
                    cu = co.FirstOrDefault(x => x.Gt("sdt") == e.Gt("sdt") && x.Gt("trangThai") != "HoanThanh" && x.Gt("trangThai") != "TuChoi");
                    if (cu != null) { d.Loai = Loai.NghiTrung; d.LyDo = "Cùng số điện thoại với " + cu.Ma() + " của " + cu.Gt("hoTen"); }
                }
                return d;
            }).ToList();
        }

        /// <summary>Thêm các yêu cầu được chọn. Mỗi yêu cầu nhận mã mới của máy này, mã cũ được ghi lại để tra cứu.</summary>
        public static int Gop(XmlDocument file, ICollection<string> chon, string tenDN, string tenFile)
        {
            int n = 0;
            KhoXml.GiaoDich(p =>
            {
                // So lại ngay trong giao dịch, phòng khi dữ liệu vừa thay đổi
                var nhan = PhanTich(file, p["YeuCau"]).Where(d => (d.Loai == Loai.Moi || d.Loai == Loai.NghiTrung) && chon.Contains(d.Yc.Gt("maGoc"))).ToList();
                if (nhan.Count == 0) throw new LoiDuLieu("Không còn yêu cầu nào để gộp. Hãy chọn ít nhất một dòng chưa có ở máy này.");
                KhoXml.SaoLuu();
                var ghi = new List<string>();
                foreach (var d in nhan)
                {
                    var v = LuocDo.Lay("YeuCau").Truongs.ToDictionary(t => t.Ten, t => d.Yc.Gt(t.Ten));
                    v["trangThai"] = "ChoDuyet";      // trung tâm tự duyệt lại
                    string cu = v["ghiChu"].Length > 900 ? v["ghiChu"].Substring(0, 900) : v["ghiChu"];
                    v["ghiChu"] = (NhanMaCu(d.Yc.Ma()) + " " + cu).Trim();
                    ghi.Add(d.Yc.Ma() + " thành " + p.Them("YeuCau", v).Ma());
                }
                n = nhan.Count;
                NghiepVu.GhiNhatKy(p, tenDN, "Gộp file XML", tenFile + ": " + string.Join(", ", ghi));
            });
            return n;
        }

        static string NhanMaCu(string ma) { return "[Mã nơi gửi: " + ma + "]"; }

        /// <summary>Người dân cầm mã do phường cấp vẫn tra được sau khi dữ liệu đã gộp về trung tâm.</summary>
        public static XmlElement TimTheoMaCu(string ma, string sdt)
        {
            return KhoXml.Tim("YeuCau", "sdt=" + KhoXml.Chuoi(sdt) + " and contains(ghiChu, " + KhoXml.Chuoi(NhanMaCu(ma)) + ")").FirstOrDefault();
        }

        public static string TenFile(string maKV)
        {
            return "YeuCau-" + (maKV == "" ? "tatca" : maKV) + "-" + DateTime.Now.ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture) + ".xml";
        }
    }
}
