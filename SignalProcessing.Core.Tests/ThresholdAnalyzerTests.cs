using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using SignalProcessing.Core;

namespace SignalProcessing.Core.Tests
{
    public class ThresholdAnalyzerTests
    {
        // Проверка пересечения порога снизу вверх
        [Fact]
        public void Test56()
        {
            var signal = new SingleChannelSignal(
                new float[] { -1, 1 }, 10);

            var analyzer = new ThresholdAnalyzer();

            var result = analyzer.Analyze(signal, 0);

            Assert.Equal(1, result.Markers.Count);
            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.Equal(
                CrossingDirection.Up,
                result.Markers[0].Direction);
        }

        // Проверка пересечения порога сверху вниз
        [Fact]
        public void Test57()
        {
            var signal = new SingleChannelSignal(
                new float[] { 1, -1 }, 10);

            var analyzer = new ThresholdAnalyzer();

            var result = analyzer.Analyze(signal, 0);

            Assert.Equal(1, result.Markers.Count);
            Assert.Equal(
                CrossingDirection.Down,
                result.Markers[0].Direction);
        }

        // Проверка вызова события при обнаружении маркера
        [Fact]
        public void Test58()
        {
            var signal = new SingleChannelSignal(
                new float[] { -1, 1 }, 10);

            var analyzer = new ThresholdAnalyzer();

            MarkerDetectedEventArgs eventArgs = null;

            analyzer.MarkerDetected += (sender, args) =>
            {
                eventArgs = args;
            };

            analyzer.Analyze(signal, 0);

            Assert.NotNull(eventArgs);
            Assert.Same(signal, eventArgs.Signal);
            Assert.Equal(1, eventArgs.Marker.SampleIndex);
            Assert.Equal(0.1f, eventArgs.Time, 5);
            Assert.Equal(1f, eventArgs.Value);
        }
    }
}
