namespace Lab4_OOP_CSharp
{
    public class GiangVien : Nguoi
    {
        public string MaGV { get; set; }
        public string BoMon { get; set; }
        public int SoGioDay { get; set; }
        public double DonGiaGio { get; set; }
        public GiangVien()
        {
        }
        public GiangVien(string hoTen, string cmnd, string queQuan, string ghiChu, string maGV, string boMon, int soGioDay, double donGiaGio)
        : base(hoTen, cmnd, queQuan, ghiChu)
        {
            MaGV = maGV;
            BoMon = boMon;
            SoGioDay = soGioDay;
            DonGiaGio = donGiaGio;
        }
        public override string LayVaiTro()
        {
            return "Giảng viên";
        }
        public double TinhThuNhap()
        {




        return SoGioDay * DonGiaGio;
        }
        public override string ToString()
        {
            return base.ToString()
            + $" | {MaGV,-10} | {BoMon,-20} | {SoGioDay,5} | " +
            $"{DonGiaGio,12:N0} | {TinhThuNhap(),12:N0}";
        }
    }
}

