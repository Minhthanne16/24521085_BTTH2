using System;

namespace MenuProject
{
    public class Bai01
    {
        public void Run()
        {
            Console.WriteLine("--- BÀI TẬP 1: IN LỊCH THÁNG ---");
            Console.Write("Nhập tháng (1-12): ");
            int month = int.Parse(Console.ReadLine());

            Console.Write("Nhập năm: ");
            int year = int.Parse(Console.ReadLine());

            DateTime firstDayOfMonth = new DateTime(year, month, 1);

            int startDayOfWeek = (int)firstDayOfMonth.DayOfWeek; // Lấy thứ của ngày bắt đầu trong tuần

            int daysInMonth = DateTime.DaysInMonth(year, month); //Số ngày có trong tháng

            // In tiêu đề Month/Year
            // {month:00} để định dạng số 6 thành "06"
            Console.WriteLine($"\nMonth: {month:00}/{year}");

            // In tiêu đề các thứ trong tuần
            // Mỗi ô rộng 5 ký tự 
            Console.WriteLine("Sun  Mon  Tue  Wed  Thu  Fri  Sat");

            // Biến đếm cột hiện tại (0 = Sun, 6 = Sat)
            int currentColumn = 0;

            // In các ô trống ở đầu lịch
            // Ví dụ: Nếu ngày 1 là Thứ Sáu (giá trị 5), vòng lặp này sẽ chạy 5 lần (cho Sun, Mon, Tue, Wed, Thu)
            for (int i = 0; i < startDayOfWeek; i++)
            {
                Console.Write("     "); // In 5 khoảng trắng
                currentColumn++;
            }

            // Vòng lặp để in các ngày trong tháng
            for (int day = 1; day <= daysInMonth; day++)
            {
                // In ngày, căn lề trái, tổng độ rộng là 5 ký tự
                // Ví dụ: "1    ", "2    ", ..., "10   ", "11   "
                Console.Write($"{day,-5}");

                // Tăng biến đếm cột
                currentColumn++;

                // Nếu đã đến cột cuối cùng (Thứ 7, cột thứ 7)
                if (currentColumn == 7)
                {
                    Console.WriteLine(); // Xuống dòng mới
                    currentColumn = 0;   // Reset biến đếm về cột đầu tiên (Chủ Nhật)
                }
            }

            // Đảm bảo con trỏ luôn ở dòng mới sau khi kết thúc
            // (Nếu tháng không kết thúc vào ngày Thứ 7)
            if (currentColumn != 0)
            {
                Console.WriteLine();
            }
        }
    }
}
