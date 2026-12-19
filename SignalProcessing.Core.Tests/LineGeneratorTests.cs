using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class LineGeneratorTests
    {
        [Fact]
        public void Test54()
        {
            // Проверяет правильность генерации прямой по формуле y = k * t + b.
            // Arrange
            LineGenerator generator = new LineGenerator(2, 1);

            SamplingParameters sampling =
                new SamplingParameters(100, 1);

            // Act
            SingleChannelSignal signal =
                generator.Generate(sampling);

            // Assert
            Assert.Equal(sampling.SampleCount, signal.Data.Length);

            for (int i = 0; i < signal.Data.Length; i++)
            {
                float expected = 2 * sampling.TimeAt(i) + 1;

                Assert.InRange(
                    System.Math.Abs(signal.Data[i] - expected),
                    0f,
                    1e-6f);
            }
        }
    }
}