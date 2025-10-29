using System;
using System.IO; // Cần thiết để làm việc với thư mục và tệp tin
using System.Globalization; // Cần thiết cho định dạng số (N0)

namespace MenuProject
{
    public class Bai02
    {
        public void Run()
        {
            Console.WriteLine("--- BÀI TẬP 2: LIỆT KÊ THƯ MỤC (LỆNH DIR) ---");
            Console.Write("Nhập đường dẫn thư mục (ví dụ: C:\\Windows): ");
            string path = Console.ReadLine();

            try
            {
                DirectoryInfo dir = new DirectoryInfo(path);

                if (!dir.Exists)
                {
                    Console.WriteLine("Lỗi: Thư mục không tồn tại.");
                    return;
                }

                Console.WriteLine($"\n Directory of {dir.FullName}\n");

                DirectoryInfo[] subDirs = dir.GetDirectories();
                FileInfo[] files = dir.GetFiles();

                // Biến mới để tính tổng dung lượng
                long totalSize = 0;

                foreach (DirectoryInfo d in subDirs)
                {
                    string date = d.LastWriteTime.ToString("dd/MM/yyyy");
                    string time = d.LastWriteTime.ToString("hh:mm tt", CultureInfo.InvariantCulture);
                    string type = "<DIR>";
                    string size = ""; // Cột dung lượng trống

                    // Định dạng lại với 2 cột: 1 cho {type}, 1 cho {size}
                    Console.WriteLine($"{date}  {time,-11}  {type,-7} {size,15}  {d.Name}");
                }

                foreach (FileInfo f in files)
                {
                    string date = f.LastWriteTime.ToString("dd/MM/yyyy");
                    string time = f.LastWriteTime.ToString("hh:mm tt", CultureInfo.InvariantCulture);
                    string size = f.Length.ToString("N0", CultureInfo.InvariantCulture);
                    string type = ""; // Cột <DIR> trống

                    // Cộng dồn dung lượng
                    totalSize += f.Length;

                    // Định dạng lại với 2 cột: 1 cho {type}, 1 cho {size}
                    Console.WriteLine($"{date}  {time,-11}  {type,-7} {size,15}  {f.Name}");
                }

                DriveInfo drive = new DriveInfo(Path.GetPathRoot(dir.FullName));
                long freeSpace = drive.AvailableFreeSpace;

                // Cập nhật dòng này để hiển thị tổng dung lượng
                Console.WriteLine($"\n{files.Length,14} File(s) {totalSize.ToString("N0", CultureInfo.InvariantCulture),20} bytes");
                Console.WriteLine($"{subDirs.Length,14} Dir(s) {freeSpace.ToString("N0", CultureInfo.InvariantCulture),20} bytes free");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Lỗi: Không có quyền truy cập thư mục này.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Đã xảy ra lỗi: {ex.Message}");
            }
        }
    }
}


