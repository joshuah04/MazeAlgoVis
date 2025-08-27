using System.Collections.Generic;
// priority queue implementation for pathfinding algorithms
public class PriorityQueue<T>
{
    private List<KeyValuePair<T, float>> elements = new List<KeyValuePair<T, float>>(); // items with priorities
    private Dictionary<T, int> indices = new Dictionary<T, int>(); // map from item to index in elements list

    // properties for accessing the queue
    public int Count => elements.Count;
    public bool IsEmpty => elements.Count == 0;

    // add an item to the queue with the given priority
    public void Enqueue(T item, float priority)
    {
        elements.Add(new KeyValuePair<T, float>(item, priority));
        indices[item] = elements.Count - 1;

        // maintain heap property by moving up
        HeapifyUp(elements.Count - 1);
    }

    // remove and return the item with the lowest priority
    public T Dequeue()
    {
        // get the top element
        T result = elements[0].Key;

        // replace root with last element and remove last
        elements[0] = elements[elements.Count - 1];
        elements.RemoveAt(elements.Count - 1);

        // update indices
        if (elements.Count > 0)
        {
            indices[elements[0].Key] = 0;
            indices.Remove(result);

            // maintain heap property by moving down
            HeapifyDown(0);
        }
        else
        {
            indices.Clear();
        }

        return result;
    }

    // check if the queue contains the item
    public bool Contains(T item)
    {
        return indices.ContainsKey(item);
    }

    // update the priority of an existing item
    public void ChangePriority(T item, float newPriority)
    {
        if (!indices.TryGetValue(item, out int index))
            throw new System.InvalidOperationException("Item not found in queue");

        float oldPriority = elements[index].Value;
        elements[index] = new KeyValuePair<T, float>(item, newPriority);

        // maintain heap property based on priority change
        if (newPriority < oldPriority)
            HeapifyUp(index);
        else
            HeapifyDown(index);
    }

    // move an element up the heap until heap property is satisfied
    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;

            // if current element priority is greater than parent the heap property is satisfied
            if (elements[index].Value >= elements[parentIndex].Value)
                break;

            // swap with parent
            SwapElements(index, parentIndex);
            index = parentIndex;
        }
    }

    // move an element down the heap until heap property is satisfied
    private void HeapifyDown(int index)
    {
        int lastIndex = elements.Count - 1;

        while (true)
        {
            int leftChildIndex = 2 * index + 1;
            int rightChildIndex = 2 * index + 2;
            int smallestIndex = index;

            // find smallest of index, left child, and right child
            if (leftChildIndex <= lastIndex && elements[leftChildIndex].Value < elements[smallestIndex].Value)
                smallestIndex = leftChildIndex;

            if (rightChildIndex <= lastIndex && elements[rightChildIndex].Value < elements[smallestIndex].Value)
                smallestIndex = rightChildIndex;

            // if current element is already the smallest the heap property is satisfied
            if (smallestIndex == index)
                break;

            // swap with smallest child
            SwapElements(index, smallestIndex);
            index = smallestIndex;
        }
    }

    // swap two elements in the heap and update their indices
    private void SwapElements(int i, int j)
    {
        KeyValuePair<T, float> temp = elements[i];
        elements[i] = elements[j];
        elements[j] = temp;

        // update indices
        indices[elements[i].Key] = i;
        indices[elements[j].Key] = j;
    }
}
