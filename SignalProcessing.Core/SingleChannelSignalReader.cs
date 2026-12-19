
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    public static class SingleChannelSignalReader
    {
        public static SingleChannelSignal Read(string filePath)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string frequencyLine = reader.ReadLine();

                if (frequencyLine == null)
                {
                    throw new InvalidDataException(
                        "Файл пуст. Ошибка.");
                }

                if (!float.TryParse(
                    frequencyLine,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out float frequency))
                {
                    throw new InvalidDataException(
                        "Некорректная частота.");
                }

                if (frequency <= 0 ||
                    float.IsNaN(frequency) ||
                    float.IsInfinity(frequency))
                {
                    throw new InvalidDataException(
                        "Частота должна быть положительной. Ошибка.");
                }

                List<float> data = new List<float>();

                int lineNumber = 1;

                while (true)
                {
                    string line = reader.ReadLine();

                    if (line == null)
                        break;

                    lineNumber++;

                    if (!float.TryParse(
                        line,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out float value))
                    {
                        throw new InvalidDataException(
                            "Некорректное значение");
                    }

                    data.Add(value);
                }

                if (data.Count == 0)
                {
                    throw new InvalidDataException(
                        "В файле отсутствуют отсчёты сигнала.");
                }

                return new SingleChannelSignal(
                    data.ToArray(),
                    frequency);
            }
        }
    }
}
