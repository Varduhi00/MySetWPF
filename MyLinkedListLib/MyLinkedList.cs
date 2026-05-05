using System.Collections;
using System.Collections.Generic;
namespace MyLinkedListLib;

public class MyLinkedList<T> : ICollection<T>
{
    public MyLinkedListNode<T> Head { get; private set; }
    public MyLinkedListNode<T> Tail { get; private set; }

    #region ICollection
    public int Count { get; private set; }

    public bool IsReadOnly { get => false; }

    public void Add(T item)
    {
        AddLast(item);
    }

    public void Clear()
    {
        Head = null;
        Tail = null;
        Count = 0;
    }

    public bool Contains(T item)
    {
        MyLinkedListNode<T> current = Head;
        while (current != null)
        {
            if (current.Value.Equals(item))
                return true;
            current = current.Next;
        }
        return false;
    }

    public void CopyTo(T[] array, int arrayIndex)
    {
        MyLinkedListNode<T> current = Head;
        while (current != null)
        {
            array[arrayIndex++] = current.Value;
            current = current.Next;
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        MyLinkedListNode<T> current = Head;
        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }
    public bool Remove(T item)
    {
        if (Count == 0)
            return false;
        //Head case
        if (Head.Value.Equals(item))
        {
            RemoveFirst();
            return true;
        }

        MyLinkedListNode<T> current = Head;

        while (current.Next != null)
        {
            if (current.Next.Value.Equals(item))
            {
                // Tail case
                if (current.Next == Tail)
                {
                    RemoveLast();
                    return true;
                }

                current.Next = current.Next.Next;
                Count--;
                return true;
            }

            current = current.Next;
        }

        return false;
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable<T>)this).GetEnumerator();
    }
    #endregion

    #region Add
    public void AddFirst(T item)
    {
        AddFirst(new MyLinkedListNode<T>(item));
    }
    private void AddFirst(MyLinkedListNode<T> node)
    {
        MyLinkedListNode<T> temp = Head;
        Head = node;
        Head.Next = temp;
        Count++;
        if (Count == 1)
        {
            Tail = Head;
        }
    }
    public void AddLast(T item)
    {
        AddLast(new MyLinkedListNode<T>(item));
    }
    private void AddLast(MyLinkedListNode<T> node)
    {
        if (Count == 0)
            Head = node;

        else
            Tail.Next = node;

        Tail = node;
        Count++;
    }
    #endregion
    #region Remove
    public void RemoveFirst()
    {
        if (Count == 0)
            throw new InvalidOperationException("The list is empty.");

        Head = Head.Next;
        Count--;

        if (Count == 0)
            Tail = null;
    }

    public void RemoveLast()
    {
        if (Count == 0)
            throw new InvalidOperationException("The list is empty.");

        if (Count == 1)
        {
            Head = null;
            Tail = null;
            Count = 0;
            return;
        }

        MyLinkedListNode<T> current = Head;

        while (current.Next != Tail)
        {
            current = current.Next;
        }

        current.Next = null;
        Tail = current;

        Count--;
    }
    #endregion
}