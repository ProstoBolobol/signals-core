
using System;
using System.Linq;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class OnlineFilterTests
    {
        [Fact]
        public void Test9()
        {
            // Проверяет правильность расчёта скользящего среднего онлайн-фильтром.
            // Arrange
            float[] data = { 1, 2, 3, 4, 5 };
            float[] expected = { 1, 4f / 3f, 2, 3, 4 };

            var filter = new OnlineFilter(3);

            // Act
            float[] result = filter.Filter(data);

            // Assert
            AssertSignal.Equal(expected, result);
        }

        [Fact]
        public void Test10()
        {
            // Проверяет, что обработка сигнала частями даёт тот же результат,
            // что и обработка целого сигнала.
            // Arrange
            float[] firstPart = { 1, 2 };
            float[] secondPart = { 3, 4, 5 };

            var filter = new OnlineFilter(3);

            // Act
            float[] firstResult = filter.Filter(firstPart);
            float[] secondResult = filter.Filter(secondPart);

            float[] result = firstResult
                .Concat(secondResult)
                .ToArray();

            float[] expected = { 1, 4f / 3f, 2, 3, 4 };

            // Assert
            AssertSignal.Equal(expected, result);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(100)]
        public void Test11(int chunkSize)
        {
            // Проверяет одинаковый результат фильтрации при разных размерах частей.
            // Arrange
            var random = new Random(42);
            float[] data = new float[1000];

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = (float)random.NextDouble();
            }

            var filter = new OnlineFilter(7);
            float[] result = new float[data.Length];

            // Act
            for (int start = 0; start < data.Length; start += chunkSize)
            {
                int length = Math.Min(chunkSize, data.Length - start);
                float[] chunk = new float[length];
                Array.Copy(data, start, chunk, 0, length);

                float[] filteredChunk = filter.Filter(chunk);
                Array.Copy(filteredChunk, 0, result, start, length);
            }

            // Assert
            var referenceFilter = new OnlineFilter(7);
            float[] expected = referenceFilter.Filter(data);

            AssertSignal.Equal(expected, result);
        }

        [Fact]
        public void Test12()
        {
            // Проверяет совпадение онлайн-фильтра с офлайн-фильтром
            // с учётом сдвига окна.
            // Arrange
            float[] data = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            float[] online = new OnlineFilter(7).Filter(data);
            float[] offline = OfflineFilter.Filter(data, 7);

            // Assert
            for (int i = 3; i < data.Length; i++)
            {
                Assert.Equal(offline[i - 3], online[i], 1e-5f);
            }
        }

        // Проверка, что размер окна должен быть положительным
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Test13(int windowSize)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new OnlineFilter(windowSize));
        }
    }
}
