namespace CuuTroDaNang
{
    public partial class QLKhuVuc : TrangDanhMuc
    {
        protected override bool ChiQuanTri { get { return true; } }
        public override string TenBang { get { return "KhuVuc"; } }
        public override string MoTa { get { return "Tọa độ là vị trí gần đúng của trung tâm khu vực, dùng cho bản đồ và gợi ý sơ tán."; } }
        public override O[] Os
        {
            get
            {
                return new[]
                {
                    new O("ten", "Tên khu vực") { Rong = true },
                    new O("viDo", "Vĩ độ") { Loai = "number", MacDinh = "16.05" },
                    new O("kinhDo", "Kinh độ") { Loai = "number", MacDinh = "108.20" },
                };
            }
        }
    }
}
