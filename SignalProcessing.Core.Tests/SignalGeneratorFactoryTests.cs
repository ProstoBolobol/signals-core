using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalGeneratorFactoryTests
    {
        [Fact]
        public void Test48()
        {
            // Проверяет, что фабрика создаёт генератор синусоиды.
            // Arrange
            GeneratorParameters parameters = new SineParameters
            {
                Period = 1,
                Phase = 0,
                Amplitude = 1
            };

            // Act
            ISignalGenerator generator =
                SignalGeneratorFactory.Create(parameters);

            // Assert
            Assert.IsType<SineGenerator>(generator);
        }

        [Fact]
        public void Test49()
        {
            // Проверяет создание генераторов прямой и шума.
            // Arrange
            GeneratorParameters lineParameters =
                new LineParameters { K = 2, B = 1 };

            GeneratorParameters noiseParameters =
                new NoiseParameters { Range = 5 };

            // Act
            ISignalGenerator lineGenerator =
                SignalGeneratorFactory.Create(lineParameters);

            ISignalGenerator noiseGenerator =
                SignalGeneratorFactory.Create(noiseParameters);

            // Assert
            Assert.IsType<LineGenerator>(lineGenerator);
            Assert.IsType<NoiseGenerator>(noiseGenerator);
        }

        [Fact]
        public void Test50()
        {
            // Проверяет, что фабрика выбрасывает исключение при передаче null.
            // Arrange
            GeneratorParameters parameters = null;

            // Act
            Action act = () =>
                SignalGeneratorFactory.Create(parameters);

            // Assert
            Assert.Throws<ArgumentNullException>(act);
        }

        [Fact]
        public void Test51()
        {
            // Проверяет обработку неподдерживаемого типа параметров.
            // Arrange
            GeneratorParameters parameters = new FakeParameters();

            // Act
            Action act = () =>
                SignalGeneratorFactory.Create(parameters);

            // Assert
            var exception =
                Assert.Throws<NotSupportedException>(act);

            Assert.Contains("FakeParameters", exception.Message);
        }

        private sealed class FakeParameters : GeneratorParameters
        {
        }
    }
}