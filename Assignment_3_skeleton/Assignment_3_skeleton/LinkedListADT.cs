using System;

namespace Assignment_3_skeleton
{
    // Interface for a Linked List Abstract Data Type (ADT)
    public interface ILinkedListADT
    {
        // Adds a new element at a specific position.
        // parameter data Data that element is to contain.
        // parameter index Index to add new element at.
        // throws exception IndexOutOfRangeException Thrown if index is negative or past the size of the list.
        void Add(Object data, int index);

        // Adds to the end of the list.
        // Object data to append.
        void AddLast(Object data);

        // Prepends (adds to beginning) data to the list.
        // parameter Object Data to store inside element.
        void AddFirst(Object data);

        // Replaces the data at index.
        // parameter data Data to replace.
        // parameter index Index of element to replace.
        // throws IndexOutOfRangeException Thrown if index is negative or larger than size - 1 of list.
        void Replace(Object data, int index);

        // Gets the number of elements in the list.
        // return Size of list (0 meaning empty)
        int Count();

        // Gets the data at the specified index.
        // parameter index Index of element to get.
        // return Data in element or null if it was not found.
        // throws exception IndexOutOfRangeException Thrown if index is negative or larger than size - 1 of the list.
        Object GetValue(int index);

        // Gets the first index of element containing data.
        // parameter data Data object to find the first index of.
        // return First of index of element with matching data or -1 if not found.
        int IndexOf(Object data);

        // Go through elements and check if we have one with data.
        // parameter data Data object to search for.
        // return True if element exists with value.
        bool Contains(Object data);

        // Checks if the list is empty.
        // return True if it is empty.
        bool IsEmpty();

        // Clears the list.
        void Clear();

        // Removes element at index from list, reducing the size.
        // parameter index Index of element to remove.
        // throws exception IndexOutOfBoundsException Thrown if index is negative or past the size - 1.
        void Remove(int index);

        // Removes the first element from the list.
        // throws exception InvalidOperationException Thrown if the list is empty.
        void RemoveFirst();

        // Removes the last element from the list.
        // throws exception InvalidOperationException Thrown if the list is empty.
        void RemoveLast();
    }
}