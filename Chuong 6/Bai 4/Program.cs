using System;
using System.Text;

namespace Bai_4
{
    public class Node
    {
        public int Data;
        public Node left, right;
        public Node(int Data)
        {
            this.Data = Data;
            left = right = null;
        }
    }
    public class BinaryTree
    {
        public Node root;
        public BinaryTree()
        {
            root = null;
        }
        public void PreOrder(Node T)
        {
            if (T != null)
            {
                //In dữ liệu của nút hiện tại
                Console.Write(T.Data + " ");
                //Thêm nút vào bên trái
                PreOrder(T.left);
                //Thêm nút vào bên phải
                PreOrder(T.right);
            }
        }
        public void InOrder(Node T)
        {
            if (T != null)
            {
                //Thêm nút vào bên trái
                InOrder(T.left);
                //In dữ liệu của nút hiện tại
                Console.Write(T.Data + " ");
                //Thêm nút vào bên phải
                InOrder(T.right);
            }
        }
        public void PostOrder(Node T)
        {
            if (T != null)
            {
                //Thêm nút vào bên trái
                PostOrder(T.left);
                //Thêm nút vào bên phải
                PostOrder(T.right);
                //In dữ liệu của nút hiện tại
                Console.Write(T.Data + " ");
            }
        }
        public void PrintEvenNodes(Node T)
        {
            if (T != null)
            {
                // Kiểm tra nếu nút hiện tại có giá trị chẵn
                if (T.Data % 2 == 0)
                {
                    Console.Write(T.Data + " ");
                }
                // Duyệt cây con bên trái
                PrintEvenNodes(T.left);
                // Duyệt cây con bên phải
                PrintEvenNodes(T.right);
            }
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Node root = new Node(10);
            BinaryTree tree = new BinaryTree();
            tree.root = root;
            // Thêm các nút vào cây
            root.left = new Node(5);
            root.right = new Node(15);
            root.left.left = new Node(3);
            root.left.right = new Node(7);
            root.right.left = new Node(12);
            root.right.right = new Node(18);
            if (tree.root == null)
            {
                Console.WriteLine("Cây rỗng");
            }
            else
            {
                Console.WriteLine("Các nút có giá trị chẵn trong cây nhị phân là: ");
                tree.PrintEvenNodes(tree.root);
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}

