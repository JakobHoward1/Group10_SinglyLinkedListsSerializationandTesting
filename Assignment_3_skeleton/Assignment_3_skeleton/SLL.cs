using System;
using System.Runtime.Serialization;

namespace Assignment_3_skeleton
{
    [Serializable]
    [DataContract]
    public class SLL : ILinkedListADT
    {
        [Serializable]
        [DataContract]
        internal class Node
        {
            [DataMember]
            public object Data { get; set; }
            [DataMember]
            public Node Next { get; set; }

            public Node(object data)
            {
                Data = data;
                Next = null;
            }
        }

        [DataMember]
        private Node head;
        [DataMember]
        private int count;

        public SLL()
        {
            head = null;
            count = 0;
        }

        // Checks if the list is empty.
        // return True if it is empty.
        public bool IsEmpty() => count == 0;

        // Gets the number of elements in the list.
        // return Size of list (0 meaning empty)
        public int Count() => count;

        // Clears the list.
        public void Clear()
        {
            head = null;
            count = 0;
        }

        // Adds to the end of the list.
        // Object data to append.
        public void AddLast(object data)
        {
            Node newNode = new Node(data);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            count++;
        }

        // Prepends (adds to beginning) data to the list.
        // parameter Object Data to store inside element.
        public void AddFirst(object data)
        {
            Node newNode = new Node(data)
            {
                Next = head
            };
            head = newNode;
            count++;
        }

        // Adds a new element at a specific position.
        // parameter data Data that element is to contain.
        // parameter index Index to add new element at.
        // throws exception IndexOutOfRangeException Thrown if index is negative or past the size of the list.
        public void Add(object data, int index)
        {
            if (index < 0 || index > count)
                throw new IndexOutOfRangeException();

            if (index == 0)
            {
                AddFirst(data);
                return;
            }

            Node newNode = new Node(data);
            Node current = head;
            for (int i = 0; i < index - 1; i++)
                current = current.Next;

            newNode.Next = current.Next;
            current.Next = newNode;
            count++;
        }

        // Replaces the data at index.
        // parameter data Data to replace.
        // parameter index Index of element to replace.
        // throws IndexOutOfRangeException Thrown if index is negative or larger than size - 1 of list.
        public void Replace(object data, int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException();

            Node current = head;
            for (int i = 0; i < index; i++)
                current = current.Next;

            current.Data = data;
        }

        // Removes element at index from list, reducing the size.
        // parameter index Index of element to remove.
        // throws exception IndexOutOfBoundsException Thrown if index is negative or past the size - 1.
        public void Remove(int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException();

            if (index == 0)
            {
                head = head.Next;
            }
            else
            {
                Node current = head;
                for (int i = 0; i < index - 1; i++)
                    current = current.Next;

                current.Next = current.Next.Next;
            }
            count--;
        }

        // Removes the first element from the list.
        // throws exception InvalidOperationException Thrown if the list is empty.
        public void RemoveFirst()
        {
            if (count == 0)
                throw new InvalidOperationException("Cannot remove from empty list");

            head = head.Next;
            count--;
        }

        // Removes the last element from the list.
        // throws exception InvalidOperationException Thrown if the list is empty.
        public void RemoveLast()
        {
            if (count == 0)
                throw new InvalidOperationException("Cannot remove from empty list");

            if (count == 1)
            {
                head = null;
            }
            else
            {
                Node current = head;
                while (current.Next.Next != null)
                {
                    current = current.Next;
                }
                current.Next = null;
            }
            count--;
        }

        // Gets the data at the specified index.
        // parameter index Index of element to get.
        // return Data in element or null if it was not found.
        // throws exception IndexOutOfRangeException Thrown if index is negative or larger than size - 1 of the list.
        public object GetValue(int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException();

            Node current = head;
            for (int i = 0; i < index; i++)
                current = current.Next;

            return current.Data;
        }

        // Gets the first index of element containing data.
        // parameter data Data object to find the first index of.
        // return First of index of element with matching data or -1 if not found.
        public int IndexOf(object data)
        {
            Node current = head;
            int index = 0;
            while (current != null)
            {
                if (current.Data.Equals(data))
                    return index;
                current = current.Next;
                index++;
            }
            return -1;
        }

        // Go through elements and check if we have one with data.
        // parameter data Data object to search for.
        // return True if element exists with value.
        public bool Contains(object data)
        {
            return IndexOf(data) != -1;
        }

        // Additional functionality: Reverse the order of the nodes in the linked list.
        public void Reverse()
        {
            if (head == null || head.Next == null)
                return;

            Node prev = null;
            Node current = head;
            Node next = null;

            while (current != null)
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            }

            head = prev;
        }

        // Backwards compatibility methods to support existing test code
        public void Append(object data) => AddLast(data);
        public void Prepend(object data) => AddFirst(data);
        public void Insert(object data, int index) => Add(data, index);
        public void Delete(int index) => Remove(index);
        public object Retrieve(int index) => GetValue(index);
        public int Size() => Count();
    }
}