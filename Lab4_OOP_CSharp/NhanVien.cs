using System;

namespace Lab4_OOP_CSharp
{
    public class NhanVien : Nguoi
    {
        public string MaNV { get; set; }
        public string PhongBan { get; set; }
        public double LuongCoBan { get; set; }
        public double HeSoLuong { get; set; }

        public NhanVien()
        {

        }

        public NhanVien(
            string hoTen,
            string cmnd,
            string queQuan,
            string ghiChu,
            string maNV,
            string phongBan,
            double luongCoBan,
            double heSoLuong)
            : base(hoTen, cmnd, queQuan, ghiChu)
        {
            MaNV = maNV;
            PhongBan = phongBan;
            LuongCoBan = luongCoBan;
            HeSoLuong = heSoLuong;
        }

        public override string LayVaiTro()
        {
            return "Nhân viên";
        }

        public double TinhLuong()
        {
            return LuongCoBan * HeSoLuong;
        }

        public override string ToString()
        {
            return base.ToString()
                + $" | {MaNV,-10} | {PhongBan,-15} | {LuongCoBan,10:N0} | {HeSoLuong,4:F1} | {TinhLuong(),12:N0}";
        }
    }
}