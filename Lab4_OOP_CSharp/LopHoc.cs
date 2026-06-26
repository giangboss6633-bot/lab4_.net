using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab4_OOP_CSharp
{
    public class LopHoc
    {
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public GiangVien GVCN { get; set; }

        public List<SinhVienKeThua> DanhSachSinhVien { get; set; }

        public LopHoc()
        {
            DanhSachSinhVien = new List<SinhVienKeThua>();
        }

        public LopHoc(string maLop, string tenLop, GiangVien gvcn)
        {
            MaLop = maLop;
            TenLop = tenLop;
            GVCN = gvcn;
            DanhSachSinhVien = new List<SinhVienKeThua>();
        }

        public void ThemSinhVien(SinhVienKeThua sv)
        {
            DanhSachSinhVien.Add(sv);
        }

        public void HienThiThongTin()
        {
            Console.WriteLine($"Mã lớp : {MaLop}");
            Console.WriteLine($"Tên lớp: {TenLop}");
            Console.WriteLine($"GVCN   : {GVCN.HoTen}");

            Console.WriteLine("\nDanh sách sinh viên");

            foreach (var sv in DanhSachSinhVien)
            {
                Console.WriteLine(sv);
            }
        }

        public SinhVienKeThua TimSinhVienGioiNhat()
        {
            return DanhSachSinhVien.OrderByDescending(x => x.DiemTB).FirstOrDefault();
        }

        public double TinhDiemTrungBinhLop()
        {
            if (DanhSachSinhVien.Count == 0)
                return 0;

            return DanhSachSinhVien.Average(x => x.DiemTB);
        }
    }
}