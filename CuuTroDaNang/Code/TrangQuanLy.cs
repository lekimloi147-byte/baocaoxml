using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;
using System.Web.UI;
using System.Xml;

namespace CuuTroDaNang
{
    
    public abstract class TrangQuanLy : Page
    {
        public XmlElement NguoiDung { get; private set; }
        public string TenDN { get { return NguoiDung.Gt("tenDangNhap"); } }
        public bool LaQuanTri { get { return NguoiDung.Gt("vaiTro") == "QuanTri"; } }
        protected virtual bool ChiQuanTri { get { return false; } }
        public string LoiForm { get; protected set; }

        protected override void OnInit(EventArgs e)
        {
            NguoiDung = TaiKhoanHienTai(Context);
            if (NguoiDung == null)
            {
                FormsAuthentication.SignOut();
                Response.Redirect("~/Default.aspx", true);
            }
            if (ChiQuanTri && !LaQuanTri) throw new HttpException(403, "Trang này chỉ dành cho quản trị.");
            ViewStateUserKey = TenDN;      
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            base.OnInit(e);
        }
        public static XmlElement TaiKhoanHienTai(HttpContext c)
        {
            if (c.User == null || !c.User.Identity.IsAuthenticated) return null;
            return KhoXml.Tim("TaiKhoan", "trangThai='HoatDong' and tenDangNhap=" + KhoXml.Chuoi(c.User.Identity.Name)).FirstOrDefault();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            string viec = Request.Form["hanhDong"];
            if (!IsPostBack || string.IsNullOrEmpty(viec)) return;
            try { XuLy(viec, Request.Form["khoa"] ?? ""); }
            catch (LoiDuLieu ex) { LoiForm = ex.Message; }
        }

        /// <summary>Xử lý nút bấm. Trang con ghi đè hàm này.</summary>
        protected virtual void XuLy(string viec, string khoa) { }

        /// <summary>Báo thành công rồi tải lại trang, tránh gửi lại form khi bấm F5.</summary>
        protected void Xong(string thongBao, string diToi = null)
        {
            Session["thongBao"] = thongBao;
            Response.Redirect(diToi ?? Request.RawUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected string DocFileXml(string o, out string ten)
        {
            ten = null;
            var f = Request.Files[o];
            if (f == null || f.ContentLength == 0) throw new LoiDuLieu("Hãy chọn một file XML trước.");
            ten = System.IO.Path.GetFileName(f.FileName);
            using (var r = new System.IO.StreamReader(f.InputStream, System.Text.Encoding.UTF8, true)) return r.ReadToEnd();
        }

        protected string F(string ten) { return (Request.Form[ten] ?? "").Trim(); }
        protected static string H(string s) { return HttpUtility.HtmlEncode(s); }
        protected static string TheTrangThai(string ma) { return "<span class=\"the-nho " + NghiepVu.Lop(ma) + "\">" + H(NghiepVu.Nhan(ma)) + "</span>"; }
        protected static string NgayVn(DateTime d) { return d.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture); }
    }

    /// <summary>Một ô nhập trên form danh mục.</summary>
    public class O
    {
        public string Ten, Nhan, Loai = "text", MacDinh = "", GoiY;
        public bool BatBuoc = true, TrenBang = true, Rong;
        public Func<IEnumerable<KeyValuePair<string, string>>> Chon;
        /// <summary>HTML hiển thị trên bảng; để trống thì hiện nguyên giá trị.</summary>
        public Func<XmlElement, string> Hien;

        public O(string ten, string nhan) { Ten = ten; Nhan = nhan; }
        public static IEnumerable<KeyValuePair<string, string>> Ds(params string[] v) { return v.Select(x => new KeyValuePair<string, string>(x, NghiepVu.Nhan(x))); }
    }

    /// <summary>Lớp cha cho các trang thêm, sửa, xóa. Trang con chỉ khai báo tên bảng và các ô nhập.</summary>
    public abstract class TrangDanhMuc : TrangQuanLy
    {
        public abstract string TenBang { get; }
        public abstract O[] Os { get; }
        public virtual string MoTa { get { return ""; } }
        public virtual string LoaiLoc { get { return null; } }       // ô dùng làm bộ lọc nhanh
        public virtual bool CoIn { get { return true; } }
        public Bang Bang { get { return LuocDo.Lay(TenBang); } }
        public virtual string NutThem(XmlElement e) { return ""; }   // nút riêng của từng trang trên mỗi dòng
        protected virtual void KiemTraThem(Dictionary<string, string> v, string ma) { }

