
using System;
using System.Collections.Generic;

class Program
{
    // Khoi tao Queue luu cac yeu cau in
    static Queue<string> hangDoi = new Queue<string>();

    // Chuc nang them yeu cau in
    static void ThemYeuCauIn()
    {
        Console.Write("Nhap ten tai lieu can in: ");
        string tenTaiLieu = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(tenTaiLieu))
        {
            Console.WriteLine("Ten tai lieu khong duoc de trong!");
            return;
        }

        // Them tai lieu vao cuoi Queue
        hangDoi.Enqueue(tenTaiLieu);

        Console.WriteLine("Da them yeu cau in: " + tenTaiLieu);
    }

    // Chuc nang xu ly yeu cau in
    static void XuLyIn()
    {
        if (hangDoi.Count == 0)
        {
            Console.WriteLine("Khong co tai lieu nao dang cho in!");
            return;
        }

        // Lay tai lieu dau hang doi ra de in
        string taiLieu = hangDoi.Dequeue();

        Console.WriteLine("Dang in tai lieu: " + taiLieu);
        Console.WriteLine("In thanh cong!");
    }

    // Chuc nang hien thi hang doi
    static void HienThiHangDoi()
    {
        Console.WriteLine("\n===== DANH SACH TAI LIEU CHO IN =====");

        if (hangDoi.Count == 0)
        {
            Console.WriteLine("Hang doi rong!");
            return;
        }

        int stt = 1;

        foreach (string taiLieu in hangDoi)
        {
            Console.WriteLine(stt + ". " + taiLieu);
            stt++;
        }

        Console.WriteLine("Tong so tai lieu cho in: " + hangDoi.Count);
    }

    static void Main()
    {
        int chon;

        do
        {
            Console.WriteLine("\n===== HE THONG IN AN =====");
            Console.WriteLine("1. Them yeu cau in");
            Console.WriteLine("2. Xu ly yeu cau in");
            Console.WriteLine("3. Hien thi hang doi");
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
                    ThemYeuCauIn();
                    break;

                case 2:
                    XuLyIn();
                    break;

                case 3:
                    HienThiHangDoi();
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
