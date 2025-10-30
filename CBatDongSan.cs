using System;
using System.Collections.Generic;

namespace MenuProject
{
    public class BatDongSan
    {
        public string DiaDiem { get; protected set; }
        public double GiaBan { get; protected set; }
        public double DienTich { get; protected set; }

        public virtual void Nhap()
        {
            try
            {
                Console.Write(" - Địa điểm: ");
                DiaDiem = Console.ReadLine();
                Console.Write(" - Giá bán (VND): ");
                GiaBan = double.Parse(Console.ReadLine());
                Console.Write(" - Diện tích (m2): ");
                DienTich = double.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Lỗi: Nhập sai định dạng số.");
            }
        }

        public virtual void Xuat()
        {
            Console.WriteLine($"\n  - Địa điểm: {DiaDiem}");
            Console.WriteLine($"  - Giá bán: {GiaBan:N0} VND"); 
            Console.WriteLine($"  - Diện tích: {DienTich} m2");
        }
    }


    public class KhuDat : BatDongSan
    {
        public override void Nhap()
        {
            Console.WriteLine("--- Nhập thông tin Khu Đất ---");
            base.Nhap();
        }


        public override void Xuat()
        {
            Console.WriteLine("--- [KHU ĐẤT] ---");
            base.Xuat();
        }
    }

    public class NhaPho : BatDongSan
    {
        public int NamXayDung { get; protected set; }
        public int SoTang { get; protected set; }

        public override void Nhap()
        {
            Console.WriteLine("--- Nhập thông tin Nhà Phố ---");
            base.Nhap(); 

            try
            {
                Console.Write(" - Năm xây dựng: ");
                NamXayDung = int.Parse(Console.ReadLine());
                Console.Write(" - Số tầng: ");
                SoTang = int.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Lỗi: Nhập sai định dạng số.");
            }
        }

        public override void Xuat()
        {
            Console.WriteLine("--- [NHÀ PHỐ] ---");
            base.Xuat(); 

            Console.WriteLine($"  - Năm xây dựng: {NamXayDung}");
            Console.WriteLine($"  - Số tầng: {SoTang}");
        }
    }

    public class ChungCu : BatDongSan
    {
        public int Tang { get; protected set; }

        public override void Nhap()
        {
            Console.WriteLine("--- Nhập thông tin Chung Cư ---");
            base.Nhap();
            try
            {
                Console.Write(" - Tầng: ");
                Tang = int.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Lỗi: Nhập sai định dạng số.");
            }
        }

        public override void Xuat()
        {
            Console.WriteLine("--- [CHUNG CƯ] ---");
            base.Xuat();

            Console.WriteLine($"  - Tầng: {Tang}");
        }
    }
}
