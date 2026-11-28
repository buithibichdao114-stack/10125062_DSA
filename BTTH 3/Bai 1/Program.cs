
using System;
using System.Collections.Generic;

class Program
{
    // Ham kiem tra tinh dung dan cua bieu thuc
    static bool KiemTraNgoac(string bieuThuc)
    {
        Stack<char> st = new Stack<char>();

        // Duyet tung ky tu trong bieu thuc
        foreach (char c in bieuThuc)
        {
            // Neu la ngoac mo thi Push vao Stack
            if (c == '(' || c == '[' || c == '{')
            {
                st.Push(c);
            }

            // Neu la ngoac dong
            else if (c == ')' || c == ']' || c == '}')
            {
                // Neu Stack rong thi bieu thuc sai
                if (st.Count == 0)
                {
                    return false;
                }

                // Lay ngoac mo tren cung ra khoi Stack
                char ngoacMo = st.Pop();

                // Kiem tra ngoac co dung cap khong
                if ((c == ')' && ngoacMo != '(') ||
                    (c == ']' && ngoacMo != '[') ||
                    (c == '}' && ngoacMo != '{'))
                {
                    return false;
                }
            }
        }

        // Neu Stack rong thi bieu thuc hop le
        return st.Count == 0;
    }

    static void Main()
    {
        Console.Write("Nhap bieu thuc: ");
        string s = Console.ReadLine();

        if (KiemTraNgoac(s))
        {
            Console.WriteLine("Bieu thuc hop le!");
        }
        else
        {
            Console.WriteLine("Bieu thuc khong hop le!");
        }

        Console.ReadKey();
    }
}
