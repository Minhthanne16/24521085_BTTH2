using System;
using System.Collections.Generic;

namespace MenuProject
{
    public class KhuDat
    {
        public string DiaDiem { get; protected set; }
        public double GiaBan { get; protected set; }
        public double DienTich { get; protected set; }

        public virtual void Nhap()
        {
            // --- Địa điểm (Kiểm tra rỗng) ---
            while (true)
            {
                Console.Write(" - Địa điểm: ");
                DiaDiem = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(DiaDiem))
                {
                    break; // Hợp lệ, thoát vòng lặp
                }
                Console.WriteLine("Lỗi: Địa điểm không được để trống. Vui lòng nhập lại.");
            }

            // --- Giá bán (Kiểm tra định dạng & số không âm) ---
            while (true)
            {
                try
                {
                    Console.Write(" - Giá bán (VND): ");
                    GiaBan = double.Parse(Console.ReadLine());
                    if (GiaBan >= 0)
                    {
                        break; // Hợp lệ, thoát vòng lặp
                    }
                    else
                    {
                        Console.WriteLine("Lỗi: Giá bán phải là số không âm. Vui lòng nhập lại.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Lỗi: Nhập sai định dạng số. Vui lòng nhập lại.");
                }
            }

            // --- Diện tích (Kiểm tra định dạng & số dương) ---
            while (true)
            {
                try
                {
                    Console.Write(" - Diện tích (m2): ");
                    DienTich = double.Parse(Console.ReadLine());
                    if (DienTich > 0)
                    {
                        break; // Hợp lệ, thoát vòng lặp
                    }
                    else
                    {
                        Console.WriteLine("Lỗi: Diện tích phải là một số dương. Vui lòng nhập lại.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Lỗi: Nhập sai định dạng số. Vui lòng nhập lại.");
                }
            }
        }

        public virtual void Xuat()
        {
            // Giữ nguyên định dạng của bạn (Write cho dòng đầu)
            Console.Write($"  - Địa điểm: {DiaDiem}");
            Console.WriteLine($"  - Giá bán: {GiaBan:N0} VND");
            Console.WriteLine($"  - Diện tích: {DienTich} m2");
        }
    }

    public class NhaPho : KhuDat
    {
        public int NamXayDung { get; protected set; }
        public int SoTang { get; protected set; }

        public override void Nhap()
        {
            Console.WriteLine("--- Nhập thông tin Nhà Phố ---");
            base.Nhap(); // Gọi hàm Nhap() của KhuDat (đã được sửa)

            // --- Năm xây dựng (Kiểm tra định dạng & logic) ---
            while (true)
            {
                try
                {
                    Console.Write(" - Năm xây dựng: ");
                    NamXayDung = int.Parse(Console.ReadLine());
                    if (NamXayDung > 0 && NamXayDung <= DateTime.Now.Year)
                    {
                        break; // Hợp lệ, thoát vòng lặp
                    }
                    else
                    {
                        Console.WriteLine($"Lỗi: Năm xây dựng phải là số dương và không lớn hơn {DateTime.Now.Year}. Vui lòng nhập lại.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Lỗi: Nhập sai định dạng số. Vui lòng nhập lại.");
                }
            }

            // --- Số tầng (Kiểm tra định dạng & số dương) ---
            while (true)
            {
                try
                {
                    Console.Write(" - Số tầng: ");
                    SoTang = int.Parse(Console.ReadLine());
                    if (SoTang > 0)
                    {
                        break; // Hợp lệ, thoát vòng lặp
                    }
                    else
                    {
                        Console.WriteLine("Lỗi: Số tầng phải là số dương. Vui lòng nhập lại.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Lỗi: Nhập sai định dạng số. Vui lòng nhập lại.");
                }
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

    public class ChungCu : KhuDat
    {
        public int Tang { get; protected set; }

        public override void Nhap()
        {
            Console.WriteLine("--- Nhập thông tin Chung Cư ---");
            base.Nhap(); // Gọi hàm Nhap() của KhuDat (đã được sửa)

            // --- Tầng (Kiểm tra định dạng) ---
            while (true)
            {
                try
                {
                    Console.Write(" - Tầng: ");
                    Tang = int.Parse(Console.ReadLine());
                    if (Tang != 0)
                    {
                        break; // Hợp lệ (cho phép tầng âm, ví dụ -1, -2 cho tầng hầm)
                    }
                    else
                    {
                        Console.WriteLine("Lỗi: Tầng không thể là 0. Vui lòng nhập lại.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Lỗi: Nhập sai định dạng số. Vui lòng nhập lại.");
                }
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
