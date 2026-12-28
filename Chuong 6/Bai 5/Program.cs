using System;
using System.Text;

namespace Bai_1
{
    // Khởi tạo các node trong cây nhị phân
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
    // Khởi tạo cây nhị phân
    public class BinaryTree
    {
        public Node root;
        public BinaryTree()
        {
            root = null;
        }
    }
    // Đếm số lượng nút có giá trị chẵn trong cây nhị phân
    public class CounterEvenNode
    {
        public int countEvenNodes(Node T)
        {
            if (T == null)
            {
                return 0;
            }
            else if (T.Data % 2 == 0)
            {
                return 1 + countEvenNodes(T.left) + countEvenNodes(T.right);
            }
            else
            {
                return countEvenNodes(T.left) + countEvenNodes(T.right);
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
                CounterEvenNode counter = new CounterEvenNode();
                int evenNodeCount = counter.countEvenNodes(tree.root);
                Console.WriteLine("Số lượng nút có giá trị chẵn trong cây: " + evenNodeCount);
            }

        }
    }
}


