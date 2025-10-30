using System;
using System.Collections.Generic;
using System.Linq;

namespace MenuProject
{
    public class Bai05
    {
        List<KhuDat> danhSachKhuDat = new List<KhuDat>();

        public void Run()
        {
            bool dangChay = true;
            do
            {
                Console.Clear();
                Console.WriteLine("--- BÀI 5: QUẢN LÝ ĐỊA ỐC ĐẠI PHÚ ---");
                Console.WriteLine("1. Nhập danh sách khu đất (Khu Đất, Nhà Phố, Chung Cư)");
                Console.WriteLine("2. Xuất danh sách (toàn bộ)");
                Console.WriteLine("3. Xuất tổng giá bán các khu đất");
                Console.WriteLine("4. Xuất khu đất theo tiêu chí (S > 100m2 hoặc Nhà Phố S > 60m2, Năm xây dựng >= 2019)");
                Console.WriteLine("5. Tìm kiếm Nhà Phố/Chung Cư theo địa điểm, giá, diện tích");
                Console.WriteLine("0. Quay lại Menu chính");
                Console.Write("Vui lòng chọn chức năng: ");
                string luaChon = Console.ReadLine();

                switch (luaChon)
                {
                    case "1":
                        NhapDanhSach();
                        break;
                    case "2":
                        XuatDanhSach();
                        break;
                    case "3":
                        XuatTongGiaBan();
                        break;
                    case "4":
                        XuatTheoTieuChi();
                        break;
                    case "5":
                        TimKiemNangCao();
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

        void NhapDanhSach()
        {
            Console.Write("Nhập số lượng khu đất cần thêm: ");
            int n;
            if (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.WriteLine("Số lượng không hợp lệ.");
                return;
            }

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhập thông tin khu đất thứ {i + 1} ---");
                Console.Write("Chọn loại (1: Khu Đất, 2: Nhà Phố, 3: Chung Cư): ");
                string loai = Console.ReadLine();
                KhuDat kd;

                switch (loai)
                {
                    case "2":
                        kd = new NhaPho();
                        break;
                    case "3":
                        kd = new ChungCu();
                        break;
                    case "1":
                    default:
                        Console.WriteLine("Nhập thông tin khu đất");
                        kd = new KhuDat();
                        break;
                }

                kd.Nhap();
                danhSachKhuDat.Add(kd);
                Console.WriteLine("Đã thêm thành công.");
            }
        }

        void XuatDanhSach()
        {
            if (danhSachKhuDat.Count == 0)
            {
                Console.WriteLine("Chưa có khu đất nào trong danh sách.");
                return;
            }

            Console.WriteLine($"\n--- DANH SÁCH {danhSachKhuDat.Count} THÔNG TIN KHU ĐẤT, NHÀ PHỐ, CHUNG CƯ---");
            foreach (var kd in danhSachKhuDat)
            {
                kd.Xuat(); 
            }
        }

        void XuatTongGiaBan()
        {
            if (danhSachKhuDat.Count == 0)
            {
                Console.WriteLine("Danh sách rỗng.");
                return;
            }
            double tongGia = 0;
            foreach (var kd in danhSachKhuDat)
            {
               tongGia += kd.GiaBan;
            }
             
            Console.WriteLine($"Tổng giá bán của {danhSachKhuDat.Count} khu đất là: {tongGia:N0} VND");
        }

        void XuatTheoTieuChi()
        {
            List<KhuDat> ketQua = new List<KhuDat>();

            foreach (var kd in danhSachKhuDat)
            {
                
                if (kd.DienTich > 100)
                {
                    ketQua.Add(kd);
                }
                
                else if (kd is NhaPho) 
                {
                    NhaPho np = (NhaPho)kd; 
                    if (np.DienTich > 60 && np.NamXayDung >= 2019)
                    {
                        ketQua.Add(np);
                    }
                }
            }

            if (ketQua.Count == 0)
            {
                Console.WriteLine("Không tìm thấy khu đất nào phù hợp tiêu chí.");
            }
            else
            {
                Console.WriteLine($"\n--- CÓ {ketQua.Count} KHU ĐẤT PHÙ HỢP TIÊU CHÍ ---");
                foreach (var kd in ketQua)
                {
                    kd.Xuat();
                    
                }
            }
        }
        void TimKiemNangCao()
        {
            Console.WriteLine("\n--- Tìm kiếm Nhà Phố / Chung Cư ---");
            try
            {
                Console.Write("Nhập địa điểm (chuỗi) cần tìm: ");
                string diaDiemTim = Console.ReadLine();

                Console.Write("Nhập MỨC GIÁ TỐI ĐA (<=): ");
                double giaTim = double.Parse(Console.ReadLine());

                Console.Write("Nhập DIỆN TÍCH TỐI THIỂU (>=): ");
                double dienTichTim = double.Parse(Console.ReadLine());

                List<KhuDat> ketQua = new List<KhuDat>();

                foreach (var kd in danhSachKhuDat)
                { 
                    if (kd is NhaPho || kd is ChungCu)
                    {
                        bool matchDiaDiem = kd.DiaDiem.IndexOf(diaDiemTim, StringComparison.OrdinalIgnoreCase) >= 0;
                        bool matchGia = kd.GiaBan <= giaTim;
                        bool matchDienTich = kd.DienTich >= dienTichTim;

                        if (matchDiaDiem && matchGia && matchDienTich)
                        {
                            ketQua.Add(kd);
                        }
                    }
                }
                if (ketQua.Count == 0)
                {
                    Console.WriteLine("Không tìm thấy Nhà Phố/Chung Cư nào phù hợp.");
                }
                else
                {
                    Console.WriteLine($"\n--- CÓ {ketQua.Count} KẾT QUẢ PHÙ HỢP ---");
                    foreach (var kd in ketQua)
                    {
                        kd.Xuat();
                     
                    }
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Lỗi: Nhập sai định dạng số.");
            }
        }
    }
}
