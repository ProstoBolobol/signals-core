
using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    public static class SignalOperations
    {
        public static SingleChannelSignal Sum(
            IReadOnlyList<SingleChannelSignal> signals)
        {
            float frequency = ValidateSignals(signals);

            int maxLength = 0;

            foreach (SingleChannelSignal signal in signals)
            {
                if (signal.Data.Length > maxLength)
                    maxLength = signal.Data.Length;
            }

            float[] result = new float[maxLength];

            foreach (SingleChannelSignal signal in signals)
            {
                for (int i = 0; i < signal.Data.Length; i++)
                {
                    result[i] += signal.Data[i];
                }
            }

            return new SingleChannelSignal(result, frequency);
        }

        public static SingleChannelSignal Concat(
            IReadOnlyList<SingleChannelSignal> signals)
        {
            float frequency = ValidateSignals(signals);

            int totalLength = 0;

            foreach (SingleChannelSignal signal in signals)
            {
                totalLength += signal.Data.Length;
            }

            float[] result = new float[totalLength];

            int position = 0;

            foreach (SingleChannelSignal signal in signals)
            {
                Array.Copy(
                    signal.Data,
                    0,
                    result,
                    position,
                    signal.Data.Length);

                position += signal.Data.Length;
            }

            return new SingleChannelSignal(result, frequency);
        }

        private static float ValidateSignals(
            IReadOnlyList<SingleChannelSignal> signals)
        {
            if (signals == null)
                throw new ArgumentNullException(nameof(signals));

            if (signals.Count == 0)
                throw new ArgumentException(
                    "Список сигналов пуст.",
                    nameof(signals));

            if (signals[0] == null)
                throw new ArgumentNullException(
                    nameof(signals),
                    "Список содержит null.");

            float frequency = signals[0].Frequency;

            foreach (SingleChannelSignal signal in signals)
            {
                if (signal == null)
                    throw new ArgumentNullException(
                        nameof(signals),
                        "Список содержит null.");

                if (Math.Abs(frequency - signal.Frequency) > 1e-5f)
                {
                    throw new ArgumentException(
                        $"Частоты сигналов различаются: " +
                        $"{frequency} Гц и {signal.Frequency} Гц.",
                        nameof(signals));
                }
            }

            return frequency;
        }


    }
}
