using System;
using System.Security.Cryptography;

namespace CuuTroDaNang
{
    /// <summary>Băm mật khẩu bằng PBKDF2-SHA256 với muối ngẫu nhiên.</summary>
    public static class MatKhau
    {
        const int SoVong = 100000;

        public static string TaoMuoi()
        {
            var b = new byte[16];
            using (var r = RandomNumberGenerator.Create()) r.GetBytes(b);
            return Convert.ToBase64String(b);
        }

        public static string Bam(string matKhau, string muoi)
        {
            using (var k = new Rfc2898DeriveBytes(matKhau, Convert.FromBase64String(muoi), SoVong, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(k.GetBytes(32));
        }

        public static bool Dung(string matKhau, string muoi, string bam)
        {
            byte[] a = Convert.FromBase64String(Bam(matKhau, muoi)), b = Convert.FromBase64String(bam);
            int khac = a.Length ^ b.Length;                         // so sánh với thời gian không đổi
            for (int i = 0; i < a.Length && i < b.Length; i++) khac |= a[i] ^ b[i];
            return khac == 0;
        }

        public static void KiemTraDoManh(string mk)
        {
            if (mk == null || mk.Length < 8) throw new LoiDuLieu("Mật khẩu phải có ít nhất 8 ký tự.");
            if (mk.Length > 100) throw new LoiDuLieu("Mật khẩu quá dài.");
        }
    }
}
