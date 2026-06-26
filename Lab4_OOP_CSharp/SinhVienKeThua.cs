namespace Lab4_OOP_CSharp
{
    public class SinhVienKeThua : Nguoi
    {
        public string MaSV { get; set; }
        public string Lop { get; set; }
        public double DiemTB { get; set; }

    
public SinhVienKeThua()
        {
        }
        public SinhVienKeThua(string hoTen, string cmnd, string queQuan, string ghiChu,
        string maSV, string lop, double diemTB) : base(hoTen, cmnd, queQuan, ghiChu)
        {
            MaSV = maSV;
            Lop = lop;
            DiemTB = diemTB;
        }
        public override string LayVaiTro()
        {
            return "Sinh viên";
        }
        public string XepLoai()
        {
            if (DiemTB >= 8.0) return "Giỏi";
            if (DiemTB >= 6.5) return "Khá";
            if (DiemTB >= 5.0) return "Trung bình";
            return "Yếu";
        }
        public override string ToString()
        {
            return base.ToString()
            + $" | {MaSV,-10} | {Lop,-12} | {DiemTB,5:F2} | {XepLoai()}";
        }
    }
}