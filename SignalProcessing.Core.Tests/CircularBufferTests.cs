using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class CircularBufferTests
    {
        // Проверка создания пустого буфера
        [Fact]
        public void Test33()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(4);

            Assert.Equal(4, buffer.Capacity);
            Assert.Equal(0, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Empty(buffer.ToArray());
        }

        // Проверка добавления элементов с сохранением порядка
        [Fact]
        public void Test34()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(4);

            buffer.Add(10);
            buffer.Add(20);

            Assert.Equal(2, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Equal(
                new int[] { 10, 20 },
                buffer.ToArray());
        }

        // Проверка заполнения буфера до максимальной вместимости
        [Fact]
        public void Test35()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(3);

            buffer.Add(10);
            buffer.Add(20);
            buffer.Add(30);

            Assert.Equal(3, buffer.Count);
            Assert.True(buffer.IsFull);
            Assert.Equal(
                new int[] { 10, 20, 30 },
                buffer.ToArray());
        }

        // Проверка удаления старого элемента при переполнении
        [Fact]
        public void Test36()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(3);

            buffer.Add(10);
            buffer.Add(20);
            buffer.Add(30);
            buffer.Add(40);

            Assert.Equal(3, buffer.Count);
            Assert.True(buffer.IsFull);
            Assert.Equal(
                new int[] { 20, 30, 40 },
                buffer.ToArray());
        }

        // Проверка работы буфера с вместимостью 1
        [Fact]
        public void Test37()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(1);

            buffer.Add(10);
            buffer.Add(20);
            buffer.Add(30);

            Assert.Equal(1, buffer.Count);
            Assert.True(buffer.IsFull);
            Assert.Equal(
                new int[] { 30 },
                buffer.ToArray());
        }

        // Проверка сохранения последних элементов при большом количестве добавлений
        [Fact]
        public void Test38()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(7);

            for (int i = 1; i <= 1000; i++)
            {
                buffer.Add(i);
            }

            Assert.Equal(7, buffer.Count);
            Assert.Equal(
                new int[] { 994, 995, 996, 997, 998, 999, 1000 },
                buffer.ToArray());
        }

        // Проверка очистки буфера и повторного добавления элементов
        [Fact]
        public void Test39()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(3);

            buffer.Add(10);
            buffer.Add(20);
            buffer.Add(30);
            buffer.Add(40);

            buffer.Clear();

            Assert.Equal(0, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Empty(buffer.ToArray());

            buffer.Add(50);

            Assert.Equal(1, buffer.Count);
            Assert.Equal(
                new int[] { 50 },
                buffer.ToArray());
        }

        // Проверка получения элементов через индексатор
        [Fact]
        public void Test40()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(3);

            buffer.Add(10);
            buffer.Add(20);
            buffer.Add(30);
            buffer.Add(40);

            Assert.Equal(20, buffer[0]);
            Assert.Equal(30, buffer[1]);
            Assert.Equal(40, buffer[2]);
        }

        // Проверка ошибки при обращении за пределы буфера
        [Fact]
        public void Test41()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(3);

            buffer.Add(10);
            buffer.Add(20);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => buffer[2]);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => buffer[-1]);
        }
        // Проверка ошибки при нулевой или отрицательной вместимости
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Test42(int capacity)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new CircularBuffer<int>(capacity));
        }
        // Проверка, что ToArray возвращает независимую копию
        [Fact]
        public void Test43()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(3);

            buffer.Add(10);
            buffer.Add(20);

            int[] result = buffer.ToArray();
            result[0] = 999;

            Assert.Equal(10, buffer[0]);
            Assert.Equal(20, buffer[1]);
        }

    }
}