using System;

namespace AtSD_Lab_2_
{
    class BBST
    {
        public Node root;
        public class Node
        {
            public int value;
            public Node left;
            public Node right;
        }
        public void AddItem(ref Node root, int val)
        {
            if (Search(root, val))
            {
                Console.WriteLine("{0} is already in the tree. Nothing was added ", val);
                return;
            }
            if (root == null)
            {
                root = new Node();
                root.value = val;
                Console.WriteLine(val + " was added to the tree");
            }
            else if (val.CompareTo(root.value) == -1)
                AddItem(ref root.left, val);
            else
                AddItem(ref root.right, val);
            if (this.root == null)
                this.root = root;
            if (root == this.root)
                balance(ref this.root);
        }
        public void DeleteItem(ref Node root, int val)
        {
            if (root == null)
                return;
            if (root.value == val)
            {
                if (root.left == null)
                {
                    root = root.right;
                }
                else if (root.right == null)
                {
                    root = root.left;
                }
                else
                {
                    int min = findMin(root.right);
                    DeleteItem(ref root.right, min);
                    root.value = min;
                }
                if (root == this.root)
                    balance(ref this.root);
                return;
            }
            DeleteItem(ref root.left, val);
            DeleteItem(ref root.right, val);
            if (root == this.root)
                balance(ref this.root);
        }
        private int findMin(Node root)
        {
            if (root.left == null)
                return root.value;
            return findMin(root.left);
        }
        private int findMax(Node root)
        {
            if (root.right == null)
                return root.value;
            return findMax(root.right);
        }
        private void balance(ref Node root)
        {
            if (root == null)
                return;
            if (IsBalanced(root))
                return;
            if (findHeight(root.left) - findHeight(root.right) > 1)
            {
                if (findHeight(root.left.right) > findHeight(root.left.left))
                {
                    Node temp_1 = root.left.right;
                    Node temp_2 = root.left;
                    temp_2.right = null;
                    root.left = temp_1;
                    temp_1 = root.left;
                    while (temp_1.left != null)
                        temp_1 = temp_1.left;
                    temp_1.left = temp_2;
                }
                else
                {
                    Node temp = root;
                    root = root.left;
                    temp.left = root.right;
                    root.right = temp;
                }
            }
            else if (findHeight(root.right) - findHeight(root.left) > 1)
            {
                if (findHeight(root.right.left) > findHeight(root.right.right))
                {
                    Node temp_1 = root.right.left;
                    Node temp_2 = root.right;
                    temp_2.left = null;
                    root.right = temp_1;
                    temp_1 = root.right;
                    while (temp_1.right != null)
                        temp_1 = temp_1.right;
                    temp_1.right = temp_2;
                }
                else
                {
                    Node temp = root;
                    root = root.right;
                    temp.right = root.left;
                    root.left = temp;
                }
            }
            else
            {
                balance(ref root.left);
                balance(ref root.right);
            }
            if (IsBalanced(root) == false)
                balance(ref root);
        }
        public bool IsBalanced(Node root)
        {
            if (this.root == null)
                return false;
            if (root == null)
                return true;
            if (findHeight(root.left) - findHeight(root.right) > 1)
                return false;
            else if (findHeight(root.right) - findHeight(root.left) > 1)
                return false;
            if (IsBalanced(root.left) == false)
                return false;
            return IsBalanced(root.right);
        }
        private int findHeight(Node root)
        {
            if (root == null)
                return 0;
            return Math.Max(findHeight(root.left), findHeight(root.right)) + 1;
        }
        public bool IsEmpty()
        {
            return root == null;
        }
        public bool IsFull()
        {
            if (root == null)
                return false;
            return Size(this.root) + 1 == Math.Pow(2, findHeight(this.root));
        }
        public int Size(Node root)
        {
            if (root == null)
                return 0;
            int k = 1;
            k += Size(root.left);
            k += Size(root.right);
            return k;
        }
        public bool Search(Node root, int val)
        {
            if (root == null)
                return false;
            if (root.value == val)
                return true;
            if (Search(root.left, val) == true)
                return true;
            return Search(root.right, val);
        }
        public void DeleteEven(Node root)
        {
            if (root == null)
                return;
            int[] even = new int[0];
            findEven(root, ref even);
            for (int i = 0; i < even.Length; i++)
                DeleteItem(ref this.root, even[i]);
        }
        private void findEven(Node root, ref int[] even)
        {
            if (root == null)
                return;
            if (root.value % 2 == 0)
            {
                int[] new_even = new int[even.Length + 1];
                for (int i = 0; i < even.Length; i++)
                    new_even[i] = even[i];
                new_even[new_even.Length - 1] = root.value;
                even = new_even;
            }
            findEven(root.left, ref even);
            findEven(root.right, ref even);
        }
        public int CountNode(Node root)
        {
            if (root == null)
                return 0;
            if (root.left == null)
                return CountNode(root.right);
            return CountNode(root.right) + CountNode(root.left) + 1;
        }
        public int SumKeys(Node root)
        {
            if (root == null)
                return 0;
            if (root.right == null)
                return SumKeys(root.left);
            return SumKeys(root.right) + SumKeys(root.left) + root.right.value;
        }
        public int FindSecondLargest(Node root)
        {
            if (root == null)
            {
                Console.Write("Tree has no nodes => ");
                return -1000;
            }
            Node temp = root;
            if (root.right != null)
            {
                while (temp.right.right != null)
                    temp = temp.right;
                if (temp.right.left != null)
                {
                    temp = temp.right.left;
                    while (temp.right != null)
                        temp = temp.right;
                    return temp.value;
                }
                return temp.value;
            }
            if (temp.left != null)
            {
                temp = temp.left;
                while (temp.right != null)
                    temp = temp.right;
                return temp.value;
            }
            Console.Write("Tree has 1 node => ");
            return -1000;
        }
        public int FindMiddle(Node root, int nearest = -1000)
        {
            if (root == null)
                return nearest;
            if (nearest == -1000)
                nearest = root.value;
            int value = root.value;
            if (root == this.root)
                nearest = value;
            else
            {
                double middle = Convert.ToDouble(findMin(this.root) + findMax(this.root)) / 2;
                double result = Math.Abs(Convert.ToDouble(value) - middle);
                double last_result = Math.Abs(Convert.ToDouble(nearest) - middle);
                if (result < last_result)
                    nearest = value;
            }
            nearest = FindMiddle(root.left, nearest);
            nearest = FindMiddle(root.right, nearest);
            return nearest;
        }
        public int FatherNode(Node root, int val)
        {
            if (root == null)
                return -1000;
            if (Search(root.left, val))
            {
                if (root.left.value == val)
                    return root.value;
                return FatherNode(root.left, val);
            }
            if (Search(root.right, val))
            {
                if (root.right.value == val)
                    return root.value;
                return FatherNode(root.right, val);
            }
            return -1000;
        }
        public int CommonAncestor(int a, int b, Node root)
        {
            if (root == null)
                return -1000;
            if (Search(root, a) && Search(root, b))
            {
                if (Search(root.left, a) && Search(root.left, b))
                    return CommonAncestor(a, b, root.left);
                if (Search(root.right, a) && Search(root.right, b))
                    return CommonAncestor(a, b, root.right);
                return root.value;
            }
            return -1000;
        }
        public void Print(Node root)
        {
            if (root == null)
                return;
            int depth = findKeyDepth(this.root, root.value);
            Print(root.right);
            for (int i = 1; i < depth; i++)
            {
                Console.Write("     ");
            }
            Console.Write(root.value);
            Console.WriteLine();
            Print(root.left);
            return;
        }
        private int findKeyDepth(Node root, int val)
        {
            if (root == null)
                return 0;
            if (root.value == val)
                return 1;
            else if (Search(root.left, val))
                return findKeyDepth(root.left, val) + 1;
            else
                return findKeyDepth(root.right, val) + 1;
        }
        public void PrintSorted()
        {
            Console.Write("Keys sorted in ascending order: ");
            PrintTree_inorder(this.root);
            Console.WriteLine();
            Console.Write("Keys sorted in descending order: ");
            print_descending(this.root);
            Console.WriteLine();
        }
        private void print_descending(Node root)
        {
            if (root == null)
                return;
            print_descending(root.right);
            Console.Write(root.value + " ");
            print_descending(root.left);
            return;
        }
        public void PrintTree_preorder(Node root)
        {
            if (root == null)
                return;
            Console.Write(root.value + " ");
            PrintTree_preorder(root.left);
            PrintTree_preorder(root.right);
        }
        public void PrintTree_inorder(Node root)
        {
            if (root == null)
                return;
            PrintTree_inorder(root.left);
            Console.Write(root.value + " ");
            PrintTree_inorder(root.right);
            return;
        }
        public void PrintTree_postorder(Node root)
        {
            if (root == null)
                return;
            PrintTree_postorder(root.left);
            PrintTree_postorder(root.right);
            Console.Write(root.value + " ");
            return;
        }
        public BBST CopyBBST()
        {
            BBST new_tree = new BBST();
            copyBBST_fill(this.root, ref new_tree.root);
            return new_tree;
        }
        private Node copyBBST_fill(Node root_1, ref Node root_2)
        {
            if (root_1 == null)
                return null;
            if (root_2 == null)
                root_2 = new Node();
            root_2.value = root_1.value;
            copyBBST_fill(root_1.left, ref root_2.left);
            copyBBST_fill(root_1.right, ref root_2.right);
            return root_2;
        }
        public BBST SymmetricalBBST()
        {
            BBST symm_tree = CopyBBST();
            symmetricalBBST_reverse(symm_tree.root);
            return symm_tree;
        }
        private void symmetricalBBST_reverse(Node root)
        {
            if (root == null)
                return;
            Node temp = root.left;
            root.left = root.right;
            root.right = temp;
            symmetricalBBST_reverse(root.left);
            symmetricalBBST_reverse(root.right);
            return;
        }
        public bool EqualsBBST(Node root_1, Node root_2)
        {
            if (root_1 == null)
            {
                if (root_2 == null)
                    return true;
                else
                    return false;
            }
            if (root_2 == null)
                return false;
            if (root_1.value == root_2.value)
                if (EqualsBBST(root_1.left, root_2.left))
                    return EqualsBBST(root_1.right, root_2.right);
            return false;
        }
        public bool ContainsBBST(Node root)
        {
            if (root == null)
                return true;
            if (Search(this.root, root.value))
                if (ContainsBBST(root.left))
                    return ContainsBBST(root.right);
            return false;
        }
        public void InsertBBST(ref Node root_1, Node root_2)
        {
            if (root_2 == null)
                return;
            AddItem(ref root_1, root_2.value);
            if (root_2.left != null)
                InsertBBST(ref root_1, root_2.left);
            if (root_2.right != null)
                InsertBBST(ref root_1, root_2.right);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BBST tree_1 = new BBST();

            Console.WriteLine("tree_1 is empty: " + tree_1.IsEmpty());
            Console.WriteLine("tree_1 is full: " + tree_1.IsFull());

            Console.WriteLine("Creating tree_1...");
            //int[] arr = { 0, 1, 2, 3, 4 };
            //int[] arr = { 4, 6, 2, 5, 3, 1, 7 };
            //int[] arr = { 4, 1, 7, 5, 6, 8 };
            int[] arr = { 20, 30, 32, 25, 26, 28, 27, 29, 10, 1, 15, 11, 12, 16, 18, 17 };
            for (int i = 0; i < arr.Length; i++)
            {
                tree_1.AddItem(ref tree_1.root, arr[i]);
            }
            for (; ; )
            {
                Console.WriteLine("What element do you want to add to tree_1? (-1000 to stop)");
                int value = Convert.ToInt32(Console.ReadLine());
                if (value == -1000)
                    break;
                tree_1.AddItem(ref tree_1.root, value);
            }

            Console.WriteLine();
            tree_1.Print(tree_1.root);
            Console.WriteLine();

            Console.WriteLine("tree_1 is empty: " + tree_1.IsEmpty());
            Console.WriteLine("tree_1 is full: " + tree_1.IsFull());
            Console.WriteLine("tree_1 is balanced: " + tree_1.IsBalanced(tree_1.root));
            Console.WriteLine("tree_1 size: " + tree_1.Size(tree_1.root));

            Console.Write("tree_1 preorder: ");
            tree_1.PrintTree_preorder(tree_1.root);
            Console.WriteLine();

            Console.Write("tree_1 inorder: ");
            tree_1.PrintTree_inorder(tree_1.root);
            Console.WriteLine();

            Console.Write("tree_1 postorder: ");
            tree_1.PrintTree_postorder(tree_1.root);
            Console.WriteLine();

            tree_1.PrintSorted();

            Console.WriteLine("2 is in tree_1: " + tree_1.Search(tree_1.root, 2));
            Console.WriteLine("10 is in tree_1: " + tree_1.Search(tree_1.root, 10));
            Console.WriteLine("Father node of 1 in tree_1: " + tree_1.FatherNode(tree_1.root, 1));
            Console.WriteLine("Common ancestor of 12 ans 17: " + tree_1.CommonAncestor(12, 17, tree_1.root));
            Console.WriteLine("Second largest key in tree_1: " + tree_1.FindSecondLargest(tree_1.root));
            Console.WriteLine("Number of left son nodes in tree_1: " + tree_1.CountNode(tree_1.root));
            Console.WriteLine("Sum of keys in right son nodes in tree_1: " + tree_1.SumKeys(tree_1.root));
            Console.WriteLine("Nearest to middle key in tree_1: " + tree_1.FindMiddle(tree_1.root));

            for (; ; )
            {
                Console.WriteLine("What element do you want to delete in tree_1? (-1000 to stop)");
                int value = Convert.ToInt32(Console.ReadLine());
                if (value == -1000)
                    break;
                Console.WriteLine("Deleting element {0}: ", value);
                tree_1.DeleteItem(ref tree_1.root, value);
            }
            Console.WriteLine();
            tree_1.Print(tree_1.root);
            Console.WriteLine();

            Console.WriteLine("Creating tree_2...");
            BBST tree_2 = new BBST();
            int[] arr_2 = { 10, -20, 80 };
            for (int i = 0; i < arr_2.Length; i++)
            {
                tree_2.AddItem(ref tree_2.root, arr_2[i]);
            }

            Console.WriteLine();
            tree_2.Print(tree_2.root);
            Console.WriteLine();

            Console.WriteLine("tree_1 and tree_2 are equal: " + tree_1.EqualsBBST(tree_1.root, tree_2.root));
            Console.WriteLine("tree_1 contains tree_2: " + tree_1.ContainsBBST(tree_2.root));
            tree_1.InsertBBST(ref tree_1.root, tree_2.root);
            Console.WriteLine();
            tree_1.Print(tree_1.root);
            Console.WriteLine();

            Console.Write("tree_1 preorder: ");
            tree_1.PrintTree_preorder(tree_1.root);
            Console.WriteLine();
            Console.WriteLine("tree_1 is balanced: " + tree_1.IsBalanced(tree_1.root));

            Console.WriteLine("tree_1 contains tree_2: " + tree_1.ContainsBBST(tree_2.root));

            Console.WriteLine("Creating tree_3...");
            BBST tree_3 = tree_1.CopyBBST();
            Console.WriteLine();
            tree_3.Print(tree_3.root);
            Console.WriteLine();
            Console.WriteLine("tree_1 and tree_3 are equal: " + tree_1.EqualsBBST(tree_1.root, tree_3.root));

            Console.WriteLine("Creating tree_4...");
            BBST tree_4 = tree_1.SymmetricalBBST();
            Console.WriteLine();
            tree_4.Print(tree_4.root);
            Console.WriteLine();

            tree_1.DeleteEven(tree_1.root);
            Console.Write("tree_1 after deleting even keys: ");
            Console.WriteLine();
            tree_1.Print(tree_1.root);
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}
