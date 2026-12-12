using System;
using System.Collections.Generic;
using System.Linq;

namespace SignalProcessing.Core
{
    public static class SignalOperations
    {
        public static SingleChannelSignal Sum(
            List<SingleChannelSignal> signals)
        {
            if (signals == null || signals.Count == 0)
                throw new ArgumentException("Нет сигналов для сложения.");

            double frequency = signals[0].Frequency;

            foreach (SingleChannelSignal signal in signals)
            {
                if (Math.Abs(signal.Frequency - frequency) > 0.00001)
                    throw new ArgumentException(
                        "Частоты сигналов должны совпадать.");
            }

            int maxLength = signals.Max(x => x.Signal.Length);
            double[] result = new double[maxLength];

            foreach (SingleChannelSignal signal in signals)
            {
                for (int i = 0; i < signal.Signal.Length; i++)
                {
                    result[i] += signal.Signal[i];
                }
            }

            return new SingleChannelSignal(frequency, result);
        }

        public static SingleChannelSignal Concat(
            List<SingleChannelSignal> signals)
        {
            if (signals == null || signals.Count == 0)
                throw new ArgumentException("Нет сигналов для объединения.");

            double frequency = signals[0].Frequency;

            foreach (SingleChannelSignal signal in signals)
            {
                if (Math.Abs(signal.Frequency - frequency) > 0.00001)
                    throw new ArgumentException(
                        "Частоты сигналов должны совпадать.");
            }

            double[] result = signals
                .SelectMany(x => x.Signal)
                .ToArray();

            return new SingleChannelSignal(frequency, result);
        }
    }
}