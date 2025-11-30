namespace Trees
{
    using System.ComponentModel.Design.Serialization;

    internal class Program
    {
        static void Main(string[] args)
        {
            Tree tree = new Tree();
            int[] array = {0, 1, 13, 24, 5, 9, 24, 88, 1};



            foreach (int element in array)
            {
                tree.Add(element);
            }
            Console.WriteLine(tree);
        }

        public record Node(int nodeValue)
        {
            public Node? Left;
            public Node? Right;
            private readonly int _nodeValue = nodeValue;

            public void Add(int value)
            {
                if (value <= _nodeValue)
                {
                    if (Left == null)
                    {
                        Left = new Node(value);
                    }
                    else
                    {
                        Left.Add(value);
                    }
                }
                else
                {
                    if (Right == null)
                    {
                        Right = new Node(value);
                    }
                    else
                    {
                        Right.Add(value);
                    }
                }

            }
        }

        public record Tree
        {
            public Node? Root;

            public void Add(int value)
            {
                if (Root == null)
                {
                    Root = new Node(value);
                }
                else
                {
                    Root.Add(value);
                }
            }
        }
    }
}
