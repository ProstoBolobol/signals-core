
using System;
using System.Linq;

namespace SignalProcessing.Core
{
    public static class OfflineFilter
    {
        public static float[] Filter(float[] data, int windowSize)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (windowSize <= 0 || windowSize % 2 == 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(windowSize),
                    "Размер окна должен быть положительным и нечётным.");
            }

            if (data.Length == 0)
                return Array.Empty<float>();

            int M = (windowSize - 1) / 2;

            float first = data[0    ];
            float last = data[data.Length - 1];

            float[] extended = new float[data.Length + 2 * M];

            for (int i = 0; i < M; i++)
                extended[i] = first;

            for (int i = 0; i < data.Length; i++)
                extended[M + i] = data[i];

            for (int i = 0; i < M; i++)
                extended[M + data.Length + i] = last;

            return Enumerable.Range(0, data.Length)
                .Select(i => (float)Enumerable.Range(0, windowSize)
                    .Select(j => extended[i + j])
                    .Average())
                .ToArray();
        }
    }
}
