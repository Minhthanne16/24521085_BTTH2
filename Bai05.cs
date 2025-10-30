using System;
using System.Collections.Generic;

namespace MenuProject
{
    public class Bai05
    {
        List<BatDongSan> danhSachBDS = new List<BatDongSan>();

        public void Run()
        {
            bool dangChay = true;
            do
            {
                Console.Clear();
                Console.WriteLine("--- BÀI 5: QUẢN LÝ ĐỊA ỐC ĐẠI PHÚ ---");
                Console.WriteLine("1. Nhập danh sách Bất động sản");
                Console.WriteLine("2. Xuất danh sách Bất động sản");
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
            Console.WriteLine("\n--- Nhập Bất động sản ---");
            Console.WriteLine("Chọn loại (1: Khu Đất, 2: Nhà Phố, 3: Chung Cư): ");
            string loai = Console.ReadLine();

            BatDongSan bdsMoi = null;

            switch (loai)
            {
                case "1":
                    bdsMoi = new KhuDat();
                    break;
                case "2":
                    bdsMoi = new NhaPho();
                    break;
                case "3":
                    bdsMoi = new ChungCu();
                    break;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ.");
                    return;
            }

            bdsMoi.Nhap();
            danhSachBDS.Add(bdsMoi);
            Console.WriteLine("==> Đã thêm thành công!");
        }

        void XuatDanhSach()
        {
            Console.WriteLine("\n--- Danh sách Bất động sản ---");
            if (danhSachBDS.Count == 0)
            {
                Console.WriteLine("(Chưa có bất động sản nào)");
                return;
            }

            foreach (BatDongSan bds in danhSachBDS)
            {
                bds.Xuat();
            }
        }
    }
}

