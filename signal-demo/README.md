# Signal demo

A small C# program that cleans a noisy sensor signal, finds the beats in it, and checks its own results against written requirements. It has no dependencies beyond .NET 10.

All data is computer-generated. This is a demonstration, not a medical device, and it contains no client code.

## What it does

1. **Simulates** 500 recordings with slow drift, 60 Hz mains interference, random noise, one-sample spikes and lost data.
2. **Cleans** each one sample by sample, as if it were arriving from a device.
3. **Finds** the beats and compares them with the ones it put in.
4. **Checks** the worst result of all 500 against six requirements.
5. **Publishes** the charts and table on [the profile page](https://github.com/tylerbuttle), only if every requirement passes.

It runs every day on a new set of recordings.

## Requirements and where they are checked

| ID | Requirement | Limit | Implemented in | Checked in |
| :-- | :-- | :-- | :-- | :-- |
| R1 | Block 60 Hz mains interference | at least 40 dB | `Biquad.Notch` | `MainsReductionDb` |
| R2 | Improve signal against noise | at least 12 dB | `SignalCleaner` | `SignalToNoise` |
| R3 | Add little delay | at most 25 ms | `SignalCleaner` | `LongestDelay` |
| R4 | Miss no beats, invent none | 1 error in 1,000 | `BeatDetector` | `Measure` |
| R5 | Report every lost sample | 0 hidden | `CleanSample.WasLost` | `Measure` |
| R6 | Give the same answer every time | 0 changes | all of the above | `Measure` |

## Decisions

- **Never look ahead.** Filtering a saved file in both directions gives a prettier trace with no delay, but a live instrument can't do that.
- **Mark lost data, don't hide it.** Gaps are bridged so the filters stay stable, and every bridged sample is flagged.
- **Bridge gaps with the last cleaned value.** Using the last raw reading turned a spike just before a gap into a false beat. The checks caught it.
- **Report the worst case.** An average hides the recording that went wrong.
- **Allow a small error rate for beats.** When data is lost right at a beat's peak, no filter can recover it, so "zero errors ever" would be a promise nobody could keep.

## Run it

```
dotnet run -c Release
```

To repeat an earlier day exactly, from this folder:

```
dotnet run -c Release -- .. 2026-12-30
```

That also rewrites the charts and table in this copy of the repository.

## Licence

The code in this folder is available under the [MIT License](LICENSE). The rest of the repository, including the profile graphics and text, is not covered by it.
