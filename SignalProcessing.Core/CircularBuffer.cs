using System;

namespace SignalProcessing.Core
{
    public sealed class CircularBuffer<T>
    {
        private readonly T[] buffer;
        private int start;
        private int count;

        public int Capacity { get; }

        public int Count
        {
            get { return count; }
        }

        public bool IsFull
        {
            get { return count == Capacity; }
        }

        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(capacity),
                    "Вместимость буфера должна быть положительной.");
            }

            Capacity = capacity;
            buffer = new T[capacity];
            start = 0;
            count = 0;
        }

        public void Add(T item)
        {
            if (count < Capacity)
            {
                int index = (start + count) % Capacity;
                buffer[index] = item;
                count++;
            }
            else
            {
                buffer[start] = item;
                start = (start + 1) % Capacity;
            }
        }
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(index),
                        "Индекс находится за пределами буфера.");
                }

                int actualIndex = (start + index) % Capacity;

                return buffer[actualIndex];
            }
        }

        public T[] ToArray()
        {
            T[] result = new T[count];

            for (int i = 0; i < count; i++)
            {
                result[i] = this[i];
            }

            return result;
        }
        public void Clear()
        {
            Array.Clear(buffer, 0, buffer.Length);

            start = 0;
            count = 0;
        }
    }
}