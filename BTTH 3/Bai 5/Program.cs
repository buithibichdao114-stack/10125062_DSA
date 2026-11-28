
using System;
using System.Collections.Generic;

class Program
{
    // Khoi tao Queue luu cac goi tin
    static Queue<string> hangDoiGoiTin = new Queue<string>();

    // Chuc nang gui goi tin
    static void GuiGoiTin()
    {
        Console.Write("Nhap ma goi tin: ");
        string goiTin = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(goiTin))
        {
            Console.WriteLine("Ma goi tin khong duoc de trong!");
            return;
        }

        // Them goi tin vao cuoi Queue
        hangDoiGoiTin.Enqueue(goiTin);

        Console.WriteLine("Da gui goi tin: " + goiTin);
    }

    // Chuc nang xu ly goi tin
    static void XuLyGoiTin()
    {
        if (hangDoiGoiTin.Count == 0)
        {
            Console.WriteLine("Khong co goi tin nao dang cho!");
            return;
        }

        // Lay goi tin dau tien ra khoi Queue
        string goiTin = hangDoiGoiTin.Dequeue();

        Console.WriteLine("Dang xu ly goi tin: " + goiTin);
        Console.WriteLine("Xu ly goi tin thanh cong!");
    }

    // Chuc nang hien thi cac goi tin
    static void HienThiHangDoi()
    {
        Console.WriteLine("\n===== DANH SACH GOI TIN DANG CHO =====");

        if (hangDoiGoiTin.Count == 0)
        {
            Console.WriteLine("Hang doi rong!");
            return;
        }

        int stt = 1;

        foreach (string goiTin in hangDoiGoiTin)
        {
            Console.WriteLine(stt + ". " + goiTin);
            stt++;
        }

        Console.WriteLine("Tong so goi tin dang cho: "
                          + hangDoiGoiTin.Count);
    }

    static void Main()
    {
        int chon;

        do
        {
            Console.WriteLine("\n===== HE THONG TRUYEN DU LIEU =====");
            Console.WriteLine("1. Gui goi tin");
            Console.WriteLine("2. Xu ly goi tin");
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
                    GuiGoiTin();
                    break;

                case 2:
                    XuLyGoiTin();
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
