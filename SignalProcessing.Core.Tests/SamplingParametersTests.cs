using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SamplingParametersTests
    {
        [Fact]
        public void Test46()
        {
            // Проверяет правильность расчёта количества отсчётов.
            // Arrange
            SamplingParameters sampling =
                new SamplingParameters(100, 2);

            // Act
            int result = sampling.SampleCount;

            // Assert
            Assert.Equal(200, result);
        }

        [Theory]
        [InlineData(0, 2)]
        [InlineData(-1, 2)]
        [InlineData(100, 0)]
        [InlineData(100, -1)]
        public void Test47(float samplingRate, float duration)
        {
            // Проверяет, что некорректная частота или длительность вызывает исключение.
            // Arrange
            Action act = () =>
                new SamplingParameters(samplingRate, duration);

            // Act и Assert
            Assert.Throws<ArgumentOutOfRangeException>(act);
        }
    }
}