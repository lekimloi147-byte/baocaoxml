using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;
using System.Xml;

namespace CuuTroDaNang
{
    /// <summary>Các địa chỉ .ashx: trả về JSON hoặc XML thay vì một trang web.</summary>
    public abstract class DiemCuoi : IHttpHandler
    {
        public bool IsReusable { get { return false; } }
        public abstract void ProcessRequest(HttpContext c);

        protected static void TraJson(HttpContext c, object o)
        {
            c.Response.ContentType = "application/json; charset=utf-8";
            c.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            c.Response.Write(new JavaScriptSerializer().Serialize(o));
        }

        protected static XmlElement BatBuocDangNhap(HttpContext c)
        {
            var tk = TrangQuanLy.TaiKhoanHienTai(c);
            if (tk == null) throw new HttpException(401, "Bạn cần đăng nhập.");
            return tk;
        }

        protected static string Goc(HttpContext c)
        {
            return c.Request.Url.GetLeftPart(UriPartial.Authority) + VirtualPathUtility.AppendTrailingSlash(c.Request.ApplicationPath);
        }

        protected static void TaiVe(HttpContext c, string ten, string kieu, string noiDung)
        {
            c.Response.ContentType = kieu + "; charset=utf-8";
            c.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + ten + "\"");
            c.Response.Write(noiDung);
        }
    }

    /// <summary>Đăng nhập bằng AJAX, để trang chạy hết cảnh "trời yên" rồi mới chuyển vào trang quản lý.</summary>
    public class DangNhapHandler : DiemCuoi
    {
        class Dem { public int Sai; public DateTime Den; }
        static readonly ConcurrentDictionary<string, Dem> demSai = new ConcurrentDictionary<string, Dem>();
        const int ToiDa = 5;

        public override void ProcessRequest(HttpContext c)
        {
            if (c.Request.HttpMethod != "POST" || c.Request.Headers["X-Requested-With"] != "fetch") throw new HttpException(405, "Chỉ nhận POST.");
            string ten = (c.Request.Unvalidated.Form["tenDangNhap"] ?? "").Trim().ToLowerInvariant(), mk = c.Request.Unvalidated.Form["matKhau"] ?? "";
            string khoa = c.Request.UserHostAddress + "|" + (ten.Length > 30 ? ten.Substring(0, 30) : ten);

            Dem dem;
            if (demSai.TryGetValue(khoa, out dem))
            {
                if (dem.Den < DateTime.Now) { demSai.TryRemove(khoa, out dem); }
                else if (dem.Sai >= ToiDa) { TraJson(c, new { ok = false, loi = "Bạn nhập sai quá nhiều lần. Hãy thử lại sau 5 phút." }); return; }
            }

            var tk = KhoXml.Tim("TaiKhoan", "tenDangNhap=" + KhoXml.Chuoi(ten)).FirstOrDefault();
            if (mk.Length > 100 || tk == null || !MatKhau.Dung(mk, tk.Gt("muoi"), tk.Gt("matKhauBam")))
            {
                demSai.AddOrUpdate(khoa, k => new Dem { Sai = 1, Den = DateTime.Now.AddMinutes(5) }, (k, d) => new Dem { Sai = d.Sai + 1, Den = DateTime.Now.AddMinutes(5) });
                TraJson(c, new { ok = false, loi = "Sai tên tài khoản hoặc mật khẩu. Hãy thử lại." });
                return;
            }
            if (tk.Gt("trangThai") != "HoatDong") { TraJson(c, new { ok = false, loi = "Tài khoản này đang bị khóa. Hãy liên hệ quản trị." }); return; }

            demSai.TryRemove(khoa, out dem);
            FormsAuthentication.SetAuthCookie(ten, false);
            NghiepVu.GhiNhatKy(ten, "Đăng nhập", "Từ địa chỉ " + c.Request.UserHostAddress);
            string den = c.Request.Unvalidated.Form["returnUrl"];
            // Chỉ chuyển tới trang trong web này, không cho chuyển ra ngoài
            bool anToan = !string.IsNullOrEmpty(den) && den.StartsWith(VirtualPathUtility.ToAbsolute("~/QuanLy/"), StringComparison.OrdinalIgnoreCase);
            TraJson(c, new { ok = true, den = anToan ? den : VirtualPathUtility.ToAbsolute("~/QuanLy/TongQuan.aspx") });
        }
    }

    /// <summary>
    /// Nhận yêu cầu từ trình duyệt, kể cả yêu cầu viết lúc mất mạng và gửi bù về sau.
    /// Trả về ok, loi (nội dung sai, gửi lại cũng vô ích) hoặc cho (tạm chưa nhận, máy giữ lại để thử tiếp).
    /// </summary>
    public class NhanYeuCauHandler : DiemCuoi, System.Web.SessionState.IRequiresSessionState
    {
        public override void ProcessRequest(HttpContext c)
        {
            if (c.Request.HttpMethod != "POST" || c.Request.Headers["X-Requested-With"] != "fetch") throw new HttpException(405, "Chỉ nhận POST.");
            if (GioiHanGui.DaVuot(c)) { TraJson(c, new { ok = false, cho = true, loi = "Nơi này đang gửi quá nhiều yêu cầu. Máy sẽ tự thử lại sau ít phút." }); return; }

            // Nội dung luôn được mã hóa khi hiện ra trang, nên nhận nguyên văn để báo lỗi bằng JSON thay vì trang lỗi
            var f = c.Request.Unvalidated.Form;
            string maGoc = f["maGoc"] ?? "";
            if (!System.Text.RegularExpressions.Regex.IsMatch(maGoc, "^[0-9a-f]{32}$") || maGoc.Length != 32) throw new HttpException(400, "Thiếu mã gốc.");
            DateTime luc;
            if (!DateTime.TryParse(f["luc"], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out luc)) luc = DateTime.UtcNow;
            try
            {
                string ma = NghiepVu.TaoYeuCau(f, "Web", maGoc, luc.ToLocalTime(), null);
                GioiHanGui.Dem(c);
                c.Session["traCuu"] = ma + "|" + NghiepVu.ChuanSdt(f["sdt"]);
                TraJson(c, new { ok = true, ma });
            }
            catch (LoiDuLieu ex) { TraJson(c, new { ok = false, cho = false, loi = ex.Message }); }
        }
    }

    /// <summary>Nguồn tin RSS các cảnh báo đang có hiệu lực.</summary>
    public class RssHandler : DiemCuoi
    {
        public override void ProcessRequest(HttpContext c)
        {
            var doc = Xslt.Gop("CanhBao", "KhuVuc");
            foreach (XmlElement e in doc.SelectNodes("/gop/danhSachCanhBao/canhBao").Cast<XmlElement>().ToList())
            {
                if (!NghiepVu.DangHieuLuc(e)) e.ParentNode.RemoveChild(e);
                else e.SetAttribute("rfc", e.Ngay("batDau").ToUniversalTime().ToString("r", CultureInfo.InvariantCulture));
            }
            c.Response.ContentType = "application/rss+xml; charset=utf-8";
            c.Response.Write(Xslt.Doi("Rss", doc, "goc", Goc(c)));
        }
    }

    /// <summary>Xuất một cảnh báo theo chuẩn CAP 1.2.</summary>
    public class CapHandler : DiemCuoi
    {
        public override void ProcessRequest(HttpContext c)
        {
            string ma = c.Request.QueryString["ma"];
            if (KhoXml.Lay("CanhBao", ma) == null) throw new HttpException(404, "Không có cảnh báo này.");
            c.Response.ContentType = "application/xml; charset=utf-8";
            c.Response.Write(Xslt.Doi("Cap", Xslt.Gop("CanhBao", "KhuVuc"), "ma", ma));
        }
    }

    /// <summary>Dữ liệu cho bản đồ. Số yêu cầu cứu trợ chỉ trả về khi đã đăng nhập.</summary>
    public class BanDoHandler : DiemCuoi
    {
        public override void ProcessRequest(HttpContext c)
        {
            var cap = NghiepVu.CanhBaoHieuLuc().GroupBy(x => x.Gt("maKV")).ToDictionary(g => g.Key, g => g.First());
            var yc = TrangQuanLy.TaiKhoanHienTai(c) == null ? new Dictionary<string, int>()
                : KhoXml.Tim("YeuCau", "trangThai='ChoDuyet' or trangThai='DaDuyet' or trangThai='DangGiao'").GroupBy(x => x.Gt("maKV")).ToDictionary(g => g.Key, g => g.Count());
            TraJson(c, new
            {
                khuVuc = KhoXml.Tim("KhuVuc").Select(k => new
                {
                    ten = k.Gt("ten"), vi = k.Thuc("viDo"), kinh = k.Thuc("kinhDo"),
                    cap = cap.ContainsKey(k.Ma()) ? cap[k.Ma()].So("capDo") : 0,
                    tin = cap.ContainsKey(k.Ma()) ? cap[k.Ma()].Gt("tieuDe") : "",
                    yeuCau = yc.ContainsKey(k.Ma()) ? yc[k.Ma()] : 0
                }),
                diem = KhoXml.Tim("DiemSoTan", "trangThai='MoCua'").Select(d => new
                {
                    ten = d.Gt("ten"), diaChi = d.Gt("diaChi"), vi = d.Thuc("viDo"), kinh = d.Thuc("kinhDo"), sucChua = d.So("sucChua"), soNguoi = d.So("soNguoi")
                })
            });
        }
    }

    /// <summary>Dashboard hỏi địa chỉ này định kỳ để cập nhật số liệu và báo yêu cầu mới.</summary>
    public class TinhHinhHandler : DiemCuoi
    {
        public override void ProcessRequest(HttpContext c)
        {
            BatBuocDangNhap(c);
            TraJson(c, TinhHinh.Lay());
        }
    }

    public class TinhHinh
    {
        public int choDuyet, dangGiao, nguoiSoTan, conCho, hangThieu, canhBao, capCao;
        public string moiNhat, tinMoi;

        public static TinhHinh Lay()
        {
            var yc = KhoXml.Tim("YeuCau");
            var st = KhoXml.Tim("DiemSoTan", "trangThai='MoCua'");
            var cb = NghiepVu.CanhBaoHieuLuc();
            var cuoi = yc.OrderBy(x => int.Parse(x.Ma().Substring(2), CultureInfo.InvariantCulture)).LastOrDefault();
            return new TinhHinh
            {
                choDuyet = yc.Count(x => x.Gt("trangThai") == "ChoDuyet"), dangGiao = yc.Count(x => x.Gt("trangThai") == "DangGiao"),
                nguoiSoTan = st.Sum(x => x.So("soNguoi")), conCho = st.Sum(x => x.So("sucChua") - x.So("soNguoi")),
                hangThieu = KhoXml.Tim("HangHoa", "tonKho <= nguongBao").Count,
                canhBao = cb.Count, capCao = cb.Count == 0 ? 0 : cb[0].So("capDo"),
                moiNhat = cuoi == null ? "" : cuoi.Ma(), tinMoi = cuoi == null ? "" : cuoi.Gt("hoTen") + ", " + cuoi.Gt("soNguoi") + " người"
            };
        }
    }

    /// <summary>Tải XML, XSD, lệnh SQL hoặc bản in của một bảng. Bảng tài khoản không được xuất ra ngoài.</summary>
    public class XuatHandler : DiemCuoi
    {
        public override void ProcessRequest(HttpContext c)
        {
            var tk = BatBuocDangNhap(c);
            string kieu = c.Request.QueryString["kieu"] ?? "in", ten = c.Request.QueryString["bang"];
            if (kieu == "goi")      // gói yêu cầu gửi cho trung tâm, cán bộ phường cũng xuất được
            {
                string kvXuat = c.Request.QueryString["kv"] ?? "";
                if (kvXuat != "" && KhoXml.Lay("KhuVuc", kvXuat) == null) throw new HttpException(404, "Không có khu vực này.");
                int so;
                var goi = GopYeuCau.Xuat(kvXuat, out so);
                NghiepVu.GhiNhatKy(tk.Gt("tenDangNhap"), "Xuất file XML", so + " yêu cầu, khu vực: " + (kvXuat == "" ? "tất cả" : kvXuat));
                TaiVe(c, GopYeuCau.TenFile(kvXuat), "application/xml", KhoXml.RaChuoi(goi));
                return;
            }
            if (kieu != "in" && tk.Gt("vaiTro") != "QuanTri") throw new HttpException(403, "Chỉ dành cho quản trị.");
            if (kieu == "sql") { TaiVe(c, "TaoBang.sql", "text/plain", DongBoSql.LenhTaoBang()); return; }

            var b = LuocDo.TatCa.FirstOrDefault(x => x.Ten == ten);
            if (b == null) throw new HttpException(404, "Không có bảng này.");
            if (kieu == "xsd") { c.Response.ContentType = "text/xml; charset=utf-8"; c.Response.Write(System.IO.File.ReadAllText(KiemTraXsd.DuongDan(ten), Encoding.UTF8)); return; }
            if (ten == "TaiKhoan" || (ten == "NhatKy" && tk.Gt("vaiTro") != "QuanTri")) throw new HttpException(403, "Không được xuất bảng này.");
            if (kieu == "xml") { TaiVe(c, ten + ".xml", "application/xml", KhoXml.RaChuoi(KhoXml.Doc(ten))); return; }

            // Bản in: ghép tiêu đề cột với dữ liệu rồi để XSLT dựng trang
            var doc = new XmlDocument();
            var bao = (XmlElement)doc.AppendChild(doc.CreateElement("bao"));
            bao.SetAttribute("tieuDe", "Danh sách " + b.TieuDe.ToLower());
            bao.SetAttribute("bang", ten);
            foreach (var t in b.Truongs.Where(t => NhanCot.ContainsKey(t.Ten)))
            {
                var cot = (XmlElement)bao.AppendChild(doc.CreateElement("cot"));
                cot.SetAttribute("ten", t.Ten);
                cot.SetAttribute("nhan", NhanCot[t.Ten]);
            }
            var dl = bao.AppendChild(doc.CreateElement("duLieu"));
            var kv = KhoXml.TuDien("KhuVuc", "ten");
            foreach (var e in KhoXml.Tim(ten))
            {
                var n = (XmlElement)dl.AppendChild(doc.ImportNode(e, true));
                foreach (XmlElement x in n.ChildNodes.OfType<XmlElement>())
                    if (x.Name == "maKV" && kv.ContainsKey(x.InnerText)) x.InnerText = kv[x.InnerText];
                    else if (x.Name == "trangThai" || x.Name == "nguon") x.InnerText = NghiepVu.Nhan(x.InnerText);
                    else if (b.Truongs.Any(t => t.Ten == x.Name && t.Kieu == Kieu.NgayGio)) x.InnerText = n.Ngay(x.Name).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            }
            c.Response.ContentType = "text/html; charset=utf-8";
            c.Response.Write(Xslt.Doi("InDanhSach", doc, "tuKhoa", c.Request.QueryString["q"] ?? "", "ngayIn", DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture), "css", VirtualPathUtility.ToAbsolute("~/Content/in.css")));
        }

        static readonly Dictionary<string, string> NhanCot = new Dictionary<string, string>
        {
            { "ten", "Tên" }, { "viDo", "Vĩ độ" }, { "kinhDo", "Kinh độ" }, { "hoTen", "Họ tên" }, { "gioiTinh", "Giới tính" }, { "sdt", "Điện thoại" },
            { "maKV", "Khu vực" }, { "kyNang", "Kỹ năng" }, { "trangThai", "Trạng thái" }, { "loai", "Loại" }, { "tieuDe", "Tiêu đề" }, { "capDo", "Cấp" },
            { "batDau", "Bắt đầu" }, { "ketThuc", "Kết thúc" }, { "diaChi", "Địa chỉ" }, { "sucChua", "Sức chứa" }, { "soNguoi", "Số người" }, { "nhom", "Nhóm" },
            { "donVi", "Đơn vị" }, { "tonKho", "Tồn kho" }, { "nguongBao", "Ngưỡng báo" }, { "nhuCau", "Nhu cầu" }, { "ngayGui", "Ngày gửi" }, { "nguon", "Nguồn tin" }, { "maYC", "Yêu cầu" },
            { "maTNV", "Người giao" }, { "ngayLap", "Ngày lập" }, { "thoiGian", "Thời gian" }, { "taiKhoan", "Tài khoản" }, { "hanhDong", "Hành động" }, { "noiDung", "Nội dung" },
        };
    }

    /// <summary>Trang in phiếu cấp phát, dựng hoàn toàn bằng XSLT.</summary>
    public class InPhieuHandler : DiemCuoi
    {
        public override void ProcessRequest(HttpContext c)
        {
            BatBuocDangNhap(c);
            string ma = c.Request.QueryString["ma"];
            if (KhoXml.Lay("PhieuCap", ma) == null) throw new HttpException(404, "Không có phiếu này.");
            var doc = Xslt.Gop("PhieuCap", "YeuCau", "KhuVuc", "TinhNguyenVien", "HangHoa", "TaiKhoan");
            c.Response.ContentType = "text/html; charset=utf-8";
            c.Response.Write(Xslt.Doi("InPhieu", doc, "ma", ma, "css", VirtualPathUtility.ToAbsolute("~/Content/in.css")));
        }
    }

    /// <summary>Đăng xuất. Chỉ nhận POST để trang khác không tự đăng xuất người dùng được.</summary>
    public class DangXuatHandler : DiemCuoi
    {
        public override void ProcessRequest(HttpContext c)
        {
            if (c.Request.HttpMethod == "POST") FormsAuthentication.SignOut();
            c.Response.Redirect("~/Default.aspx", false);
            c.ApplicationInstance.CompleteRequest();
        }
    }
}
