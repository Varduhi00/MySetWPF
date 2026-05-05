using System.Collections;
using System.ComponentModel;
using MyBinaryTreeLib;

namespace MyBinaryTreeLib
{

    internal class MyBinaryTree<T> : IEnumerable<T>
        where T : IComparable<T>
    {
        private MyBinaryTreeNode<T> _root { get; set; }
        private int _count;
        public bool Contains(T item)
        {
            return FindWithParent(item, out MyBinaryTreeNode<T> parent) != null;
        }

        public MyBinaryTreeNode<T> FindWithParent(T value, out MyBinaryTreeNode<T> parent)
        {
            MyBinaryTreeNode<T> current = _root;
            parent = null;
            while (current != null)
            {
                int result = current.CompareTo(value);
                if (result > 0)
                {
                    parent = current;
                    current = current.Left;
                }

                else if (result < 0)
                {
                    parent = current;
                    current = current.Right;
                }
                else
                {
                    break;
                }
            }
            return current;
        }
        public delegate void VisitDelegate<T>(T value);

        #region PreOrder
        public void PreorderTraversal(VisitDelegate<T> visit)
        {
            PreorderTraversal(_root, visit);
        }

        public void PreorderTraversal(MyBinaryTreeNode<T> node, VisitDelegate<T> visit)
        {
            if (node == null) return;
            visit(node.Value);
            PreorderTraversal(node.Left, visit);
            PreorderTraversal(node.Right, visit);
        }
        #endregion

        #region Postorder
        public void PostOrderTraversal(VisitDelegate<T> visit)
        {
            PostOrderTraversal(_root, visit);
        }

        public void PostOrderTraversal(MyBinaryTreeNode<T> node, VisitDelegate<T> visit)
        {
            if (node == null) return;
            PostOrderTraversal(node.Left, visit);
            PostOrderTraversal(node.Right, visit);
            visit(node.Value);
        }

        #endregion

        public void PostOrderTraversal(MyBinaryTreeNode<T> node)
        {
            if (node == null) return;
            PostOrderTraversal(node.Left);
            PostOrderTraversal(node.Right);
            Console.WriteLine(node.Value);
        }
        public IEnumerator<T> GetEnumerator()
        {
            return PreorderTraversal();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        public void InorderTraversal(MyBinaryTreeNode<T> node)
        {

        }
    }
}


