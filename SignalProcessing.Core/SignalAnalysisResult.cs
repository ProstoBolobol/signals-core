using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    public sealed class SignalAnalysisResult
    {
        public SingleChannelSignal Signal { get; }
        public IReadOnlyList<SignalMarker> Markers { get; }

        public SignalAnalysisResult(
            SingleChannelSignal signal,
            IReadOnlyList<SignalMarker> markers)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            if (markers == null)
                throw new ArgumentNullException(nameof(markers));

            Signal = signal;
            Markers = new List<SignalMarker>(markers).AsReadOnly();
        }
    }
}
