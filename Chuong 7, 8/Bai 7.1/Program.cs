
using System;
using System.Text;

namespace Bai_7_1
{
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public float DiemMon1 { get; set; }
        public float DiemMon2 { get; set; }
        public float DiemMon3 { get; set; }

        public SinhVien(string maSV, string hoTen,
            float diemMon1, float diemMon2, float diemMon3)
        {
            MaSV = maSV;
            HoTen = hoTen;
            DiemMon1 = diemMon1;
            DiemMon2 = diemMon2;
            DiemMon3 = diemMon3;
        }
    }

    public class Program
    {
        static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                Console.Write("Nhập số lượng sinh viên: ");
                int n = int.Parse(Console.ReadLine());

                if (n <= 0 || n > 100)
                {
                    Console.WriteLine("Số lượng sinh viên phải từ 1 đến 100.");
                    return;
                }

                // Khởi tạo mảng sinh viên
                SinhVien[] SV = new SinhVien[100];
                int k = n;

                // Nhập thông tin sinh viên
                for (int i = 0; i < k; i++)
                {
                    Console.WriteLine($"Nhập sinh viên thứ {i + 1}:");
                    Console.Write("Mã sinh viên: ");
                    string maSV = Console.ReadLine();
                    Console.Write("Họ tên: ");
                    string hoTen = Console.ReadLine();
                    Console.Write("Điểm môn 1: ");
                    float diemMon1 = float.Parse(Console.ReadLine());
                    Console.Write("Điểm môn 2: ");
                    float diemMon2 = float.Parse(Console.ReadLine());
                    Console.Write("Điểm môn 3: ");
                    float diemMon3 = float.Parse(Console.ReadLine());
                    SV[i] = new SinhVien(maSV, hoTen,diemMon1, diemMon2, diemMon3);
                }

                // Hiển thị danh sách ban đầu
                Console.WriteLine("\nDANH SÁCH SINH VIÊN:");
                for (int i = 0; i < k; i++)
                {
                    Console.WriteLine($"{SV[i].MaSV} - {SV[i].HoTen} - " +$"{SV[i].DiemMon1} - {SV[i].DiemMon2} - {SV[i].DiemMon3}");
                }

                // Sắp xếp theo điểm trung bình giảm dần
                for (int i = 0; i < k - 1; i++)
                {
                    for (int j = 0; j < k - i - 1; j++)
                    {
                        float diemTB1 = (SV[j].DiemMon1 +SV[j].DiemMon2 + SV[j].DiemMon3) / 3;
                        float diemTB2 = (SV[j + 1].DiemMon1 +SV[j + 1].DiemMon2 + SV[j + 1].DiemMon3) / 3;
                        if (diemTB1 < diemTB2)
                        {
                            SinhVien temp = SV[j];
                            SV[j] = SV[j + 1];
                            SV[j + 1] = temp;
                        }
                    }
                }

                Console.WriteLine("\nDANH SÁCH SẮP XẾP THEO ĐIỂM TB GIẢM DẦN:");

                for (int i = 0; i < k; i++)
                {
                    float diemTB = (SV[i].DiemMon1 + SV[i].DiemMon2 + SV[i].DiemMon3) / 3;
                    Console.WriteLine($"{SV[i].MaSV} - {SV[i].HoTen} - ĐTB: {diemTB:F2}");
                }

                // Sắp xếp theo họ tên tăng dần
                for (int i = 0; i < k - 1; i++)
                {
                    for (int j = 0; j < k - i - 1; j++)
                    {
                        if (string.Compare(SV[j].HoTen,SV[j + 1].HoTen) > 0)
                        {
                            SinhVien temp = SV[j];
                            SV[j] = SV[j + 1];
                            SV[j + 1] = temp;
                        }
                    }
                }

                // Hiển thị danh sách sau khi sắp xếp theo tên
                Console.WriteLine("\nDANH SÁCH SẮP XẾP THEO HỌ TÊN:");

                for (int i = 0; i < k; i++)
                {
                    float diemTB = (SV[i].DiemMon1 + SV[i].DiemMon2 + SV[i].DiemMon3) / 3;
                    string xepLoai;
                    if (diemTB >= 8)
                        xepLoai = "Giỏi";
                    else if (diemTB >= 6.5)
                        xepLoai = "Khá";
                    else if (diemTB >= 5)
                        xepLoai = "Trung bình";
                    else
                        xepLoai = "Yếu";

                    Console.WriteLine($"Mã SV: {SV[i].MaSV}, " +$"Họ tên: {SV[i].HoTen}, " +$"ĐTB: {diemTB:F2}, " +$"Xếp loại: {xepLoai}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Vui lòng nhập đúng định dạng số.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Đã xảy ra lỗi: {ex.Message}");
            }
        }
    }
}
