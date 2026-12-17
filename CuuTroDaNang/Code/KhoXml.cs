using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Hosting;
using System.Xml;

namespace CuuTroDaNang
{
    /// <summary>Đọc, tìm và ghi dữ liệu trong các file XML ở App_Data/DuLieu.</summary>
    public static class KhoXml
    {
        // Web có nhiều người dùng cùng lúc nên mọi thao tác với file đều đi qua khóa này.
        static readonly object khoa = new object();

        public static string ThuMuc(string ten) { return HostingEnvironment.MapPath("~/App_Data/" + ten); }
        public static string DuongDan(string bang) { return Path.Combine(ThuMuc("DuLieu"), LuocDo.Lay(bang).Ten + ".xml"); }

        // ---------- Đọc ----------
        public static XmlDocument Doc(string bang)
        {
            lock (khoa) return TuChuoi(File.ReadAllText(DuongDan(bang), Encoding.UTF8));
        }

        public static XmlDocument TuChuoi(string xml)
        {
            var doc = new XmlDocument { XmlResolver = null };
            using (var r = XmlReader.Create(new StringReader(xml), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                doc.Load(r);
            return doc;
        }

        /// <summary>Tìm bằng XPath. Ví dụ: Tim("YeuCau", "trangThai='ChoDuyet'").</summary>
        public static List<XmlElement> Tim(string bang, string dieuKien = null)
        {
            var b = LuocDo.Lay(bang);
            string xpath = "/" + b.Goc + "/" + b.Nut + (string.IsNullOrEmpty(dieuKien) ? "" : "[" + dieuKien + "]");
            return Doc(bang).SelectNodes(xpath).Cast<XmlElement>().ToList();
        }

        public static XmlElement Lay(string bang, string ma)
        {
            return string.IsNullOrEmpty(ma) ? null : Tim(bang, "@ma=" + Chuoi(ma)).FirstOrDefault();
        }

        /// <summary>Đổi một chuỗi bất kỳ thành hằng chuỗi XPath an toàn (chống chèn mã XPath).</summary>
        public static string Chuoi(string s)
        {
            s = s ?? "";
            if (!s.Contains("'")) return "'" + s + "'";
            if (!s.Contains("\"")) return "\"" + s + "\"";
            return "concat('" + string.Join("',\"'\",'", s.Split('\'')) + "')";
        }

        /// <summary>Từ điển mã → giá trị một trường, dùng để hiện tên thay cho mã.</summary>
        public static Dictionary<string, string> TuDien(string bang, string truong)
        {
            return Tim(bang).ToDictionary(x => x.Ma(), x => x.Gt(truong));
        }

        // ---------- Ghi ----------
        /// <summary>
        /// Thực hiện nhiều thay đổi như một giao dịch: chỉ khi mọi file đều hợp lệ với XSD mới ghi xuống đĩa.
        /// </summary>
        public static void GiaoDich(Action<PhienXml> viec)
        {
            lock (khoa)
            {
                var phien = new PhienXml();
                viec(phien);
                phien.Luu();
            }
        }

        internal static string RaChuoi(XmlDocument doc)
        {
            var bo = new MemoryStream();
            using (var w = XmlWriter.Create(bo, new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) }))
                doc.Save(w);
            return Encoding.UTF8.GetString(bo.ToArray());
        }

        /// <summary>Thay toàn bộ nội dung nhiều bảng (khi nhập file hoặc lấy từ SQL), có sao lưu trước.</summary>
        public static void ThayThe(Dictionary<string, string> noiDungMoi)
        {
            lock (khoa)
            {
                foreach (var m in noiDungMoi)
                {
                    var loi = KiemTraXsd.KiemTra(m.Key, m.Value);
                    if (loi.Count > 0) throw new LoiDuLieu("Bảng " + LuocDo.Lay(m.Key).TieuDe + ", dòng " + loi[0].Dong + ": " + loi[0].ThongBao);
                }
                var docs = LuocDo.TatCa.ToDictionary(b => b.Ten, b => noiDungMoi.ContainsKey(b.Ten) ? TuChuoi(noiDungMoi[b.Ten]) : Doc(b.Ten));
                var lienKet = KiemTraLienKet(docs);
                if (lienKet.Count > 0) throw new LoiDuLieu(lienKet[0]);
                if (docs["TaiKhoan"].SelectNodes("//taiKhoan[vaiTro='QuanTri' and trangThai='HoatDong']").Count == 0)
                    throw new LoiDuLieu("Dữ liệu mới phải còn ít nhất một tài khoản quản trị đang hoạt động.");
                SaoLuu();
                GhiCacFile(noiDungMoi.ToDictionary(m => m.Key, m => RaChuoi(docs[m.Key])));
            }
        }

        internal static void GhiCacFile(Dictionary<string, string> files)
        {
            // Ghi ra file tạm trước rồi mới thay file thật, tránh hỏng dữ liệu khi mất điện giữa chừng.
            foreach (var f in files) File.WriteAllText(DuongDan(f.Key) + ".tam", f.Value, new UTF8Encoding(false));
            foreach (var f in files)
            {
                string that = DuongDan(f.Key);
                if (File.Exists(that)) File.Replace(that + ".tam", that, null); else File.Move(that + ".tam", that);
            }
        }

