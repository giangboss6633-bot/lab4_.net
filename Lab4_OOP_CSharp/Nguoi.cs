using System;
namespace Lab4_OOP_CSharp
{
    public class Nguoi
    {
        public string HoTen { get; set; }
        public string CMND { get; set; }
        public string QueQuan { get; set; }
        public string GhiChu { get; set; }
        public Nguoi()
        {
        }
        public Nguoi(string hoTen, string cmnd, string queQuan, string ghiChu)
        {
            HoTen = hoTen;
            CMND = cmnd;
            QueQuan = queQuan;
            GhiChu = ghiChu;
        }
        public virtual string LayVaiTro()
        {
            return "Người";
        }
        public override string ToString()
        {
            return $"{LayVaiTro(),-15} | {HoTen,-25} | {CMND,-12} | {QueQuan,-15} | {GhiChu}";
        }
    }
}