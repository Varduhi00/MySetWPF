using MyLinkedListLib;
using System.Collections.Generic;

MyLinkedList<int> list = new MyLinkedList<int>();
list.Add(6);
list.Add(8);
list.Add(10);
list.Add(12);

Console.WriteLine("Initial linked list is:  ");
foreach (var item in list)
{
    Console.WriteLine(item);
}

list.Add(14);
Console.WriteLine("Linked list after adding 14:");
foreach (var item in list)
{
    Console.WriteLine(item);
}

list.Remove(6);
Console.WriteLine("Linked list after removing 4:");
foreach (var item in list)
{
    Console.WriteLine(item);
}

Console.WriteLine("LinkedList containts 10?  " + list.Contains(10));
Console.WriteLine("LinkedList containts 13?  " + list.Contains(13));
Console.WriteLine("Count of LinkedList is: " + list.Count);

Console.WriteLine("Copying LinkedList to array: ");
int[] array = new int[list.Count];
list.CopyTo(array, 0);
Console.Write("[");

for (int i = 0; i < array.Length; i++)
{
    Console.Write(array[i]);

    if (i < array.Length - 1)
        Console.Write(", ");
}

Console.WriteLine("]");

list.Clear();
Console.WriteLine("After Clear:");
foreach (var item in list)
{
    Console.WriteLine(item);
}