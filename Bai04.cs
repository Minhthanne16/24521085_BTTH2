using System;
using System.Linq;

namespace MenuProject
{
    public class Bai04
    {
        public void Run()
        {
            Console.Clear();
            Console.WriteLine("--- BÀI 4: CHƯƠNG TRÌNH PHÂN SỐ ---");

            CPhanSo[] dayPhanSo = NhapDayPhanSo();

            if (dayPhanSo == null)
            {
                return;
            }

            bool dangChay = true;
            do
            {
                Console.WriteLine("\n--- CHỌN THAO TÁC TRÊN DÃY ---");
    
                Console.WriteLine("1. Tìm phân số lớn nhất");
                Console.WriteLine("2. Sắp xếp dãy tăng dần");
                Console.WriteLine("0. Quay lại Menu chính");
                Console.Write("Vui lòng chọn chức năng: ");
                string luaChon = Console.ReadLine();

                switch (luaChon)
                {
                    case "1":
                        TimPhanSoLonNhat(dayPhanSo);
                        break;
                    case "2":
                        SapXepTangDan(dayPhanSo);
                        break;
                    case "0":
                        dangChay = false;
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại.");
                        break;
                }

                if (dangChay)
                {
                    Console.WriteLine("\n(Nhấn phím Enter để tiếp tục...)");
                    Console.ReadLine();
                }

            } while (dangChay);
        }

        CPhanSo[] NhapDayPhanSo()
        {
            int n = 0;
            while (n <= 0)
            {
                try
                {
                    Console.Write("Nhập số lượng phân số trong dãy: ");
                    n = int.Parse(Console.ReadLine());
                    if (n <= 0) Console.WriteLine("Vui lòng nhập số dương (lớn hơn 0).");
                }
                catch { Console.WriteLine("Vui lòng nhập số nguyên."); }
            }

            CPhanSo[] dayPhanSo = new CPhanSo[n];
            for (int i = 0; i < n; i++)
            {
                dayPhanSo[i] = NhapPhanSo($"thứ {i + 1}");
            }

            Console.WriteLine("\nĐã nhập xong! Dãy phân số của bạn là:");
            InDayPhanSo(dayPhanSo);

            return dayPhanSo;
        }

        void InDayPhanSo(CPhanSo[] dayPhanSo)
        {
            if (dayPhanSo == null || dayPhanSo.Length == 0)
            {
                Console.WriteLine("Dãy phân số rỗng.");
                return;
            }
            Console.WriteLine(string.Join("; ", dayPhanSo.Select(ps => ps.ToString())));
        }

        void TimPhanSoLonNhat(CPhanSo[] dayPhanSo)
        {
            if (dayPhanSo == null || dayPhanSo.Length == 0)
            {
                Console.WriteLine("Không thể tìm max từ dãy rỗng.");
                return;
            }

            CPhanSo max = dayPhanSo[0];
            for (int i = 1; i < dayPhanSo.Length; i++)
            {
                if (dayPhanSo[i] > max)
                {
                    max = dayPhanSo[i];
                }
            }
            Console.WriteLine($"Phân số lớn nhất trong dãy là: {max}");
        }

        void SapXepTangDan(CPhanSo[] dayPhanSo)
        {
            if (dayPhanSo == null || dayPhanSo.Length == 0)
            {
                Console.WriteLine("Dãy rỗng, không có gì để sắp xếp.");
                return;
            }

            CPhanSo[] tempArray = (CPhanSo[])dayPhanSo.Clone();

            Array.Sort(tempArray);

            Console.WriteLine("Dãy phân số sau khi sắp xếp tăng dần:");
            InDayPhanSo(tempArray);
        }

        CPhanSo NhapPhanSo(string ten)
        {
            int tu, mau;
            while (true)
            {
                try
                {
                    Console.Write($"Nhập tử số cho phân số {ten}: ");
                    tu = int.Parse(Console.ReadLine());

                    Console.Write($"Nhập mẫu số cho phân số {ten}: ");
                    mau = int.Parse(Console.ReadLine());

                    if (mau == 0)
                    {
                        Console.WriteLine("Lỗi: Mẫu số không được bằng 0. Vui lòng nhập lại.");
                    }
                    else
                    {
                        return new CPhanSo(tu, mau);
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Lỗi: Vui lòng chỉ nhập số nguyên.");
                }
            }
        }
    }
}

