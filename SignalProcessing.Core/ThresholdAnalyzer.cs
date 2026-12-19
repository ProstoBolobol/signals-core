using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    public sealed class ThresholdAnalyzer
    {
        public event EventHandler<MarkerDetectedEventArgs> MarkerDetected;

        public SignalAnalysisResult Analyze(
            SingleChannelSignal signal,
            float threshold)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            List<SignalMarker> markers = new List<SignalMarker>();

            float[] data = signal.Data;

            for (int i = 1; i < data.Length; i++)
            {
                CrossingDirection? direction = null;

                // Пересечение порога снизу вверх
                if (data[i - 1] < threshold && data[i] >= threshold)
                {
                    direction = CrossingDirection.Up;
                }
                // Пересечение порога сверху вниз
                else if (data[i - 1] > threshold && data[i] <= threshold)
                {
                    direction = CrossingDirection.Down;
                }

                if (direction.HasValue)
                {
                    SignalMarker marker =
                        new SignalMarker(i, direction.Value);

                    markers.Add(marker);

                    MarkerDetected?.Invoke(
                        this,
                        new MarkerDetectedEventArgs(signal, marker));
                }
            }

            return new SignalAnalysisResult(signal, markers);
        }
    }
}