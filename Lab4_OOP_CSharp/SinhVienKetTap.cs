namespace Lab4_OOP_CSharp
{
    public class SinhVienKetTap
    {
        public Nguoi ThongTinCaNhan { get; set; }
        public string MaSV { get; set; }
        public string Lop { get; set; }
        public double DiemTB { get; set; }
        public SinhVienKetTap()
        {
        }
        public SinhVienKetTap(Nguoi thongTinCaNhan, string maSV, string lop, double diemTB)
        {
            ThongTinCaNhan = thongTinCaNhan;



            MaSV = maSV;
            Lop = lop;
            DiemTB = diemTB;
        }
        public string XepLoai()
        {
            if (DiemTB >= 8.0) return "Giỏi";
            if (DiemTB >= 6.5) return "Khá";
            if (DiemTB >= 5.0) return "Trung bình";
            return "Yếu";
        }
        public string HienThiThongTin()
        {
            return $"Sinh viên kết tập | {ThongTinCaNhan.HoTen,-25} | " +
            $"{ThongTinCaNhan.CMND,-12} | {ThongTinCaNhan.QueQuan,-15} | " +
            $"{MaSV,-10} | {Lop,-12} | {DiemTB,5:F2} | {XepLoai()}";
        }
    }
}