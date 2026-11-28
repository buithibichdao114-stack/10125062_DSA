
using System;
using System.Collections.Generic;

class Program
{
    // Khoi tao Stack luu cac ham dang hoat dong
    static Stack<string> callStack = new Stack<string>();

    // Chuc nang goi ham
    static void GoiHam()
    {
        Console.Write("Nhap ten ham: ");
        string tenHam = Console.ReadLine();

        Console.Write("Nhap tham so: ");
        string thamSo = Console.ReadLine();

        // Tao thong tin khung ngan xep
        string stackFrame = tenHam + "(" + thamSo + ")";

        // Dua khung ngan xep vao Stack
        callStack.Push(stackFrame);

        Console.WriteLine("Da goi ham: " + stackFrame);
    }

    // Chuc nang ket thuc ham
    static void TraVe()
    {
        if (callStack.Count == 0)
        {
            Console.WriteLine("Stack rong! Khong co ham de tra ve.");
            return;
        }

        // Lay ham tren dinh Stack ra
        string hamKetThuc = callStack.Pop();

        Console.WriteLine("Ham da ket thuc: " + hamKetThuc);
        Console.WriteLine("Quay lai ham truoc do.");
    }

    // Hien thi cac ham dang hoat dong
    static void HienThiStack()
    {
        Console.WriteLine("\n===== FUNCTION CALL STACK =====");

        if (callStack.Count == 0)
        {
            Console.WriteLine("Stack rong!");
            return;
        }

        Console.WriteLine("Cac ham dang hoat dong:");

        foreach (string ham in callStack)
        {
            Console.WriteLine("| " + ham + " |");
        }

        Console.WriteLine("===== HET STACK =====");
    }

    static void Main()
    {
        int chon;

        do
        {
            Console.WriteLine("\n===== MO PHONG FUNCTION CALL STACK =====");
            Console.WriteLine("1. Goi ham (Calling Function)");
            Console.WriteLine("2. Ket thuc ham (Returning Function)");
            Console.WriteLine("3. Hien thi Stack");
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
                    GoiHam();
                    break;

                case 2:
                    TraVe();
                    break;

                case 3:
                    HienThiStack();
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
