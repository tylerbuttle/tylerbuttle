namespace SignalDemo;

/// <summary>Finds beats as local peaks above half the typical beat height.</summary>
public static class BeatDetector
{
    private const double MinimumGapSeconds = 0.35;
    private const double SettlingSeconds = 0.25;

    public static int[] Find(ReadOnlySpan<double> signal, int sampleRate)
    {
        var threshold = 0.5 * TypicalPeak(signal, sampleRate);
        var gap = (int)(MinimumGapSeconds * sampleRate);
        var beats = new List<int>();

        // The filters need a moment to settle, so nothing is reported before then.
        for (var i = (int)(SettlingSeconds * sampleRate); i < signal.Length - 1; i++)
        {
            if (signal[i] < threshold || signal[i] < signal[i - 1] || signal[i] <= signal[i + 1])
            {
                continue;
            }

            if (beats.Count > 0 && i - beats[^1] < gap)
            {
                if (signal[i] > signal[beats[^1]])
                {
                    beats[^1] = i;
                }
            }
            else
            {
                beats.Add(i);
            }
        }

        return [.. beats];
    }

    // The median of the highest value in each two-second block, so one outlier can't set the level.
    private static double TypicalPeak(ReadOnlySpan<double> signal, int sampleRate)
    {
        var block = 2 * sampleRate;
        var peaks = new List<double>();
        for (var start = 0; start + block <= signal.Length; start += block)
        {
            var highest = double.MinValue;
            foreach (var value in signal.Slice(start, block))
            {
                highest = Math.Max(highest, value);
            }

            peaks.Add(highest);
        }

        peaks.Sort();
        return peaks[peaks.Count / 2];
    }
}
