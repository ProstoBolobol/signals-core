
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SignalProcessing.Core
{
    public static class SingleChannelSignalReader
    {
        public static SingleChannelSignal SignalReader(string filePath)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                double frequency = double.Parse(reader.ReadLine());

                List<double> signal = new List<double>();

                while (true)
                {
                    string line = reader.ReadLine();

                    if (line == null)
                        break;

                    signal.Add(double.Parse(line));
                }

                double[] arrSignal = signal.ToArray();

                SingleChannelSignal data =
                    new SingleChannelSignal(frequency, arrSignal);

                return data;
            }
        }
    }
}
