namespace SignalDemo;

/// <summary>One cleaned sample. <see cref="WasLost"/> marks a value the sensor never delivered.</summary>
public readonly record struct CleanSample(double Value, bool WasLost);

/// <summary>
/// Cleans a signal one sample at a time, as it would arrive from a device.
/// It never looks ahead, so the delay it adds is the delay a user would see.
/// </summary>
public sealed class SignalCleaner
{
    private readonly Biquad _mains;
    private readonly Biquad _smooth;
    private readonly Biquad _drift;
    private double _previous, _beforePrevious, _lastMiddle;
    private bool _started;

    public SignalCleaner(double sampleRate, double mainsHz)
    {
        _mains = Biquad.Notch(sampleRate, mainsHz, q: 2);
        _smooth = Biquad.LowPass(sampleRate, 18);
        _drift = Biquad.HighPass(sampleRate, 0.5);
    }

    public CleanSample Process(double sample)
    {
        var lost = double.IsNaN(sample);
        if (lost)
        {
            // Hold the last cleaned value, and say so. Holding the last raw reading
            // would stretch a spike that arrived just before the gap.
            sample = _lastMiddle;
        }

        if (!_started)
        {
            // Begin as if the first reading had always been there, so settling isn't mistaken for a beat.
            _previous = _beforePrevious = sample;
            _drift.Settle(_smooth.Settle(_mains.Settle(sample)));
            _started = true;
        }

        // The middle of three samples removes a one-sample spike completely.
        var middle = Math.Max(Math.Min(sample, _previous), Math.Min(Math.Max(sample, _previous), _beforePrevious));
        (_beforePrevious, _previous, _lastMiddle) = (_previous, sample, middle);

        return new CleanSample(_drift.Process(_smooth.Process(_mains.Process(middle))), lost);
    }

    public static CleanSample[] Run(double[] signal)
    {
        var cleaner = new SignalCleaner(SignalGenerator.SampleRate, SignalGenerator.MainsHz);
        return Array.ConvertAll(signal, cleaner.Process);
    }
}

/// <summary>Second-order filter (transposed direct form II, RBJ cookbook coefficients).</summary>
public sealed class Biquad
{
    private readonly double _b0, _b1, _b2, _a1, _a2;
    private double _z1, _z2;

    private Biquad(double b0, double b1, double b2, double a0, double a1, double a2) =>
        (_b0, _b1, _b2, _a1, _a2) = (b0 / a0, b1 / a0, b2 / a0, a1 / a0, a2 / a0);

    public double Process(double x)
    {
        var y = _b0 * x + _z1;
        _z1 = _b1 * x - _a1 * y + _z2;
        _z2 = _b2 * x - _a2 * y;
        return y;
    }

    /// <summary>Sets the state the filter would reach on a constant input, and returns its output.</summary>
    public double Settle(double x)
    {
        var y = x * (_b0 + _b1 + _b2) / (1 + _a1 + _a2);
        _z2 = _b2 * x - _a2 * y;
        _z1 = _b1 * x - _a1 * y + _z2;
        return y;
    }

    public static Biquad LowPass(double sampleRate, double hz)
    {
        var (cos, alpha) = Design(sampleRate, hz, Math.Sqrt(0.5));
        return new((1 - cos) / 2, 1 - cos, (1 - cos) / 2, 1 + alpha, -2 * cos, 1 - alpha);
    }

    public static Biquad HighPass(double sampleRate, double hz)
    {
        var (cos, alpha) = Design(sampleRate, hz, Math.Sqrt(0.5));
        return new((1 + cos) / 2, -(1 + cos), (1 + cos) / 2, 1 + alpha, -2 * cos, 1 - alpha);
    }

    public static Biquad Notch(double sampleRate, double hz, double q)
    {
        var (cos, alpha) = Design(sampleRate, hz, q);
        return new(1, -2 * cos, 1, 1 + alpha, -2 * cos, 1 - alpha);
    }

    private static (double Cos, double Alpha) Design(double sampleRate, double hz, double q)
    {
        var w = 2 * Math.PI * hz / sampleRate;
        return (Math.Cos(w), Math.Sin(w) / (2 * q));
    }
}
