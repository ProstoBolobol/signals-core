using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SineGeneratorTests
    {
        [Fact]
        public void Test52()
        {
            // Проверяет правильность генерации синусоиды.
            // Arrange
            SineGenerator generator =
                new SineGenerator(1, 0, 1);

            SamplingParameters sampling =
                new SamplingParameters(100, 1);

            // Act
            SingleChannelSignal signal =
                generator.Generate(sampling);

            // Assert
            Assert.InRange(Math.Abs(signal.Data[0] - 0f), 0f, 1e-6f);
            Assert.InRange(Math.Abs(signal.Data[25] - 1f), 0f, 1e-6f);
            Assert.InRange(Math.Abs(signal.Data[50] - 0f), 0f, 1e-6f);
        }

        [Fact]
        public void Test53()
        {
            // Проверяет, что нулевой период вызывает исключение.
            // Arrange
            Action act = () => new SineGenerator(0, 0, 1);

            // Act и Assert
            Assert.Throws<ArgumentOutOfRangeException>(act);
        }
    }
}