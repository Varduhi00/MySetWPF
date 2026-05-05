using MyLinkedListLib;
using System.Collections;
namespace MyPriorityQueueLib;

public class MyQueue<T> : IEnumerable<T>
{
    private MyLinkedList<T> _list = new MyLinkedList<T>();
    public int Count => _list.Count;
    public void Enqueue(T item)
    {
        _list.AddLast(item);
    }

    public T Peek()
    {
        if (_list.Count == 0)
            throw new InvalidOperationException("Queue is empty.");
        return _list.Head.Value;
    }
    public T Dequeue()
    {
        if (_list.Count == 0)
            throw new InvalidOperationException("Queue is empty.");
        T value = _list.Head.Value;
        _list.RemoveFirst();
        return value;
    }
    public IEnumerator<T> GetEnumerator()
    {
        return _list.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}