using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    public sealed class SignalMarker
    {
        public int SampleIndex { get; }
        public CrossingDirection Direction { get; }

        public SignalMarker(int sampleIndex, CrossingDirection direction)
        {
            SampleIndex = sampleIndex;
            Direction = direction;
        }
    }
}
