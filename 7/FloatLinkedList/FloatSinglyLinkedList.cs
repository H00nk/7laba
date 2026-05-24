using System;
using System.Collections;
using System.Collections.Generic;

namespace FloatLinkedList;

/// <summary>
/// Represents a custom singly linked list whose elements are real numbers.
/// </summary>
public sealed class FloatSinglyLinkedList : IEnumerable<float>
{
    private Node? head;
    private int count;

    /// <summary>
    /// Gets the number of elements in the list.
    /// </summary>
    public int Count => count;

    /// <summary>
    /// Gets a value indicating whether the list has no elements.
    /// </summary>
    public bool IsEmpty => count == 0;

    /// <summary>
    /// Gets the element value by its zero-based index.
    /// </summary>
    /// <param name="index">The zero-based element index.</param>
    /// <returns>The value stored at the specified index.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the index is outside the list bounds.</exception>
    
    public float this[int index] => GetNode(index).Value;

    /// <summary>
    /// Adds a new value after the second element of the list.
    /// </summary>
    /// <param name="value">The value to add.</param>
    public void Add(float value)
    {
        Node newNode = new(value);

        if (head is null)
        {
            head = newNode;
            count++;
            return;
        }

        if (count == 1)
        {
            head.Next = newNode;
            count++;
            return;
        }

        Node secondNode = head.Next!;
        newNode.Next = secondNode.Next;
        secondNode.Next = newNode;
        count++;
    }

    /// <summary>
    /// Removes an element by its zero-based index.
    /// </summary>
    /// <param name="index">The zero-based index of the element to remove.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the index is outside the list bounds.</exception>
    public void RemoveAt(int index)
    {
        ValidateIndex(index);

        if (index == 0)
        {
            head = head!.Next;
            count--;
            return;
        }

        Node previous = GetNode(index - 1);
        previous.Next = previous.Next!.Next;
        count--;
    }

    /// <summary>
    /// Finds the first negative element in the list.
    /// </summary>
    /// <param name="value">The found negative value, or zero when such value does not exist.</param>
    /// <returns>True if a negative element was found; otherwise, false.</returns>
    public bool TryFindFirstNegative(out float value)
    {
        for (Node? current = head; current is not null; current = current.Next)
        {
            if (current.Value < 0)
            {
                value = current.Value;
                return true;
            }
        }

        value = 0;
        return false;
    }

    /// <summary>
    /// Finds the zero-based index of the first negative element in the list.
    /// </summary>
    /// <returns>The index of the first negative element, or -1 if it does not exist.</returns>
    public int FindFirstNegativeIndex()
    {
        int index = 0;

        for (Node? current = head; current is not null; current = current.Next)
        {
            if (current.Value < 0)
            {
                return index;
            }

            index++;
        }

        return -1;
    }

    /// <summary>
    /// Calculates the sum of all elements greater than the arithmetic mean of the list.
    /// </summary>
    /// <returns>The sum of elements greater than the list average.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the list is empty.</exception>
    public float SumGreaterThanAverage()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Cannot calculate the average of an empty list.");
        }

        float average = GetAverage();
        float result = 0;

        foreach (float value in this)
        {
            if (value > average)
            {
                result += value;
            }
        }

        return result;
    }

    /// <summary>
    /// Calculates the arithmetic mean of all list elements.
    /// </summary>
    /// <returns>The arithmetic mean of the list values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the list is empty.</exception>
    public float GetAverage()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Cannot calculate the average of an empty list.");
        }

        float sum = 0;

        foreach (float value in this)
        {
            sum += value;
        }

        return sum / count;
    }

    /// <summary>
    /// Creates a new list that contains elements greater than the arithmetic mean of the current list.
    /// </summary>
    /// <returns>A new singly linked list with values greater than the average.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the list is empty.</exception>
    public FloatSinglyLinkedList GetElementsGreaterThanAverage()
    {
        float average = GetAverage();
        FloatSinglyLinkedList result = new();

        for (Node? current = head; current is not null; current = current.Next)
        {
            if (current.Value > average)
            {
                result.AppendToEnd(current.Value);
            }
        }

        return result;
    }

    /// <summary>
    /// Creates a new list that contains only positive elements of the current list.
    /// </summary>
    /// <returns>A new singly linked list with positive values.</returns>
    public FloatSinglyLinkedList GetPositiveElements()
    {
        FloatSinglyLinkedList positives = new();

        for (Node? current = head; current is not null; current = current.Next)
        {
            if (current.Value > 0)
            {
                positives.AppendToEnd(current.Value);
            }
        }

        return positives;
    }

    /// <summary>
    /// Removes all negative elements from the current list.
    /// </summary>
    /// <returns>The number of removed elements.</returns>
    public int RemoveNegativeElements()
    {
        int removedCount = 0;

        while (head is not null && head.Value < 0)
        {
            head = head.Next;
            count--;
            removedCount++;
        }

        if (head is null)
        {
            return removedCount;
        }

        Node current = head;

        while (current.Next is not null)
        {
            if (current.Next.Value < 0)
            {
                current.Next = current.Next.Next;
                count--;
                removedCount++;
            }
            else
            {
                current = current.Next;
            }
        }

        return removedCount;
    }

    /// <summary>
    /// Returns an enumerator that iterates through the list.
    /// </summary>
    /// <returns>An enumerator for the list values.</returns>
    public IEnumerator<float> GetEnumerator()
    {
        for (Node? current = head; current is not null; current = current.Next)
        {
            yield return current.Value;
        }
    }

    /// <summary>
    /// Returns a non-generic enumerator that iterates through the list.
    /// </summary>
    /// <returns>An enumerator for the list values.</returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void AppendToEnd(float value)
    {
        Node newNode = new(value);

        if (head is null)
        {
            head = newNode;
            count++;
            return;
        }

        Node current = head;

        while (current.Next is not null)
        {
            current = current.Next;
        }

        current.Next = newNode;
        count++;
    }

    private Node GetNode(int index)
    {
        ValidateIndex(index);

        Node current = head!;

        for (int i = 0; i < index; i++)
        {
            current = current.Next!;
        }

        return current;
    }

    private void ValidateIndex(int index)
    {
        if (index < 0 || index >= count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Index is outside the list bounds.");
        }
    }

    private sealed class Node
    {
        public Node(float value)
        {
            Value = value;
        }

        public float Value { get; }

        public Node? Next { get; set; }
    }
}
