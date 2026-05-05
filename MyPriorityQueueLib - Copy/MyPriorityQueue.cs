using MyLinkedListLib;
using System.Collections;
namespace MyPriorityQueueLib;

public class MyQueue<T> : IEnumerable<T>
{
    private MyLinkedList<T> _items = new MyLinkedList<T>();
    public int Count => _items.Count;
    public void Enqueue(T item)
    {
        /*if (_items. % 2 == 0) _items.AddLast(item);*/ //Priority Queue ogtagorcelov , array-nerov stack ev queue-nerov
    }

    public T Peek()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Queue is empty.");
        return _items.Head.Value;
    }
    public T Dequeue()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Queue is empty.");
        T value = _items.Head.Value;
        _items.RemoveFirst();
        return value;
    }
    public IEnumerator<T> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}