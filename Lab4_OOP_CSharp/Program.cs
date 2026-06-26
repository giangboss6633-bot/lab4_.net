using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab4_OOP_CSharp
{
    internal class Program
    {
        static List<Nguoi> danhSach = new List<Nguoi>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            TaoDuLieuMau();

            int chon;
            do
            {
                Console.Clear();
                Console.WriteLine("========== MENU LAB 4 - BÀI 1 ĐẾN BÀI 10 ==========");
                Console.WriteLine("1. Bài 1 - Hiển thị lớp Người");
                Console.WriteLine("2. Bài 2 - Hiển thị Sinh viên kế thừa");
                Console.WriteLine("3. Bài 3 - Hiển thị Sinh viên kết tập");
                Console.WriteLine("4. Bài 4 - Hiển thị Giảng viên");
                Console.WriteLine("5. Bài 5 - Danh sách Người và đa hình");
                Console.WriteLine("6. Bài 6 - Quản lý Nhân viên");
                Console.WriteLine("7. Bài 7 - Quản lý Lớp học");
                Console.WriteLine("8. Bài 8 - So sánh kế thừa và kết tập");
                Console.WriteLine("9. Bài 9 - Quản lý Tài khoản");
                Console.WriteLine("10. Bài 10 - Menu quản lý tổng hợp");
                Console.WriteLine("0. Thoát");
                Console.WriteLine("===================================================");
                Console.Write("Nhập lựa chọn: ");

                chon = int.Parse(Console.ReadLine());

                Console.Clear();

                switch (chon)
                {
                    case 1:
                        Bai1_Nguoi();
                        break;
                    case 2:
                        Bai2_SinhVienKeThua();
                        break;
                    case 3:
                        Bai3_SinhVienKetTap();
                        break;
                    case 4:
                        Bai4_GiangVien();
                        break;
                    case 5:
                        Bai5_DaHinh();
                        break;
                    case 6:
                        Bai6_NhanVien();
                        break;
                    case 7:
                        Bai7_LopHoc();
                        break;
                    case 8:
                        Bai8_SoSanh();
                        break;
                    case 9:
                        Bai9_TaiKhoan();
                        break;
                    case 10:
                        Bai10_MenuTongHop();
                        break;
                    case 0:
                        Console.WriteLine("Đã thoát chương trình.");
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ.");
                        break;
                }

                if (chon != 0)
                {
                    Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
                    Console.ReadKey();
                }

            } while (chon != 0);
        }

        // ================= DỮ LIỆU MẪU =================

        static void TaoDuLieuMau()
        {
            danhSach.Add(new SinhVienKeThua("Nguyễn Văn An", "012345678", "Hà Nội", "Sinh viên năm 2", "SV001", "DCCNTT12.10", 8.2));
            danhSach.Add(new SinhVienKeThua("Trần Thị Bình", "098765432", "Bắc Ninh", "Sinh viên năm 2", "SV002", "DCCNTT12.10", 6.8));

            danhSach.Add(new GiangVien("Lê Văn Cường", "111222333", "Hưng Yên", "Giảng viên cơ hữu", "GV001", "Công nghệ phần mềm", 45, 120000));
            danhSach.Add(new GiangVien("Phạm Thị Dung", "444555666", "Hải Dương", "Giảng viên thỉnh giảng", "GV002", "Hệ thống thông tin", 30, 150000));

            danhSach.Add(new NhanVien("Đỗ Văn Hùng", "555666777", "Nam Định", "Nhân viên hành chính", "NV001", "Phòng đào tạo", 5000000, 2.5));
        }

        // ================= BÀI 1 =================

        static void Bai1_Nguoi()
        {
            Console.WriteLine("===== BÀI 1: XÂY DỰNG LỚP NGƯỜI =====");

            Nguoi nguoi = new Nguoi("Nguyễn Văn Nam", "123456789", "Hà Nội", "Thông tin cá nhân");

            Console.WriteLine(nguoi);
        }

        // ================= BÀI 2 =================

        static void Bai2_SinhVienKeThua()
        {
            Console.WriteLine("===== BÀI 2: SINH VIÊN KẾ THỪA =====");

            SinhVienKeThua sv = new SinhVienKeThua(
                "Nguyễn Văn An",
                "012345678",
                "Hà Nội",
                "Sinh viên năm 2",
                "SV001",
                "DCCNTT12.10",
                8.2
            );

            Console.WriteLine(sv);
        }

        // ================= BÀI 3 =================

        static void Bai3_SinhVienKetTap()
        {
            Console.WriteLine("===== BÀI 3: SINH VIÊN KẾT TẬP =====");

            Nguoi thongTin = new Nguoi("Hoàng Văn Nam", "777888999", "Nam Định", "Thông tin cá nhân");

            SinhVienKetTap sv = new SinhVienKetTap(
                thongTin,
                "SV003",
                "DCCNTT13.10",
                7.5
            );

            Console.WriteLine(sv.HienThiThongTin());
        }

        // ================= BÀI 4 =================

        static void Bai4_GiangVien()
        {
            Console.WriteLine("===== BÀI 4: GIẢNG VIÊN =====");

            GiangVien gv = new GiangVien(
                "Lê Văn Cường",
                "111222333",
                "Hưng Yên",
                "Giảng viên cơ hữu",
                "GV001",
                "Công nghệ phần mềm",
                45,
                120000
            );

            Console.WriteLine(gv);
        }

        // ================= BÀI 5 =================

        static void Bai5_DaHinh()
        {
            Console.WriteLine("===== BÀI 5: QUẢN LÝ DANH SÁCH NGƯỜI BẰNG ĐA HÌNH =====");

            foreach (Nguoi item in danhSach)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n=> Cùng gọi ToString(), nhưng sinh viên, giảng viên, nhân viên hiển thị khác nhau.");
            Console.WriteLine("=> Đây là tính đa hình trong C#.");
        }

        // ================= BÀI 6 =================

        static void Bai6_NhanVien()
        {
            Console.WriteLine("===== BÀI 6: QUẢN LÝ NHÂN VIÊN =====");

            NhanVien nv = new NhanVien(
                "Đỗ Văn Hùng",
                "555666777",
                "Nam Định",
                "Nhân viên hành chính",
                "NV001",
                "Phòng đào tạo",
                5000000,
                2.5
            );

            Console.WriteLine(nv);
        }

        // ================= BÀI 7 =================

        static void Bai7_LopHoc()
        {
            Console.WriteLine("===== BÀI 7: QUẢN LÝ LỚP HỌC =====");

            GiangVien gvcn = new GiangVien(
                "Nguyễn Văn Minh",
                "123456789",
                "Hà Nội",
                "Giáo viên chủ nhiệm",
                "GV003",
                "Công nghệ thông tin",
                40,
                120000
            );

            LopHoc lop = new LopHoc("CNTT01", "Công nghệ thông tin 01", gvcn);

            lop.ThemSinhVien(new SinhVienKeThua("Phạm Văn A", "111111111", "Hà Nội", "Sinh viên", "SV004", "CNTT01", 8.5));
            lop.ThemSinhVien(new SinhVienKeThua("Trần Thị B", "222222222", "Bắc Ninh", "Sinh viên", "SV005", "CNTT01", 7.0));
            lop.ThemSinhVien(new SinhVienKeThua("Lê Văn C", "333333333", "Hải Dương", "Sinh viên", "SV006", "CNTT01", 9.0));

            lop.HienThiThongTin();
        }

        // ================= BÀI 8 =================

        static void Bai8_SoSanh()
        {
            Console.WriteLine("===== BÀI 8: SO SÁNH KẾ THỪA VÀ KẾT TẬP =====");

            SinhVienKeThua svKeThua = new SinhVienKeThua(
                "Hoàng Văn Nam",
                "777888999",
                "Nam Định",
                "Sinh viên kế thừa",
                "SV007",
                "DCCNTT13.10",
                7.5
            );

            Nguoi thongTin = new Nguoi("Hoàng Văn Nam", "777888999", "Nam Định", "Thông tin cá nhân");

            SinhVienKetTap svKetTap = new SinhVienKetTap(
                thongTin,
                "SV007",
                "DCCNTT13.10",
                7.5
            );

            Console.WriteLine("Mô hình kế thừa:");
            Console.WriteLine(svKeThua);
            Console.WriteLine("=> SinhVienKeThua là một Người.");

            Console.WriteLine();

            Console.WriteLine("Mô hình kết tập:");
            Console.WriteLine(svKetTap.HienThiThongTin());
            Console.WriteLine("=> SinhVienKetTap có một thông tin cá nhân kiểu Người.");
        }

        // ================= BÀI 9 =================

        static void Bai9_TaiKhoan()
        {
            Console.WriteLine("===== BÀI 9: QUẢN LÝ TÀI KHOẢN =====");

            Nguoi nguoi = new Nguoi("Nguyễn Văn Tài", "999888777", "Hà Nội", "Chủ tài khoản");

            TaiKhoan tk = new TaiKhoan(
                "nguyenvantai",
                "123456",
                nguoi
            );

            Console.WriteLine("Tài khoản ban đầu:");
            Console.WriteLine(tk);

            tk.DoiMatKhau("654321");
            tk.KhoaTaiKhoan();

            Console.WriteLine("\nSau khi đổi mật khẩu và khóa tài khoản:");
            Console.WriteLine(tk);

            tk.MoTaiKhoan();

            Console.WriteLine("\nSau khi mở lại tài khoản:");
            Console.WriteLine(tk);
        }

        // ================= BÀI 10 =================

        static void Bai10_MenuTongHop()
        {
            int chon;

            do
            {
                Console.Clear();
                Console.WriteLine("========== BÀI 10: MENU QUẢN LÝ TỔNG HỢP ==========");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Thêm giảng viên");
                Console.WriteLine("3. Thêm nhân viên");
                Console.WriteLine("4. Hiển thị toàn bộ danh sách");
                Console.WriteLine("5. Tìm kiếm theo họ tên");
                Console.WriteLine("6. Thống kê số lượng theo vai trò");
                Console.WriteLine("0. Quay lại menu chính");
                Console.WriteLine("===================================================");
                Console.Write("Nhập lựa chọn: ");

                chon = int.Parse(Console.ReadLine());

                Console.Clear();

                switch (chon)
                {
                    case 1:
                        ThemSinhVien();
                        break;
                    case 2:
                        ThemGiangVien();
                        break;
                    case 3:
                        ThemNhanVien();
                        break;
                    case 4:
                        HienThiDanhSach();
                        break;
                    case 5:
                        TimKiemTheoTen();
                        break;
                    case 6:
                        ThongKeVaiTro();
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ.");
                        break;
                }

                if (chon != 0)
                {
                    Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
                    Console.ReadKey();
                }

            } while (chon != 0);
        }

        // ================= HÀM PHỤ CHO BÀI 10 =================

        static void ThemSinhVien()
        {
            Console.WriteLine("===== THÊM SINH VIÊN =====");

            Console.Write("Họ tên: ");
            string hoTen = Console.ReadLine();

            Console.Write("CMND: ");
            string cmnd = Console.ReadLine();

            Console.Write("Quê quán: ");
            string queQuan = Console.ReadLine();

            Console.Write("Ghi chú: ");
            string ghiChu = Console.ReadLine();

            Console.Write("Mã sinh viên: ");
            string maSV = Console.ReadLine();

            Console.Write("Lớp: ");
            string lop = Console.ReadLine();

            Console.Write("Điểm trung bình: ");
            double diemTB = double.Parse(Console.ReadLine());

            SinhVienKeThua sv = new SinhVienKeThua(hoTen, cmnd, queQuan, ghiChu, maSV, lop, diemTB);
            danhSach.Add(sv);

            Console.WriteLine("Đã thêm sinh viên thành công.");
        }

        static void ThemGiangVien()
        {
            Console.WriteLine("===== THÊM GIẢNG VIÊN =====");

            Console.Write("Họ tên: ");
            string hoTen = Console.ReadLine();

            Console.Write("CMND: ");
            string cmnd = Console.ReadLine();

            Console.Write("Quê quán: ");
            string queQuan = Console.ReadLine();

            Console.Write("Ghi chú: ");
            string ghiChu = Console.ReadLine();

            Console.Write("Mã giảng viên: ");
            string maGV = Console.ReadLine();

            Console.Write("Bộ môn: ");
            string boMon = Console.ReadLine();

            Console.Write("Số giờ dạy: ");
            int soGioDay = int.Parse(Console.ReadLine());

            Console.Write("Đơn giá giờ: ");
            double donGiaGio = double.Parse(Console.ReadLine());

            GiangVien gv = new GiangVien(hoTen, cmnd, queQuan, ghiChu, maGV, boMon, soGioDay, donGiaGio);
            danhSach.Add(gv);

            Console.WriteLine("Đã thêm giảng viên thành công.");
        }

        static void ThemNhanVien()
        {
            Console.WriteLine("===== THÊM NHÂN VIÊN =====");

            Console.Write("Họ tên: ");
            string hoTen = Console.ReadLine();

            Console.Write("CMND: ");
            string cmnd = Console.ReadLine();

            Console.Write("Quê quán: ");
            string queQuan = Console.ReadLine();

            Console.Write("Ghi chú: ");
            string ghiChu = Console.ReadLine();

            Console.Write("Mã nhân viên: ");
            string maNV = Console.ReadLine();

            Console.Write("Phòng ban: ");
            string phongBan = Console.ReadLine();

            Console.Write("Lương cơ bản: ");
            double luongCoBan = double.Parse(Console.ReadLine());

            Console.Write("Hệ số lương: ");
            double heSoLuong = double.Parse(Console.ReadLine());

            NhanVien nv = new NhanVien(hoTen, cmnd, queQuan, ghiChu, maNV, phongBan, luongCoBan, heSoLuong);
            danhSach.Add(nv);

            Console.WriteLine("Đã thêm nhân viên thành công.");
        }

        static void HienThiDanhSach()
        {
            Console.WriteLine("===== DANH SÁCH NGƯỜI TRONG HỆ THỐNG =====");

            foreach (Nguoi item in danhSach)
            {
                Console.WriteLine(item);
            }
        }

        static void TimKiemTheoTen()
        {
            Console.Write("Nhập họ tên cần tìm: ");
            string tuKhoa = Console.ReadLine().ToLower();

            bool timThay = false;

            foreach (Nguoi item in danhSach)
            {
                if (item.HoTen.ToLower().Contains(tuKhoa))
                {
                    Console.WriteLine(item);
                    timThay = true;
                }
            }

            if (!timThay)
            {
                Console.WriteLine("Không tìm thấy người có họ tên phù hợp.");
            }
        }

        static void ThongKeVaiTro()
        {
            int soSinhVien = danhSach.Count(x => x is SinhVienKeThua);
            int soGiangVien = danhSach.Count(x => x is GiangVien);
            int soNhanVien = danhSach.Count(x => x is NhanVien);

            Console.WriteLine("===== THỐNG KÊ THEO VAI TRÒ =====");
            Console.WriteLine($"Số sinh viên : {soSinhVien}");
            Console.WriteLine($"Số giảng viên: {soGiangVien}");
            Console.WriteLine($"Số nhân viên : {soNhanVien}");
            Console.WriteLine($"Tổng cộng    : {danhSach.Count}");
        }
    }
}