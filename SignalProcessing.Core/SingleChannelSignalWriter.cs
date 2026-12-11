
using System.IO;

namespace SignalProcessing.Core
{
    public static class SingleChannelSignalWriter
    {
        public static void SignalWriter(
            SingleChannelSignal data,
            string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(data.Frequency);

                foreach (double element in data.Signal)
                {
                    writer.WriteLine(element);
                }
            }
        }
    }
}
