
using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class OfflineFilterTests
    {
        [Fact]
        public void Test1()
        {
            // Проверяет, что постоянный сигнал после фильтрации не меняется.
            // Arrange
            float[] data = { 5, 5, 5, 5, 5 };

            // Act
            float[] result = OfflineFilter.Filter(data, 3);

            // Assert
            Assert.Equal(data.Length, result.Length);

            foreach (float value in result)
            {
                Assert.Equal(5f, value, 1e-5f);
            }
        }

        [Fact]
        public void Test2()
        {
            // Проверяет правильность расчёта скользящего среднего.
            // Arrange
            float[] data = { 1, 2, 3, 4, 5 };
            float[] expected = { 4f / 3f, 2, 3, 4, 14f / 3f };

            // Act
            float[] result = OfflineFilter.Filter(data, 3);

            // Assert
            AssertSignal.Equal(expected, result);
        }

        [Fact]
        public void Test3()
        {
            // Проверяет фильтрацию одиночного импульса.
            // Arrange
            float[] data = { 0, 0, 0, 1, 0, 0, 0 };
            float[] expected = { 0, 0, 1f / 3f, 1f / 3f, 1f / 3f, 0, 0 };

            // Act
            float[] result = OfflineFilter.Filter(data, 3);

            // Assert
            AssertSignal.Equal(expected, result);
        }

        [Fact]
        public void Test4()
        {
            // Проверяет, что окно размером 1 возвращает копию исходного сигнала.
            // Arrange
            float[] data = { 1, 2, 3, 4, 5 };

            // Act
            float[] result = OfflineFilter.Filter(data, 1);

            // Assert
            AssertSignal.Equal(data, result);
            Assert.NotSame(data, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(4)]
        public void Test5(int windowSize)
        {
            // Проверяет, что недопустимый размер окна вызывает исключение.
            // Arrange
            float[] data = { 1, 2, 3, 4, 5 };

            // Act
            Action act = () => OfflineFilter.Filter(data, windowSize);

            // Assert
            var exception = Assert.Throws<ArgumentOutOfRangeException>(act);
            Assert.Equal("windowSize", exception.ParamName);
        }

        [Fact]
        public void Test6()
        {
            // Проверяет, что передача null вызывает исключение.
            // Arrange
            float[] data = null;

            // Act
            Action act = () => OfflineFilter.Filter(data, 3);

            // Assert
            Assert.Throws<ArgumentNullException>(act);
        }

        [Fact]
        public void Test7()
        {
            // Проверяет, что пустой массив возвращает пустой результат.
            // Arrange
            float[] data = Array.Empty<float>();

            // Act
            float[] result = OfflineFilter.Filter(data, 3);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void Test8()
        {
            // Проверяет, что фильтрация не изменяет исходный массив.
            // Arrange
            float[] data = { 1, 2, 3, 4, 5 };
            float[] original = (float[])data.Clone();

            // Act
            OfflineFilter.Filter(data, 3);

            // Assert
            AssertSignal.Equal(original, data);
        }
    }
}
