using SignalDemo;

const int Recordings = 500;

// A new set of recordings every day. Pass a date (YYYY-MM-DD) to repeat an earlier run exactly.
var date = args.Length > 1 ? DateOnly.ParseExact(args[1], "yyyy-MM-dd") : Today();
var firstSeed = date.DayNumber * Recordings;

var example = SignalGenerator.Create(firstSeed);
var runs = new Measurement[Recordings];
Parallel.For(0, Recordings, i => runs[i] = Verification.Measure(SignalGenerator.Create(firstSeed + i)));
var requirements = Verification.Check(runs);

foreach (var r in requirements)
{
    Console.WriteLine($"{(r.Passed ? "PASS" : "FAIL")}  {r.Id}  {r.Text,-34} {r.Limit,-16} worst: {r.Worst}");
}

if (requirements.Any(r => !r.Passed))
{
    Console.Error.WriteLine("A requirement failed, so nothing was published.");
    return 1;
}

if (args.Length > 0)
{
    Report.Publish(args[0], date, Recordings, example, runs[0], requirements);
}

return 0;

static DateOnly Today() => DateOnly.FromDateTime(
    TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Toronto")).DateTime);
