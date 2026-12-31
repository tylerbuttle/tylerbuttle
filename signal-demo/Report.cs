using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SignalDemo;

/// <summary>Writes the measured results into the profile page: two charts and a table.</summary>
public static partial class Report
{
    private const string Red = "#e07f6d", Green = "#6cc79c", Blue = "#74bff8", White = "#f2f4f7", Grey = "#c3cad5";

    private sealed record Layout(double Left, double Right, double Top, bool Narrow);

    public static void Publish(
        string root, DateOnly date, int recordings, Recording example, Measurement measured, IReadOnlyList<Requirement> requirements)
    {
        var folder = Path.Combine(root, "signal-demo", "template");
        var layouts = JsonSerializer.Deserialize<Dictionary<string, Layout>>(
            File.ReadAllText(Path.Combine(folder, "layout.json")), JsonSerializerOptions.Web)!;

        foreach (var (suffix, layout) in layouts)
        {
            var template = File.ReadAllText(Path.Combine(folder, $"signal{suffix}.svg"));
            var drawing = Draw(layout, date, recordings, example, measured, requirements);
            File.WriteAllText(Path.Combine(root, "assets", $"signal{suffix}.svg"), RemoveUnusedGlyphs(template.Replace("<!--RESULTS-->", drawing)));
        }

        var page = Path.Combine(root, "README.md");
        File.WriteAllText(page, ResultsBlock().Replace(
            File.ReadAllText(page), m => m.Groups[1].Value + Table(date, recordings, measured, requirements) + m.Groups[2].Value));
    }

    private static string Draw(
        Layout box, DateOnly date, int recordings, Recording example, Measurement measured, IReadOnlyList<Requirement> requirements)
    {
        var svg = new StringBuilder();
        var (left, right, y) = (box.Left, box.Right, box.Top);
        var small = box.Narrow ? 13 : 14;
        var seconds = box.Narrow ? 4 : 7;
        var start = 4 * SignalGenerator.SampleRate;
        var window = new Range(start, start + seconds * SignalGenerator.SampleRate);

        var cleaned = Array.ConvertAll(SignalCleaner.Run(example.Raw), s => s.Value);
        var beats = BeatDetector.Find(cleaned, SignalGenerator.SampleRate);

        Text(svg, "In: noise, drift, spikes and lost data", left, y + 14, small, Grey);
        Trace(svg, example.Raw[window], left, right, y + 24, 92, Red, "a");
        Text(svg, box.Narrow ? "Out: clean, with beats found" : "Out: clean signal, with every beat found marked", left, y + 142, small, Grey);
        var (low, scale) = Trace(svg, cleaned[window], left, right, y + 152, 92, Green, "b");
        foreach (var beat in beats.Where(b => b >= start && b < window.End.Value))
        {
            var x = left + (right - left) * (beat - start) / (double)(window.End.Value - start);
            Add(svg, $"""<circle class="dot" cx="{x:F1}" cy="{y + 244 - (cleaned[beat] - low) * scale:F1}" r="4.5" fill="#0d0f13" stroke="{White}" stroke-width="2"/>""");
        }

        y += 274;
        var figures = new[]
        {
            ($"{measured.NoiseRemovedDb:F1} dB", "less noise"),
            ($"{measured.DelayMs:F0} ms", "delay added"),
            ($"{measured.Beats - measured.Missed} of {measured.Beats}", "beats found"),
        };
        for (var i = 0; i < figures.Length; i++)
        {
            var x = left + i * (right - left) / 3 + (i == 0 ? 0 : 8);
            Text(svg, figures[i].Item1, x, y + 26, box.Narrow ? 21 : 30, White, bold: true);
            Text(svg, figures[i].Item2, x, y + 50, small, Grey);
        }

        y += 98;
        Text(svg, "// REQUIREMENTS TRACED TO TESTS", left, y, box.Narrow ? 16 : 18, Blue, bold: true);
        if (!box.Narrow)
        {
            Text(svg, "Limit", left + 372, y, small, Grey);
            Text(svg, "Worst result", left + 556, y, small, Grey);
        }

        y += 18;
        foreach (var r in requirements)
        {
            Add(svg, $"""<path d="M{left} {y}H{right}" stroke="#fff" stroke-opacity=".16"/>""");
            Text(svg, r.Id, left, y + 28, 15, Blue, bold: true);
            if (box.Narrow)
            {
                Text(svg, r.Text, left + 34, y + 28, 15, White);
                Text(svg, $"Limit {r.Limit}. Worst {r.Worst}", left + 34, y + 51, 12.5, Grey);
            }
            else
            {
                Text(svg, r.Text, left + 42, y + 28, 15, White);
                Text(svg, r.Limit, left + 372, y + 28, 15, Grey);
                Text(svg, r.Worst, left + 556, y + 28, 15, White);
            }

            Add(svg, $"""<path d="M{right - 18} {y + 23}l5 6l10 -13" fill="none" stroke="{Green}" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round"/>""");
            y += box.Narrow ? 66 : 43;
        }

        Add(svg, $"""<path d="M{left} {y}H{right}" stroke="#fff" stroke-opacity=".16"/>""");
        Text(svg, $"Worst of {recordings} simulated recordings.", left, y + 28, small, Grey);
        Text(svg, $"Last run {date:yyyy-MM-dd}.", box.Narrow ? left : left + 340, y + (box.Narrow ? 49 : 28), small, Grey);
        return svg.ToString();
    }

