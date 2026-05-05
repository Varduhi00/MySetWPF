//using System.Collections;
//using System.Security.Cryptography.X509Certificates;
//using BinaryTreeLib;
//using MyStackLib;

//namespace MyBinaryTreeLib;

//public class MyBinaryTree<T> : IEnumerable<T>
//     where T : IComparable<T>
//{
//    private MyBinaryTreeNode<T> _root { get; set; }
//    private int _count;

//    public bool Contains(T item)
//    {
//        return FindWithParent(item, out MyBinaryTreeNode<T> parent) != null;
//    }
//    public MyBinaryTreeNode<T> FindWithParent(T value, out MyBinaryTreeNode<T> parent)
//    {
//        MyBinaryTreeNode<T> current = _root;
//        parent = null;
//        while (current != null)
//        {
//            int result = current.CompareTo(value);
//            if (result > 0)
//            {
//                parent = current;
//                current = current.Left;
//            }
//            else if (result < 0)
//            {
//                parent = current;
//                current = current.Right;
//            }
//            else
//                break;
//        }
//        return current;
//    }

//    public void PreorderTraversal(MyBinaryTreeNode<T> node)
//    {

//        if (node == null) return;
//        PreorderTraversal(node.Left);
//        PreorderTraversal(node.Right);
//    }

//    #region PreorderTraversal
//    //Pre-Order with delegate
//    public delegate void VisitDelegate<T>(T value);

//    public void PreorderTraversal(VisitDelegate<T> visit)
//    {
//        PreorderTraversal(_root, visit);
//    }

//    public void PreorderTraversal(MyBinaryTreeNode<T> node, VisitDelegate<T> visit)
//    {
//        if (node == null) return;
//        visit(node.Value);
//        PreorderTraversal(node.Left, visit);
//        PreorderTraversal(node.Right, visit);
//    }
//    #endregion

//    #region PostOrderTraversal
//    //Post-Order with delegate
//    public void PostOrderTraversal(VisitDelegate<T> visit)
//    {
//        PostOrderTraversal(_root, visit);
//    }

//    public void PostOrderTraversal(MyBinaryTreeNode<T> node, VisitDelegate<T> visit)
//    {
//        if (node == null) return;
//        PostOrderTraversal(node.Left, visit);
//        PostOrderTraversal(node.Right, visit);
//        visit(node.Value);
//    }
//    #endregion

//    #region InOrderTraversal
//    //In-Order with delegate

//    public void InOrderTraversal(VisitDelegate<T> visit)
//    {
//        InOrderTraversal(_root, visit);
//    }
//    public void InOrderTraversal(MyBinaryTreeNode<T> node, VisitDelegate<T> visit)
//    {
//        if (node == null) return;
//        InOrderTraversal(node.Left, visit);
//        visit(node.Value);
//        InOrderTraversal(node.Right, visit);
//    }
//    #endregion
//    public IEnumerator<T> InOrderTraversal()
//    {
//        if (_root == null)
//        {
//            MyStack<MyBinaryTreeNode<T>> stack = new MyStack<MyBinaryTreeNode<T>>();
//            MyBinaryTreeNode<T> current = _root;
//            bool goLeftNext = true;
//            stack.Push(current);
//            while (stack.Count > 0)
//            {
//                if (goLeftNext)
//                {
//                    while (current.Left != null)
//                    {
//                        stack.Push(current);
//                        current = current.Left;
//                    }
//                }
//                yield return current.Value;

//                if (current.Right != null)
//                {
//                    current = current.Right;
//                    goLeftNext = true;
//                }
//                else
//                {
//                    current = stack.Pop();
//                    goLeftNext = false;
//                }
//            }
//        }
//    }
//    public void Add(T value
//        {
//        if(_root==null)
//        {
//            _root=new MyBinaryTreeNode<T>(value);
//        }
//        else
//        {
//            AddTo(_root, value);
//        }
//        _
//    })
//    public IEnumerator<T> GetEnumerator()
//    {
//        return InOrderTraversal();
//    }

//    IEnumerator IEnumerable.GetEnumerator()
//    {
//        return GetEnumerator();
//    }
//}
