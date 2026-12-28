using System;
using System.Text;

namespace Bai_6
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

        public void PrintLeftSubtree(Node T)
        {
            if (T == null || T.left == null)
            {
                return;
            }

            InOrder(T.left);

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
                Console.Write("Các nút trong cây nhị phân theo thứ tự InOrder là: ");
                tree.InOrder(tree.root);
                Console.WriteLine();
                Console.Write("Các nút trong cây con bên trái của nút gốc là: ");
                tree.PrintLeftSubtree(tree.root);
            }
        }
    }
}