    // Lost samples leave a visible gap in the line. Returns the scale, so markers can be placed on it.
    private static (double Low, double Scale) Trace(
        StringBuilder svg, double[] signal, double left, double right, double top, double height, string colour, string id)
    {
        var known = signal.Where(v => !double.IsNaN(v)).ToArray();
        var low = known.Min();
        var scale = height / (known.Max() - low);
        var path = new StringBuilder();
        var drawing = false;
        for (var i = 0; i < signal.Length; i += 2)
        {
            if (double.IsNaN(signal[i]))
            {
                drawing = false;
                continue;
            }

            var x = left + (right - left) * i / (signal.Length - 1);
            path.Append(CultureInfo.InvariantCulture, $"{(drawing ? 'L' : 'M')}{x:F1} {top + height - (signal[i] - low) * scale:F1}");
            drawing = true;
        }

        Add(svg, $"""<path class="{id}" d="{path}" fill="none" stroke="{colour}" stroke-width="{(id == "a" ? 1.3 : 2.4)}" stroke-linejoin="round"/>""");
        return (low, scale);
    }

    private static string Table(DateOnly date, int recordings, Measurement measured, IReadOnlyList<Requirement> requirements)
    {
        var table = new StringBuilder();
        table.Append(CultureInfo.InvariantCulture, $"\nToday's example: **{measured.NoiseRemovedDb:F1} dB** less noise, **{measured.DelayMs:F0} ms** delay added, **{measured.Beats - measured.Missed} of {measured.Beats}** beats found.\n\n");
        table.Append("| ID | Requirement | Limit | Worst result | Test |\n| :-- | :-- | :-- | :-- | :-- |\n");
        foreach (var r in requirements)
        {
            table.Append($"| {r.Id} | {r.Text} | {r.Limit} | {r.Worst} | {(r.Passed ? "Pass" : "Fail")} |\n");
        }

        table.Append(CultureInfo.InvariantCulture, $"\nWorst result across {recordings} simulated recordings. Last run {date:yyyy-MM-dd}.\n");
        return table.ToString();
    }

    // Text is drawn from font outlines in the template, because GitHub blocks web fonts in images.
    private static void Text(StringBuilder svg, string value, double x, double y, double size, string colour, bool bold = false)
    {
        const double UnitsPerEm = 2000, Advance = 1200;
        var scale = size / UnitsPerEm;
        Add(svg, $"""<g fill="{colour}" transform="translate({x:F1} {y:F1}) scale({scale:F5} {-scale:F5})">""");
        for (var i = 0; i < value.Length; i++)
        {
            if (value[i] != ' ')
            {
                Add(svg, $"""<use href="#g{(bold ? 600 : 400)}_{(int)value[i]:x}" x="{i * Advance}"/>""");
            }
        }

        svg.Append("</g>");
    }

    private static void Add(StringBuilder svg, FormattableString text) => svg.Append(FormattableString.Invariant(text));

    private static string RemoveUnusedGlyphs(string svg) =>
        Glyph().Replace(svg, m => svg.Contains($"#{m.Groups[1].Value}\"") ? m.Value : "");

    [GeneratedRegex("""<path id="(g\d+_[0-9a-f]+)" d="[^"]*"/>""")]
    private static partial Regex Glyph();

    [GeneratedRegex("(<!-- signal:start -->\n).*?(\n<!-- signal:end -->)", RegexOptions.Singleline)]
    private static partial Regex ResultsBlock();
}