        public static void SaoLuu()
        {
            lock (khoa)
            {
                // Mỗi bản sao lưu là một file zip tên ngắn, để đường dẫn không vượt giới hạn 260 ký tự của Windows
                string dich = Path.Combine(ThuMuc("SaoLuu"), DateTime.Now.ToString("yyMMdd-HHmmssfff", CultureInfo.InvariantCulture) + ".zip");
                ZipFile.CreateFromDirectory(ThuMuc("DuLieu"), dich);
                // Chỉ giữ 10 bản sao lưu gần nhất
                foreach (var cu in Directory.GetFiles(ThuMuc("SaoLuu"), "*.zip").OrderByDescending(x => x, StringComparer.Ordinal).Skip(10)) File.Delete(cu);
            }
        }

        // ---------- Ràng buộc giữa các file (XSD chỉ kiểm tra được trong một file) ----------
        public static List<string> KiemTraLienKet(Dictionary<string, XmlDocument> docs = null)
        {
            if (docs == null) docs = LuocDo.TatCa.ToDictionary(b => b.Ten, b => Doc(b.Ten));
            var ma = docs.ToDictionary(d => d.Key, d => new HashSet<string>(d.Value.DocumentElement.ChildNodes.OfType<XmlElement>().Select(x => x.Ma())));
            var loi = new List<string>();
            foreach (var b in LuocDo.TatCa)
                foreach (XmlElement e in docs[b.Ten].DocumentElement.ChildNodes.OfType<XmlElement>())
                {
                    foreach (var t in b.Truongs.Where(t => t.ThamChieu != null))
                        if (!ma[t.ThamChieu].Contains(e.Gt(t.Ten)))
                            loi.Add(b.TieuDe + " " + e.Ma() + ": mã " + e.Gt(t.Ten) + " không có trong bảng " + LuocDo.Lay(t.ThamChieu).TieuDe + ".");
                    foreach (XmlElement d in e.SelectNodes("chiTiet/dong"))
                        if (!ma["HangHoa"].Contains(d.GetAttribute("maHang")))
                            loi.Add(b.TieuDe + " " + e.Ma() + ": không có mặt hàng " + d.GetAttribute("maHang") + ".");
                }
            return loi;
        }

        // ---------- Khởi tạo ----------
        /// <summary>Tạo dữ liệu từ bộ mẫu. Các mốc {{-2h}}, {{+3d}} được đổi thành thời gian thật.</summary>
        public static void KhoiTao(bool ghiDe)
        {
            lock (khoa)
            {
                Directory.CreateDirectory(ThuMuc("DuLieu"));
                Directory.CreateDirectory(ThuMuc("SaoLuu"));
                var moi = new Dictionary<string, string>();
                foreach (var b in LuocDo.TatCa)
                {
                    if (!ghiDe && File.Exists(DuongDan(b.Ten))) continue;
                    string xml = File.ReadAllText(Path.Combine(ThuMuc("Mau"), b.Ten + ".xml"), Encoding.UTF8);
                    moi[b.Ten] = Regex.Replace(xml, @"\{\{([+-]\d+)([mhd])\}\}", m =>
                    {
                        int n = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
                        var d = DateTime.Now;
                        d = m.Groups[2].Value == "m" ? d.AddMinutes(n) : m.Groups[2].Value == "h" ? d.AddHours(n) : d.AddDays(n);
                        return d.ToString("s", CultureInfo.InvariantCulture);
                    });
                }
                if (moi.Count > 0)
                {
                    if (ghiDe) SaoLuu();
                    GhiCacFile(moi);
                }
                NangCap();
            }
        }

        /// <summary>Dữ liệu tạo từ bản trước chưa có nguồn tin và mã gốc thì bổ sung, không làm mất gì.</summary>
        static void NangCap()
        {
            var doc = Doc("YeuCau");
            var thieu = doc.SelectNodes("//yeuCau[not(maGoc)]").Cast<XmlElement>().ToList();
            if (thieu.Count == 0) return;
            foreach (var e in thieu)
            {
                if (e.SelectSingleNode("nguon") == null) e.AppendChild(doc.CreateElement("nguon")).InnerText = "Web";
                e.AppendChild(doc.CreateElement("maGoc")).InnerText = NghiepVu.MaGocMoi();
            }
            GhiCacFile(new Dictionary<string, string> { { "YeuCau", RaChuoi(doc) } });
        }
    }

    /// <summary>Một phiên làm việc trên nhiều file XML. Luôn dùng qua KhoXml.GiaoDich.</summary>
    public class PhienXml
    {
        readonly Dictionary<string, XmlDocument> docs = new Dictionary<string, XmlDocument>();
        readonly HashSet<string> daSua = new HashSet<string>();

        public XmlDocument this[string bang]
        {
            get
            {
                if (!docs.ContainsKey(bang)) docs[bang] = KhoXml.Doc(bang);
                return docs[bang];
            }
        }

