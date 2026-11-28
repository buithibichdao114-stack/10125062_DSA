
using System;
using System.Collections.Generic;

// Lop KhachHang
class KhachHang
{
    public string Ten;
    public DateTime ThoiGianDen;
    public string LoaiDichVu;

    public KhachHang(string ten, string loaiDichVu)
    {
        Ten = ten;
        LoaiDichVu = loaiDichVu;
        ThoiGianDen = DateTime.Now;
    }
}

class Program
{
    // Khoi tao Queue luu khach hang
    static Queue<KhachHang> hangDoi = new Queue<KhachHang>();

    // Chuc nang them khach hang
    static void ThemKhachHang()
    {
        Console.Write("Nhap ten khach hang: ");
        string ten = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(ten))
        {
            Console.WriteLine("Ten khach hang khong duoc de trong!");
            return;
        }

        Console.WriteLine("Chon loai dich vu:");
        Console.WriteLine("1. Rut tien");
        Console.WriteLine("2. Gui tien");
        Console.WriteLine("3. Chuyen khoan");
        Console.WriteLine("4. Mo tai khoan");
        Console.Write("Nhap lua chon: ");

        string chon = Console.ReadLine();
        string dichVu;

        switch (chon)
        {
            case "1":
                dichVu = "Rut tien";
                break;

            case "2":
                dichVu = "Gui tien";
                break;

            case "3":
                dichVu = "Chuyen khoan";
                break;

            case "4":
                dichVu = "Mo tai khoan";
                break;

            default:
                Console.WriteLine("Loai dich vu khong hop le!");
                return;
        }

        // Tao doi tuong khach hang
        KhachHang kh = new KhachHang(ten, dichVu);

        // Them khach hang vao cuoi Queue
        hangDoi.Enqueue(kh);

        Console.WriteLine("Da them khach hang vao hang doi!");
    }

    // Chuc nang phuc vu khach hang
    static void PhucVuKhachHang()
    {
        if (hangDoi.Count == 0)
        {
            Console.WriteLine("Hien tai khong co khach hang!");
            return;
        }

        // Lay khach hang dau tien ra khoi Queue
        KhachHang kh = hangDoi.Dequeue();

        Console.WriteLine("\n===== DANG PHUC VU KHACH HANG =====");
        Console.WriteLine("Ten: " + kh.Ten);
        Console.WriteLine("Thoi gian den: " +
                          kh.ThoiGianDen.ToString("HH:mm:ss"));
        Console.WriteLine("Loai dich vu: " + kh.LoaiDichVu);
        Console.WriteLine("Phuc vu thanh cong!");
    }

    // Chuc nang hien thi hang doi
    static void HienThiHangDoi()
    {
        Console.WriteLine("\n===== DANH SACH KHACH HANG DANG CHO =====");

        if (hangDoi.Count == 0)
        {
            Console.WriteLine("Hang doi rong!");
            return;
        }

        int stt = 1;

        foreach (KhachHang kh in hangDoi)
        {
            Console.WriteLine("\nKhach hang thu " + stt);
            Console.WriteLine("Ten: " + kh.Ten);
            Console.WriteLine("Thoi gian den: " +
                              kh.ThoiGianDen.ToString("HH:mm:ss"));
            Console.WriteLine("Loai dich vu: " + kh.LoaiDichVu);

            stt++;
        }

        Console.WriteLine("\nTong so khach dang cho: " +
                          hangDoi.Count);
    }

    // Chuc nang dem khach hang
    static void DemKhachHang()
    {
        Console.WriteLine("So khach hang dang cho: " +
                          hangDoi.Count);
    }

    static void Main()
    {
        int chon;

        do
        {
            Console.WriteLine("\n===== QUAN LY HANG DOI NGAN HANG =====");
            Console.WriteLine("1. Them khach hang");
            Console.WriteLine("2. Phuc vu khach hang");
            Console.WriteLine("3. Hien thi hang doi");
            Console.WriteLine("4. Dem khach hang");
            Console.WriteLine("0. Thoat");
            Console.Write("Nhap lua chon: ");

            if (!int.TryParse(Console.ReadLine(), out chon))
            {
                Console.WriteLine("Vui long nhap so!");
                continue;
            }

            switch (chon)
            {
                case 1:
                    ThemKhachHang();
                    break;

                case 2:
                    PhucVuKhachHang();
                    break;

                case 3:
                    HienThiHangDoi();
                    break;

                case 4:
                    DemKhachHang();
                    break;

                case 0:
                    Console.WriteLine("Ket thuc chuong trinh!");
                    break;

                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }

        } while (chon != 0);
    }
}
