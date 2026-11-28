
using System;
using System.Collections.Generic;

class Program
{
    // Khoi tao hai Stack
    static Stack<string> back = new Stack<string>();
    static Stack<string> forward = new Stack<string>();

    // Luu trang web hien tai
    static string trangHienTai = "";

    // Chuc nang truy cap trang moi
    static void TruyCapTrang(string trangMoi)
    {
        // Neu da co trang hien tai thi luu vao Back
        if (trangHienTai != "")
        {
            back.Push(trangHienTai);
        }

        // Cap nhat trang hien tai
        trangHienTai = trangMoi;

        // Xoa lich su Forward
        forward.Clear();

        Console.WriteLine("Da truy cap: " + trangHienTai);
    }

    // Chuc nang quay lai
    static void Back()
    {
        if (back.Count == 0)
        {
            Console.WriteLine("Khong co trang de quay lai!");
            return;
        }

        // Luu trang hien tai vao Forward
        forward.Push(trangHienTai);

        // Lay trang gan nhat trong Back
        trangHienTai = back.Pop();

        Console.WriteLine("Dang o trang: " + trangHienTai);
    }

    // Chuc nang chuyen tiep
    static void Forward()
    {
        if (forward.Count == 0)
        {
            Console.WriteLine("Khong co trang de chuyen tiep!");
            return;
        }

        // Luu trang hien tai vao Back
        back.Push(trangHienTai);

        // Lay trang gan nhat trong Forward
        trangHienTai = forward.Pop();

        Console.WriteLine("Dang o trang: " + trangHienTai);
    }

    // Hien thi lich su
    static void HienThiLichSu()
    {
        Console.WriteLine("\n===== LICH SU TRINH DUYET =====");

        Console.WriteLine("Stack Back:");
        if (back.Count == 0)
        {
            Console.WriteLine("Rong");
        }
        else
        {
            foreach (string trang in back)
            {
                Console.WriteLine(trang);
            }
        }

        Console.WriteLine("\nTrang hien tai: " + trangHienTai);

        Console.WriteLine("\nStack Forward:");
        if (forward.Count == 0)
        {
            Console.WriteLine("Rong");
        }
        else
        {
            foreach (string trang in forward)
            {
                Console.WriteLine(trang);
            }
        }
    }

    static void Main()
    {
        int chon;

        do
        {
            Console.WriteLine("\n===== TRINH DUYET WEB =====");
            Console.WriteLine("1. Truy cap trang moi");
            Console.WriteLine("2. Back");
            Console.WriteLine("3. Forward");
            Console.WriteLine("4. Hien thi lich su");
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
                    Console.Write("Nhap ten trang web: ");
                    string trangMoi = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(trangMoi))
                    {
                        TruyCapTrang(trangMoi);
                    }
                    else
                    {
                        Console.WriteLine("Ten trang khong duoc de trong!");
                    }
                    break;

                case 2:
                    Back();
                    break;

                case 3:
                    Forward();
                    break;

                case 4:
                    HienThiLichSu();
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