        public XmlElement Lay(string bang, string ma)
        {
            var b = LuocDo.Lay(bang);
            var e = (XmlElement)this[bang].SelectSingleNode("/" + b.Goc + "/" + b.Nut + "[@ma=" + KhoXml.Chuoi(ma) + "]");
            if (e == null) throw new LoiDuLieu("Không tìm thấy " + b.TieuDe.ToLower() + " có mã \"" + ma + "\".");
            return e;
        }

        public XmlElement Them(string bang, IDictionary<string, string> giaTri)
        {
            var b = LuocDo.Lay(bang);
            var doc = this[bang];
            var e = doc.CreateElement(b.Nut);
            e.SetAttribute("ma", TaoMa(b, doc));
            foreach (var t in b.Truongs)
            {
                var con = doc.CreateElement(t.Ten);
                con.InnerText = (giaTri.ContainsKey(t.Ten) ? giaTri[t.Ten] ?? "" : "").Trim();
                e.AppendChild(con);
            }
            KiemTraThamChieu(b, e);
            doc.DocumentElement.AppendChild(e);
            daSua.Add(bang);
            return e;
        }

        public XmlElement Sua(string bang, string ma, IDictionary<string, string> giaTri)
        {
            var b = LuocDo.Lay(bang);
            var e = Lay(bang, ma);
            foreach (var g in giaTri)
            {
                if (b.Truongs.All(t => t.Ten != g.Key)) throw new LoiDuLieu("Trường không hợp lệ: " + g.Key);
                e.SelectSingleNode(g.Key).InnerText = (g.Value ?? "").Trim();
            }
            KiemTraThamChieu(b, e);
            daSua.Add(bang);
            return e;
        }

        public XmlElement Dat(string bang, string ma, string truong, object giaTri)
        {
            return Sua(bang, ma, new Dictionary<string, string> { { truong, Convert.ToString(giaTri, CultureInfo.InvariantCulture) } });
        }

        public void Xoa(string bang, string ma)
        {
            var e = Lay(bang, ma);
            // Không cho xóa khi bảng khác còn dùng mã này
            foreach (var khac in LuocDo.TatCa)
                foreach (var t in khac.Truongs.Where(t => t.ThamChieu == bang))
                {
                    int n = this[khac.Ten].SelectNodes("/*/" + khac.Nut + "[" + t.Ten + "=" + KhoXml.Chuoi(ma) + "]").Count;
                    if (n > 0) throw new LoiDuLieu("Không xóa được " + ma + " vì đang được dùng ở " + n + " bản ghi của \"" + khac.TieuDe + "\".");
                }
            if (bang == "HangHoa" && this["PhieuCap"].SelectNodes("//dong[@maHang=" + KhoXml.Chuoi(ma) + "]").Count > 0)
                throw new LoiDuLieu("Không xóa được " + ma + " vì mặt hàng này đã có trong phiếu cấp phát.");
            e.ParentNode.RemoveChild(e);
            daSua.Add(bang);
        }

        static string TaoMa(Bang b, XmlDocument doc)
        {
            int lon = 0;
            foreach (XmlElement e in doc.DocumentElement.ChildNodes.OfType<XmlElement>())
            {
                int n;
                if (int.TryParse(e.Ma().Substring(b.TienTo.Length), out n) && n > lon) lon = n;
            }
            return b.TienTo + (lon + 1).ToString("000", CultureInfo.InvariantCulture);
        }

        void KiemTraThamChieu(Bang b, XmlElement e)
        {
            foreach (var t in b.Truongs.Where(t => t.ThamChieu != null)) Lay(t.ThamChieu, e.Gt(t.Ten));
        }

        internal void Luu()
        {
            var files = new Dictionary<string, string>();
            foreach (var bang in daSua)
            {
                string xml = KhoXml.RaChuoi(docs[bang]);
                var loi = KiemTraXsd.KiemTra(bang, xml);
                if (loi.Count > 0) throw new LoiDuLieu(loi[0].ThongBao);
                files[bang] = xml;
            }
            KhoXml.GhiCacFile(files);
        }
    }

    /// <summary>Các hàm đọc nhanh giá trị thẻ con.</summary>
    public static class MoRong
    {
        public static string Ma(this XmlElement e) { return e.GetAttribute("ma"); }
        public static string Gt(this XmlElement e, string truong) { var n = e.SelectSingleNode(truong); return n == null ? "" : n.InnerText; }
        public static int So(this XmlElement e, string truong) { int n; int.TryParse(e.Gt(truong), NumberStyles.Integer, CultureInfo.InvariantCulture, out n); return n; }
        public static double Thuc(this XmlElement e, string truong) { double n; double.TryParse(e.Gt(truong), NumberStyles.Float, CultureInfo.InvariantCulture, out n); return n; }
        public static bool Dung(this XmlElement e, string truong) { string s = e.Gt(truong).Trim(); return s == "true" || s == "1"; }
        public static DateTime Ngay(this XmlElement e, string truong)
        {
            try { return XmlConvert.ToDateTime(e.Gt(truong), XmlDateTimeSerializationMode.Local); }
            catch (FormatException) { return DateTime.MinValue; }
        }
    }
}
