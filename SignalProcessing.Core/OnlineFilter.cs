
using System;

namespace SignalProcessing.Core
{
    public class OnlineFilter
    {
        private readonly int windowSize;
        private readonly float[] buffer;

        private int bufferIndex;
        private int bufferCount;
        private float bufferSum;
        private bool isInitialized;

        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(windowSize),
                    "Размер окна должен быть положительным.");
            }

            this.windowSize = windowSize;
            buffer = new float[windowSize];

            bufferIndex = 0;
            bufferCount = 0;
            bufferSum = 0f;
            isInitialized = false;
        }

        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (data.Length == 0)
                return Array.Empty<float>();

            float[] result = new float[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                if (!isInitialized)
                {
                    for (int j = 0; j < windowSize - 1; j++)
                    {
                        buffer[j] = data[i];
                        bufferSum += data[i];
                        bufferCount++;
                    }

                    bufferIndex = windowSize - 1;
                    isInitialized = true;
                }

                if (bufferCount == windowSize)
                {
                    bufferSum -= buffer[bufferIndex];
                }
                else
                {
                    bufferCount++;
                }

                buffer[bufferIndex] = data[i];
                bufferSum += data[i];

                bufferIndex = (bufferIndex + 1) % windowSize;

                result[i] = bufferSum / windowSize;
            }

            return result;
        }
    }
}
