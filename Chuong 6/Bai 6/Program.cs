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
        // Đếm số nút con của 1 nút trên cây
        public int CountSubtree(Node T, int value)
        {
            if (T == null)
            {
                return 0;
            }
            if (T.Data == value)
            {
                return Count(T.left) + Count(T.right);
            }
            else
            {
                return CountSubtree(T.left, value) + CountSubtree(T.right, value);
            }
        }
    
        public int Count(Node T)
        {
           if (T == null)
            {
                return 0;
            }
            else
            {
                return 1 + Count(T.left) + Count(T.right);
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
            int valueToCount = 5; // Giá trị cần đếm số lượng nút con
            int count = tree.CountSubtree(tree.root, valueToCount);
            Console.WriteLine($"Số lượng nút con có giá trị {valueToCount}: {count}");
        }
    }
}