        O[] os;
        public O[] DanhSachO { get { return os ?? (os = Os); } }
        public List<XmlElement> DuLieu { get { return KhoXml.Tim(TenBang).AsEnumerable().Reverse().ToList(); } }

        protected override void XuLy(string viec, string khoa)
        {
            if (viec == "luu")
            {
                var v = new Dictionary<string, string>();
                foreach (var o in DanhSachO)
                {
                    if (o.Loai == "password") { v[o.Ten] = ""; continue; }   // trang con tự xử lý mật khẩu
                    string x = F("f_" + o.Ten);
                    if (o.Loai == "checkbox") x = x == "true" ? "true" : "false";
                    if (o.Loai == "datetime-local" && x.Length == 16) x += ":00";
                    if (o.BatBuoc && x == "") throw new LoiDuLieu("Chưa nhập \"" + o.Nhan + "\".");
                    v[o.Ten] = x;
                }
                KiemTraThem(v, khoa);
                string ma = khoa;
                try
                {
                    KhoXml.GiaoDich(p =>
                    {
                        ma = khoa == "" ? p.Them(TenBang, v).Ma() : p.Sua(TenBang, khoa, v).Ma();
                        NghiepVu.GhiNhatKy(p, TenDN, khoa == "" ? "Thêm" : "Sửa", Bang.TieuDe + " " + ma);
                    });
                }
                catch (LoiDuLieu ex)
                {
                    // XSD báo lỗi theo tên thẻ; đổi sang tên ô mà người dùng nhìn thấy
                    string tb = ex.Message;
                    foreach (var o in DanhSachO) tb = tb.Replace("của <" + o.Ten + ">", "ở ô “" + o.Nhan + "”");
                    throw new LoiDuLieu(tb);
                }
                Xong((khoa == "" ? "Đã thêm " : "Đã lưu ") + ma + ".");
            }
            else if (viec == "xoa")
            {
                KhoXml.GiaoDich(p =>
                {
                    TruocKhiXoa(p, khoa);
                    p.Xoa(TenBang, khoa);
                    NghiepVu.GhiNhatKy(p, TenDN, "Xóa", Bang.TieuDe + " " + khoa);
                });
                Xong("Đã xóa " + khoa + ".");
            }
        }

        protected virtual void TruocKhiXoa(PhienXml p, string ma) { }

        /// <summary>Dữ liệu một dòng ở dạng JSON để form sửa hiện ngay, không phải tải lại trang.</summary>
        public string Json(XmlElement e)
        {
            var d = DanhSachO.ToDictionary(o => o.Ten, o => o.Loai == "datetime-local" ? e.Ngay(o.Ten).ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture)
                                                          : o.Loai == "checkbox" ? (e.Dung(o.Ten) ? "true" : "") : e.Gt(o.Ten));
            return new JavaScriptSerializer().Serialize(d);
        }

        /// <summary>Khi lưu lỗi: trả lại những gì người dùng vừa nhập.</summary>
        public string JsonVuaNhap()
        {
            return new JavaScriptSerializer().Serialize(DanhSachO.Where(o => o.Loai != "password").ToDictionary(o => o.Ten, o => F("f_" + o.Ten)));
        }

        public string HienO(O o, XmlElement e)
        {
            if (o.Hien != null) return o.Hien(e);
            if (o.Loai == "datetime-local") return NgayVn(e.Ngay(o.Ten));
            if (o.Chon != null && o.Ten == "trangThai") return TheTrangThai(e.Gt(o.Ten));
            if (o.Chon != null) return H(TuO(o, e.Gt(o.Ten)));
            return H(e.Gt(o.Ten));
        }

        readonly Dictionary<string, Dictionary<string, string>> nho = new Dictionary<string, Dictionary<string, string>>();
        public string TuO(O o, string ma)
        {
            if (!nho.ContainsKey(o.Ten)) nho[o.Ten] = o.Chon().ToDictionary(x => x.Key, x => x.Value);
            return nho[o.Ten].ContainsKey(ma) ? nho[o.Ten][ma] : ma;
        }

        protected static IEnumerable<KeyValuePair<string, string>> DsKhuVuc() { return KhoXml.TuDien("KhuVuc", "ten"); }
    }
}
