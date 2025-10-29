using System;
using System.Text;
using MenuProject;

namespace MenuProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool dangChay = true;

            do
            {
                Console.Clear();
                Console.WriteLine("======= CHƯƠNG TRÌNH MENU =======");
                Console.WriteLine("1. Bài tập 1");
                Console.WriteLine("2. Bài tập 2");
                Console.WriteLine("3. Bài tập 3");
                Console.WriteLine("4. Bài tập 4");
                Console.WriteLine("5. Bài tập 5");
                Console.WriteLine("0. Thoát chương trình");
                Console.WriteLine("---------------------------------");
                Console.Write("Vui lòng chọn chức năng: ");

                string luaChon = Console.ReadLine();

                switch (luaChon)
                {
                    case "1":
                        Bai01 bt1 = new Bai01();
                        bt1.Run();
                        break;
                    case "2":
                        Bai02 bt2 = new Bai02();
                        bt2.Run();
                        break;
                    case "3":
                        Bai03 bt3 = new Bai03();
                        bt3.Run();
                        break;
                    //case "4":
                    //    Bai04 bt4 = new Bai04();
                    //    bt4.Run();
                    //    break;
                    //case "5":
                    //    Bai05 bt5 = new Bai05();
                    //    bt5.Run();
                    //    break;
                    case "0":
                        dangChay = false;
                        Console.WriteLine("Đang thoát chương trình... Tạm biệt!");
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại.");
                        break;
                }

                if (dangChay)
                {
                    Console.WriteLine("\nNhấn phím Enter để quay lại menu chính...");
                    Console.ReadLine();
                }

            } while (dangChay);
        }
    }
}

