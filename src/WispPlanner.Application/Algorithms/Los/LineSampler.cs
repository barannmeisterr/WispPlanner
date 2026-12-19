namespace WispPlanner.Application.Algorithms.Los
/// <summary>
/// Provides mathematical operations for fixed-step sampling
/// along three-dimensional line segments used in line-of-sight
/// (LOS) visibility analysis.
/// </summary>
/// <remarks>
/// <para>
/// SAMPLING STRATEGY
/// </para>
/// Implements a distance-based line sampling approach for
/// evaluating intermediate positions between a POP candidate
/// and a target building.
///
/// Uses a default sampling interval of 7.5 meters, corresponding
/// to half the spatial resolution of the 15-meter GEM-15 raster.
///
/// The sampling interval is configurable, allowing the analysis
/// to balance computational workload and spatial sampling density.
///
/// Fixed-step sampling is used instead of Digital Differential
/// Analyzer (DDA) or Bresenham-based raster traversal.
///
/// This approach evaluates regularly distributed positions
/// along a continuous geographical line segment rather than
/// explicitly enumerating every intersected raster cell.
///
/// <para>
/// COORDINATE SYSTEM
/// </para>
/// Operates on projected coordinates expressed in meters
/// using the WGS 84 / UTM Zone 36N coordinate reference
/// system (EPSG:32636).
///
/// Metric coordinates allow Euclidean distance calculations
/// without repeated geographical coordinate transformations.
///
/// <para>
/// MATHEMATICAL MODEL
/// </para>
/// Let A represent the source position and B represent
/// the target position.
///
/// A = (Ax, Ay, Az).
///
/// B = (Bx, By, Bz).
///
/// Horizontal distance:
///
/// D = sqrt((Bx - Ax)^2 + (By - Ay)^2).
///
/// Number of sampling segments:
///
/// N = ceil(D / SamplingStep).
///
/// Normalized interpolation parameter:
///
/// t = i / N.
///
/// Interpolated coordinates:
///
/// X(t) = Ax + t * (Bx - Ax).
///
/// Y(t) = Ay + t * (By - Ay).
///
/// Z(t) = Az + t * (Bz - Az).
///
/// The interpolated Z coordinate represents the theoretical
/// elevation of the unobstructed line of sight at the
/// corresponding horizontal position.
///
/// The actual distance between consecutive sampling positions
/// is D / N and does not exceed the configured sampling interval.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Individual distance calculations, segment count calculations,
/// and coordinate interpolation operations require O(1) time
/// and O(1) auxiliary space.
///
/// Evaluating all intermediate positions along a line requires
/// O(N) time, where N is the calculated number of segments.
///
/// The mathematical operations do not require materializing
/// the complete sequence of sampling positions in memory.
///
/// <para>
/// ANALYSIS LIMITATIONS
/// </para>
/// Sampling at half the raster cell size increases sampling
/// density but does not improve the native spatial resolution
/// of the underlying elevation dataset.
///
/// Fixed-step sampling does not guarantee that every raster
/// cell intersected by a line will be evaluated.
///
/// This component performs mathematical sampling operations
/// only and does not retrieve raster elevations, determine
/// visibility, evaluate Fresnel clearance, or perform
/// radio frequency propagation calculations.
/// </remarks>

{
    public static class LineSampler
    {
        public const double DefaultStep = 7.5;

        public static double CalculateDistance(
            double startX,
            double startY,
            double endX,
            double endY)
        {
            double dx = endX - startX;
            double dy = endY - startY;

            return Math.Sqrt(dx * dx + dy * dy);
        }

        public static int CalculateSegmentCount(
            double distance,
            double step = DefaultStep)
        {
            if (!double.IsFinite(distance) || distance < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(distance));
            }

            if (!double.IsFinite(step) || step <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(step));
            }

            return checked(
                (int)Math.Ceiling(distance / step));
        }

        public static (double X, double Y, double Z)
            Interpolate(
                double startX,
                double startY,
                double startZ,
                double endX,
                double endY,
                double endZ,
                double t)
        {
            return (
                startX + t * (endX - startX),
                startY + t * (endY - startY),
                startZ + t * (endZ - startZ)
            );
        }
    }
}