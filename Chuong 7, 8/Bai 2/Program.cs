using System;

namespace Bai_2
{
    class Program
    {
        static void Main()
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            try
            {
                Console.Write("Nhập số phần tử của mảng: ");
                int n = int.Parse(Console.ReadLine());

                if (n <= 0)
                {
                    Console.WriteLine("Số phần tử phải lớn hơn 0.");
                    return;
                }
                int[] arr = new int[n];
                // Nhập các phần tử của mảng
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Nhập phần tử thứ {i + 1}: ");
                    arr[i] = int.Parse(Console.ReadLine());
                }
                Console.WriteLine("Các phần tử của mảng là:");
                for (int i = 0; i < n; i++)
                {
                    Console.Write(arr[i] + " ");
                }
                // Bubbles sort
                bool swapped;// Cờ kiểm tra xem có hoán đổi hay không
                for (int i = 0; i < n - 1; i++)
                {
                    swapped = false;//Đặt lại cờ cho mỗi lần lặp
                    for (int j = 0; j < n - 1 - i; j++)
                    {
                        if (arr[j] > arr[j + 1])// so sánh các phần tử liền kề
                        {
                            // Hoán đổi nếu phần tử hiện tại lớn hơn phần tử tiếp theo
                            int temp = arr[j];
                            arr[j] = arr[j + 1];
                            arr[j + 1] = temp;
                            swapped = true;//Đánh dấu có hoán đổi
                        }
                    }
                    if (!swapped)
                    {
                        // Nếu không có hoán đổi nào xảy ra, mảng đã được sắp xếp
                        break;
                    }
                }
                Console.WriteLine("\nMảng sau khi sắp xếp (Bubbles sort):");
                for (int i = 0; i < n; i++)
                {
                    Console.Write(arr[i] + " ");
                }

                // Insertion sort
                for (int i = 1; i < n; i++)
                {
                    int key = arr[i];
                    int j = i - 1;
                    // Di chuyển các phần tử của arr[0..i-1], lớn hơn key, sang một vị trí trước vị trí hiện tại của chúng
                    while (j >= 0 && arr[j] > key)
                    {
                        arr[j + 1] = arr[j];
                        j--;
                    }
                    arr[j + 1] = key;
                }
                Console.WriteLine("\nMảng sau khi sắp xếp (Insertion sort):");
                for (int i = 0; i < n; i++)
                {
                    Console.Write(arr[i] + " ");
                }

                //Selection sort
                for (int i = 0; i < n - 1; i++)
                {
                    int minIndex = i;
                    for (int j = i + 1; j < n; j++)
                    {
                        if (arr[j] < arr[minIndex])
                        {
                            minIndex = j;
                        }
                    }
                    // Hoán đổi phần tử nhỏ nh���t với phần tử đầu tiên
                    int temp = arr[minIndex];
                    arr[minIndex] = arr[i];
                    arr[i] = temp;
                }
                Console.WriteLine("\nMảng sau khi sắp xếp (Selection sort):");
                for (int i = 0; i < n; i++)
                {
                    Console.Write(arr[i] + " ");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Vui lòng nhập một số nguyên hợp lệ.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Số nhập vào quá lớn hoặc quá nhỏ.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Đã xảy ra lỗi: {ex.Message}");
            }
        }
    }
}
