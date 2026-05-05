using System.Collections;

namespace MyBinaryTreeLib;

public class MyBinaryTreeNode<T> : IComparable<T>
	where T : IComparable<T>
{
	public T Value { get; set; }
    public MyBinaryTreeNode<T> Left { get; set; }	
	public MyBinaryTreeNode<T> Right { get; set; }

	public MyBinaryTreeNode(T value)
	{
		this.Value = value;
	}

	public int CompareTo(T? other)
	{
		return Value.CompareTo(other);
	}

 
    }

