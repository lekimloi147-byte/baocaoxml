namespace CuuTroDaNang
{
    public partial class QLTinhNguyenVien : TrangDanhMuc
    {
        public override string TenBang { get { return "TinhNguyenVien"; } }
        public override string MoTa { get { return "Người ở trạng thái sẵn sàng mới được chọn khi lập phiếu."; } }
        public override string LoaiLoc { get { return "trangThai"; } }
        public override O[] Os
        {
            get
            {
                return new[]
                {
                    new O("hoTen", "Họ tên"),
                    new O("gioiTinh", "Giới tính") { Chon = () => O.Ds("Nam", "Nữ", "Khác"), TrenBang = false },
                    new O("sdt", "Điện thoại") { Loai = "tel", GoiY = "10 chữ số" },
                    new O("maKV", "Khu vực") { Chon = DsKhuVuc },
                    new O("kyNang", "Kỹ năng") { BatBuoc = false, Rong = true },
                    new O("trangThai", "Trạng thái") { Chon = () => O.Ds("SanSang", "LamNhiemVu", "TamNghi") },
                };
            }
        }
    }
}
