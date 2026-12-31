namespace SignalDemo;

/// <summary>A simulated recording. Lost samples are NaN in <see cref="Raw"/>.</summary>
public sealed record Recording(double[] Clean, double[] Raw, int[] BeatPeaks, int LostSamples);

/// <summary>
/// Creates pulse-like test signals with the problems real sensors have.
/// All data is computer-generated, and a seed always gives the same recording.
/// </summary>
public static class SignalGenerator
{
    public const int SampleRate = 500;
    public const double MainsHz = 60;

    public static Recording Create(int seed, double seconds = 30)
    {
        var random = new Random(seed);
        var clean = new double[(int)(seconds * SampleRate)];
        var beats = AddBeats(clean, random);

        var driftHz = 0.08 + 0.12 * random.NextDouble();
        var driftPhase = 2 * Math.PI * random.NextDouble();
        var mainsPhase = 2 * Math.PI * random.NextDouble();

        var raw = new double[clean.Length];
        for (var i = 0; i < raw.Length; i++)
        {
            var t = i / (double)SampleRate;
            raw[i] = clean[i]
                + 0.50 * Math.Sin(2 * Math.PI * driftHz * t + driftPhase)
                + 0.30 * Math.Sin(2 * Math.PI * MainsHz * t + mainsPhase)
                + 0.10 * Gaussian(random);
        }

        AddSpikes(raw, random);
        return new Recording(clean, raw, beats, DropSamples(raw, random));
    }

    private static int[] AddBeats(double[] signal, Random random)
    {
        var beats = new List<int>();
        var interval = 60.0 / random.Next(55, 101);
        var end = signal.Length / (double)SampleRate;

        for (var t = 0.6; t < end - 0.6; t += interval * (0.95 + 0.10 * random.NextDouble()))
        {
            AddBump(signal, t, height: 1.0, width: 0.040);
            AddBump(signal, t + 0.22, height: 0.28, width: 0.055);
            beats.Add((int)Math.Round(t * SampleRate));
        }

        return [.. beats];
    }

    private static void AddBump(double[] signal, double centre, double height, double width)
    {
        var first = Math.Max(0, (int)((centre - 5 * width) * SampleRate));
        var last = Math.Min(signal.Length - 1, (int)((centre + 5 * width) * SampleRate));
        for (var i = first; i <= last; i++)
        {
            var distance = (i / (double)SampleRate - centre) / width;
            signal[i] += height * Math.Exp(-0.5 * distance * distance);
        }
    }

    // One-sample glitches, at least 10 ms apart, such as a loose connector produces.
    private static void AddSpikes(double[] signal, Random random)
    {
        for (var i = random.Next(200, 900); i < signal.Length; i += random.Next(200, 900))
        {
            signal[i] += random.Next(2) == 0 ? 2.5 : -2.5;
        }
    }

    // Short gaps of 10 to 40 ms, such as a dropped USB packet produces.
    private static int DropSamples(double[] signal, Random random)
    {
        for (var gap = 0; gap < 4; gap++)
        {
            var start = random.Next(SampleRate, signal.Length - SampleRate);
            Array.Fill(signal, double.NaN, start, random.Next(5, 21));
        }

        return signal.Count(double.IsNaN);
    }

    private static double Gaussian(Random random) =>
        Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
}
