using System;
using System.Collections.Generic;

namespace MenuProject
{
    public class Bai03
    {
        int[,] maTran;
        int soDong;
        int soCot;

        public void Run()
        {
            bool dangChay = true;
            Console.WriteLine("--- BÀI 3: CHƯƠNG TRÌNH MA TRẬN ---");


            while (maTran == null)
            {
                NhapMaTran();
                if (maTran == null)
                {
                    Console.WriteLine("Nhập liệu không thành công. Vui lòng thử lại.");
                    Console.WriteLine("(Nhấn Enter để thử lại...)");
                    Console.ReadLine();
                    Console.Clear(); 
                    Console.WriteLine("--- BÀI 3: CHƯƠNG TRÌNH MA TRẬN ---");
                }
            }
            XuatMaTran();

            do
            {
                Console.WriteLine("\n--- MENU CHỨC NĂNG MA TRẬN ---");
                Console.WriteLine("a. Tìm kiếm một phần tử");
                Console.WriteLine("b. Xuất các số nguyên tố");
                Console.WriteLine("c. Tìm dòng có nhiều số nguyên tố nhất");
                Console.WriteLine("0. Quay lại Menu chính");
                Console.Write("Vui lòng chọn chức năng: ");
                string luaChon = Console.ReadLine();

                switch (luaChon)
                {
                    case "a":
                        TimKiemPhanTu();
                        break;
                    case "b":
                        XuatSoNguyenTo();
                        break;
                    case "c":
                        TimDongNhieuSoNguyenToNhat();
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

        void NhapMaTran()
        {
            try
            {
                Console.Write("Nhập số dòng: ");
                int tempDong = int.Parse(Console.ReadLine());
                Console.Write("Nhập số cột: ");
                int tempCot = int.Parse(Console.ReadLine());

                // Thêm kiểm tra validation
                if (tempDong <= 0 || tempCot <= 0)
                {
                    Console.WriteLine("Lỗi: Số dòng và số cột phải là số dương (lớn hơn 0).");
                    return; // Thoát hàm, maTran vẫn là null
                }

                int[,] tempMaTran = new int[tempDong, tempCot];

                Console.WriteLine("Bắt đầu nhập các phần tử cho ma trận:");
                for (int i = 0; i < tempDong; i++)
                {
                    for (int j = 0; j < tempCot; j++)
                    {
                        Console.Write($"Nhập phần tử [{i + 1},{j + 1}]: ");
                        tempMaTran[i, j] = int.Parse(Console.ReadLine());
                    }
                }

            
                maTran = tempMaTran;
                soDong = tempDong;
                soCot = tempCot;

                Console.WriteLine("Đã nhập ma trận thành công.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Lỗi: Vui lòng chỉ nhập số nguyên.");
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Đã xảy ra lỗi: {ex.Message}");
                
            }
        }

        void XuatMaTran()
        {
            if (maTran == null)
            {
                Console.WriteLine("Lỗi: Ma trận chưa được nhập.");
                return;
            }

            Console.WriteLine("\nMa trận của bạn:");
            for (int i = 0; i < soDong; i++)
            {
                for (int j = 0; j < soCot; j++)
                {
                    Console.Write($"{maTran[i, j],5}\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine();
        }

        void TimKiemPhanTu()
        {
            if (maTran == null)
            {
                Console.WriteLine("Lỗi: Ma trận chưa được nhập.");
                return;
            }

            try
            {
                Console.Write("Nhập số nguyên cần tìm: ");
                int soCanTim = int.Parse(Console.ReadLine());
                bool timThay = false;

                for (int i = 0; i < soDong; i++)
                {
                    for (int j = 0; j < soCot; j++)
                    {
                        if (maTran[i, j] == soCanTim)
                        {
                            Console.WriteLine($"Tìm thấy '{soCanTim}' tại vị trí: Dòng {i + 1}, Cột {j + 1}");
                            timThay = true;
                        }
                    }
                }

                if (!timThay)
                {
                    Console.WriteLine($"Không tìm thấy phần tử '{soCanTim}' trong ma trận.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Lỗi: Vui lòng chỉ nhập số nguyên.");
            }
        }

        void XuatSoNguyenTo()
        {
            if (maTran == null)
            {
                Console.WriteLine("Lỗi: Ma trận chưa được nhập.");
                return;
            }

            Console.Write("Các số nguyên tố trong ma trận: ");
            bool coSoNguyenTo = false;
            for (int i = 0; i < soDong; i++)
            {
                for (int j = 0; j < soCot; j++)
                {
                    if (IsPrime(maTran[i, j]))
                    {
                        Console.Write(maTran[i, j] + " ");
                        coSoNguyenTo = true;
                    }
                }
            }

            if (!coSoNguyenTo)
            {
                Console.Write("(Không có số nguyên tố nào)");
            }
            Console.WriteLine();
        }

        void TimDongNhieuSoNguyenToNhat()
        {
            if (maTran == null)
            {
                Console.WriteLine("Lỗi: Ma trận chưa được nhập.");
                return;
            }

            int dongNhieuNhat = -1;
            int maxSoLuong = -1; 

            for (int i = 0; i < soDong; i++)
            {
                int soLuongHienTai = 0;
                for (int j = 0; j < soCot; j++)
                {
                    if (IsPrime(maTran[i, j]))
                    {
                        soLuongHienTai++;
                    }
                }

                if (soLuongHienTai > maxSoLuong)
                {
                    maxSoLuong = soLuongHienTai;
                    dongNhieuNhat = i;
                }
            }

            if (maxSoLuong > 0)
            {
                Console.WriteLine($"Dòng có nhiều số nguyên tố nhất là: Dòng {dongNhieuNhat + 1} (với {maxSoLuong} số nguyên tố).");
            }
            else
            {
                Console.WriteLine("Không tìm thấy số nguyên tố nào trong ma trận.");
            }
        }

        bool IsPrime(int n)
        {
            if (n < 2)
            {
                return false;
            }
            for (int i = 2; i * i <= n; i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

    }
}
