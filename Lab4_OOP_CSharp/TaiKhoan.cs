using System;

namespace Lab4_OOP_CSharp
{
    public class TaiKhoan
    {
        public string TenDangNhap { get; set; }

        public string MatKhau { get; set; }

        public Nguoi ChuTaiKhoan { get; set; }

        public bool TrangThai { get; set; }

        public TaiKhoan()
        {

        }

        public TaiKhoan(
            string tenDangNhap,
            string matKhau,
            Nguoi chuTaiKhoan)
        {
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            ChuTaiKhoan = chuTaiKhoan;
            TrangThai = true;
        }

        public void DoiMatKhau(string mkMoi)
        {
            MatKhau = mkMoi;
        }

        public void KhoaTaiKhoan()
        {
            TrangThai = false;
        }

        public void MoTaiKhoan()
        {
            TrangThai = true;
        }

        public override string ToString()
        {
            return $"{TenDangNhap,-15} | ******** | {ChuTaiKhoan.HoTen,-25} | {(TrangThai ? "Đang hoạt động" : "Đã khóa")}";
        }
    }
}