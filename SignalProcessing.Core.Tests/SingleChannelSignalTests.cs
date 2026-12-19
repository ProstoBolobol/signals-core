using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SingleChannelSignalTests
    {
        [Fact]
        public void Test44()
        {
            // Проверяет, что конструктор выбрасывает исключение при передаче null.
            // Arrange
            float[] data = null;

            // Act
            Action act = () => new SingleChannelSignal(data, 100);

            // Assert
            Assert.Throws<ArgumentNullException>(act);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Test45(float frequency)
        {
            // Проверяет, что конструктор не принимает нулевую и отрицательную частоту.
            // Arrange
            float[] data = { 1, 2, 3 };

            // Act
            Action act = () => new SingleChannelSignal(data, frequency);

            // Assert
            Assert.Throws<ArgumentOutOfRangeException>(act);
        }
    }
}