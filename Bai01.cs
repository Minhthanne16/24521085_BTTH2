using System;
// teest
namespace MenuProject
{
    public class Bai01
    {
        public void Run()
        {
            Console.WriteLine("--- BÀI TẬP 1: IN LỊCH THÁNG ---");

            int month;
            int year;

            // --- Bắt đầu kiểm tra input cho Tháng ---
            while (true)
            {
                Console.Write("Nhập tháng (1-12): ");

                if (int.TryParse(Console.ReadLine(), out month))
                {
                    if (month >= 1 && month <= 12)
                    {
                        break; // Số hợp lệ, thoát vòng lặp
                    }
                }

                Console.WriteLine("Lỗi: Vui lòng nhập một số nguyên từ 1 đến 12.");
            }

            while (true)
            {
                Console.Write("Nhập năm: ");
                if (int.TryParse(Console.ReadLine(), out year) && year > 0)
                {
                    break; // Số hợp lệ, thoát vòng lặp
                }

                Console.WriteLine("Lỗi: Vui lòng nhập một số nguyên dương cho năm (ví dụ: 2024).");
            }
            DateTime firstDayOfMonth = new DateTime(year, month, 1);
            int startDayOfWeek = (int)firstDayOfMonth.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(year, month);

            Console.WriteLine($"\nMonth: {month:00}/{year}");
            Console.WriteLine("Sun  Mon  Tue  Wed  Thu  Fri  Sat");

            int currentColumn = 0;
            for (int i = 0; i < startDayOfWeek; i++)
            {
                Console.Write("     "); 
                currentColumn++;
            }

            for (int day = 1; day <= daysInMonth; day++)
            {
                Console.Write($"{day,-5}");
                currentColumn++;

                if (currentColumn == 7)
                {
                    Console.WriteLine();
                    currentColumn = 0;
                }
            }

            if (currentColumn != 0)
            {
                Console.WriteLine();
            }
        }
    }
}

