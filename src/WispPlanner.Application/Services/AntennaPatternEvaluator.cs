
using System.Text.Json;

namespace WispPlanner.Application.Services;
/// <summary>
/// Represents an individual angular sample of an antenna
/// radiation pattern.
/// </summary>
/// <remarks>
/// Contains the angular position and corresponding horizontal
/// (azimuth) and vertical (elevation) radiation pattern values.
///
/// Used by AntennaPatternEvaluator to represent parsed
/// antenna radiation measurements in application memory.
///
/// The numerical interpretation of radiation values depends
/// on the source antenna pattern's value semantics.
/// </remarks>
public sealed record AntennaPatternSample(
    double AngleDegrees,
    double AzimuthValue,
    double ElevationValue);



/// <summary>
/// Parses and evaluates antenna radiation patterns using
/// angular normalization, binary search, and circular
/// linear interpolation.
/// </summary>
/// <remarks>
/// <para>
/// JSON PATTERN PARSING
/// </para>
/// Converts JSON-based antenna radiation measurements
/// into a structured collection of AntennaPatternSample
/// records stored in application memory.
///
/// Requires exactly 360 explicit angular samples containing
/// angle, azimuth, and elevation values.
///
/// Validates numerical finiteness, sorts samples by angle,
/// and rejects duplicate angular positions.
///
/// <para>
/// ANGULAR NORMALIZATION
/// </para>
/// Calculates the relative angle between the antenna
/// orientation and the target building azimuth.
///
/// RelativeAngle = TargetAzimuth - AntennaAzimuth.
///
/// Normalizes the resulting angle to the signed interval
/// [-180, 180) using modular arithmetic.
///
/// <para>
/// BINARY SEARCH
/// </para>
/// Uses binary search over the sorted angular samples
/// to locate an exact measurement or the two neighboring
/// samples surrounding the requested angle.
///
/// Returns the stored azimuth value directly when an
/// exact angular match is found.
///
/// Avoids sequential scanning of the entire radiation
/// pattern during repeated directional evaluations.
///
/// <para>
/// LINEAR INTERPOLATION
/// </para>
/// Estimates intermediate radiation pattern values
/// using the following mathematical formula:
///
/// y = y0 + (x - x0) * (y1 - y0) / (x1 - x0).
///
/// Allows antenna radiation values to be evaluated at
/// fractional angles between discrete measurements.
///
/// <para>
/// CIRCULAR INTERPOLATION
/// </para>
/// Handles angular wraparound between the first and
/// last radiation pattern samples using 360-degree offsets.
///
/// Preserves circular interpolation across the angular
/// boundary without duplicating the sample collection.
///
/// <para>
/// IN-MEMORY COMPUTATION
/// </para>
/// Allows parsed radiation patterns to be reused across
/// multiple antenna orientations and target buildings.
///
/// Performs directional evaluations without additional
/// JSON parsing, database queries, or sample collection
/// allocations.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Let N represent the number of radiation pattern samples.
///
/// JSON parsing: O(N).
/// Sample sorting: O(N log N).
/// Angular uniqueness validation: O(N).
/// Angular normalization: O(1).
/// Binary search: O(log N).
/// Linear interpolation: O(1).
///
/// Overall pattern preparation: O(N log N).
/// Directional evaluation: O(log N).
/// Parsed pattern storage: O(N).
/// Additional evaluation space: O(1).
///
/// Evaluation complexity assumes constant-time indexed
/// access to the supplied sample collection.
///
/// <para>
/// MODEL LIMITATIONS
/// </para>
/// Evaluates horizontal radiation pattern values only.
///
/// Elevation pattern values are parsed and retained
/// but are not evaluated by the current implementation.
///
/// Assumes sorted, unique, and appropriately normalized
/// angular samples during directional evaluation.
///
/// Does not independently convert attenuation values
/// into absolute antenna gain or perform radio link
/// budget calculations.
/// </remarks>
public sealed class AntennaPatternEvaluator
{
    public IReadOnlyList<AntennaPatternSample> ParseSamples(
        JsonDocument samplesJson)
    {
        ArgumentNullException.ThrowIfNull(samplesJson);

        var root = samplesJson.RootElement;

        if (root.ValueKind != JsonValueKind.Array)
            throw new ArgumentException(
                "Patern örnekleri JSON dizisi olmalıdır.");

        var samples = new List<AntennaPatternSample>();

        foreach (var item in root.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object)
                throw new ArgumentException(
                    "Açık açılı patern nesnesi bekleniyor.");

            double angle =
                item.GetProperty("angle_deg").GetDouble();

            double azimuth =
                item.GetProperty("azimuth_value").GetDouble();

            double elevation =
                item.GetProperty("elevation_value").GetDouble();

            if (!double.IsFinite(angle) ||
                !double.IsFinite(azimuth) ||
                !double.IsFinite(elevation))
                throw new ArgumentException(
                    "Patern sayısal değerleri geçersiz.");

            samples.Add(new AntennaPatternSample(
                angle, azimuth, elevation));
        }

        if (samples.Count != 360)
            throw new ArgumentException(
                "360 örnekli açık açılı patern bekleniyor.");

        samples.Sort((a, b) =>
            a.AngleDegrees.CompareTo(b.AngleDegrees));

        for (int i = 1; i < samples.Count; i++)
        {
            if (samples[i].AngleDegrees <=
                samples[i - 1].AngleDegrees)
                throw new ArgumentException(
                    "Tekrarlanan veya sırasız açı bulundu.");
        }

        return samples;
    }

    public double EvaluateAzimuthValue(
        IReadOnlyList<AntennaPatternSample> samples,
        double antennaAzimuthDegrees,
        double targetAzimuthDegrees)
    {
        if (samples.Count < 2)
            throw new ArgumentException(
                "En az iki patern örneği gereklidir.");

        double relativeAngle = NormalizeSigned(
            targetAzimuthDegrees - antennaAzimuthDegrees);

        return InterpolateCircular(samples, relativeAngle);
    }

    private static double InterpolateCircular(
        IReadOnlyList<AntennaPatternSample> samples,
        double angle)
    {
        int n = samples.Count;

        if (angle < samples[0].AngleDegrees)
        {
            return Interpolate(
                samples[n - 1].AngleDegrees - 360,
                samples[n - 1].AzimuthValue,
                samples[0].AngleDegrees,
                samples[0].AzimuthValue,
                angle);
        }

        if (angle > samples[n - 1].AngleDegrees)
        {
            return Interpolate(
                samples[n - 1].AngleDegrees,
                samples[n - 1].AzimuthValue,
                samples[0].AngleDegrees + 360,
                samples[0].AzimuthValue,
                angle);
        }

        int left = 0;
        int right = n - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            double current = samples[mid].AngleDegrees;

            if (current == angle)
                return samples[mid].AzimuthValue;

            if (current < angle)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return Interpolate(
            samples[right].AngleDegrees,
            samples[right].AzimuthValue,
            samples[left].AngleDegrees,
            samples[left].AzimuthValue,
            angle);
    }

    private static double Interpolate(
        double x0, double y0,
        double x1, double y1,
        double x)
    {
        return y0 + (x - x0) * (y1 - y0) / (x1 - x0);
    }

    private static double NormalizeSigned(double angle)
    {
        if (!double.IsFinite(angle))
            throw new ArgumentException(
                "Açı sonlu bir sayı olmalıdır.");

        return ((angle + 180) % 360 + 360) % 360 - 180;
    }
}
