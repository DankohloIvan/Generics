using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class PriorityQueue<T>
    {
        private List<(T Item, int Priority)> items;

        public PriorityQueue()
        {
            items = new List<(T, int)>();
        }

        public int Count => items.Count;

        public bool IsEmpty => items.Count == 0;

        public void Enqueue(T item, int priority)
        {
            items.Add((item, priority));
        }

        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty");

            int bestIndex = 0;

            for (int i = 1; i < items.Count; i++)
            {
                if (items[i].Priority > items[bestIndex].Priority)
                    bestIndex = i;
            }

            T value = items[bestIndex].Item;
            items.RemoveAt(bestIndex);
            return value;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty");

            int bestIndex = 0;

            for (int i = 1; i < items.Count; i++)
            {
                if (items[i].Priority > items[bestIndex].Priority)
                    bestIndex = i;
            }

            return items[bestIndex].Item;
        }

        public void Clear()
        {
            items.Clear();
        }
    }
}
