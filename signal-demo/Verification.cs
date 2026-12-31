namespace SignalDemo;

/// <summary>What was measured on one recording.</summary>
public sealed record Measurement(
    double NoiseRemovedDb, double DelayMs, int Beats, int Missed, int False, int Lost, int Reported, bool Repeatable);

/// <summary>One requirement, its limit, and the worst result found.</summary>
public sealed record Requirement(string Id, string Text, string Limit, string Worst, bool Passed);

public static class Verification
{
    private const int Rate = SignalGenerator.SampleRate;
    private const int MatchWindow = Rate * 60 / 1000;

    public static Measurement Measure(Recording recording)
    {
        var output = SignalCleaner.Run(recording.Raw);
        var values = Array.ConvertAll(output, s => s.Value);
        var ideal = Array.ConvertAll(SignalCleaner.Run(recording.Clean), s => s.Value);
        var again = SignalCleaner.Run(recording.Raw);

        var delay = LongestDelay(recording.BeatPeaks, BeatDetector.Find(ideal, Rate));
        var found = BeatDetector.Find(values, Rate);
        var missed = recording.BeatPeaks.Count(b => !found.Any(f => Math.Abs(f - b) <= MatchWindow));
        var extra = found.Count(f => !recording.BeatPeaks.Any(b => Math.Abs(f - b) <= MatchWindow));

        var before = SignalToNoise(recording.Clean, recording.Raw);
        var after = SignalToNoise(ideal, values);

        return new Measurement(
            after - before, 1000.0 * delay / Rate, recording.BeatPeaks.Length, missed, extra,
            recording.LostSamples, output.Count(s => s.WasLost), output.AsSpan().SequenceEqual(again));
    }

    public static IReadOnlyList<Requirement> Check(IReadOnlyList<Measurement> runs)
    {
        var mains = MainsReductionDb();
        var noise = runs.Min(r => r.NoiseRemovedDb);
        var delay = runs.Max(r => r.DelayMs);
        var beats = runs.Sum(r => r.Beats);
        var wrong = runs.Sum(r => r.Missed + r.False);
        var hidden = runs.Sum(r => Math.Abs(r.Lost - r.Reported));
        var changed = runs.Count(r => !r.Repeatable);

        return
        [
            new("R1", "Block 60 Hz mains interference", "at least 40 dB", mains >= 100 ? "over 100 dB" : $"{mains:F0} dB", mains >= 40),
            new("R2", "Improve signal against noise", "at least 12 dB", $"{noise:F1} dB", noise >= 12),
            new("R3", "Add little delay", "at most 25 ms", $"{delay:F0} ms", delay <= 25),
            new("R4", "Miss no beats, invent none", "1 error in 1,000", $"{wrong} in {beats:N0}", wrong * 1000L <= beats),
            new("R5", "Report every lost sample", "0 hidden", $"{hidden} hidden", hidden == 0),
            new("R6", "Give the same answer every time", "0 changes", $"{changed} changes", changed == 0),
        ];
    }

    // Run a pure mains tone through the cleaner and compare its size once the filters settle.
    private static double MainsReductionDb()
    {
        var tone = new double[10 * Rate];
        for (var i = 0; i < tone.Length; i++)
        {
            tone[i] = Math.Sin(2 * Math.PI * SignalGenerator.MainsHz * i / Rate);
        }

        var settled = SignalCleaner.Run(tone).Skip(tone.Length / 2).Select(s => s.Value * s.Value).Average();
        return 10 * Math.Log10(0.5 / Math.Max(settled, 1e-30));
    }

    // Lost samples have no value, so they are left out. The first two seconds let the filters settle.
    private static double SignalToNoise(double[] signal, double[] observed)
    {
        double power = 0, error = 0, mean = signal.Average();
        for (var i = 2 * Rate; i < signal.Length; i++)
        {
            if (!double.IsNaN(observed[i]))
            {
                power += Math.Pow(signal[i] - mean, 2);
                error += Math.Pow(observed[i] - signal[i], 2);
            }
        }

        return 10 * Math.Log10(power / error);
    }

    // How late each beat's peak comes out of the filters, without noise to blur it.
    private static int LongestDelay(int[] actual, int[] found) =>
        actual.Max(b => found.Select(f => f - b).MinBy(Math.Abs));
}
