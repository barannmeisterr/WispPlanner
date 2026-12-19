using WispPlanner.Application.DataStructures.Raster;
using WispPlanner.Application.DTOs.PopDiscovery;

namespace WispPlanner.Application.Algorithms.Los
/// <summary>
/// Determines geometric line-of-sight visibility between
/// a Point of Presence (POP) candidate and a target building
/// using GEM-15 surface elevation data and fixed-step
/// three-dimensional line sampling.
/// </summary>
/// <remarks>
/// <para>
/// ALGORITHMIC RESPONSIBILITY
/// </para>
/// Implements the fundamental point-to-point visibility
/// calculation used by the automated POP discovery pipeline.
///
/// Evaluates whether intermediate terrain or elevated surface
/// features obstruct the theoretical straight line connecting
/// the source POP candidate and the target building.
///
/// Operates entirely on previously retrieved in-memory
/// geographical and elevation data.
///
/// Does not perform database queries, raster tile retrieval,
/// spatial index construction, or candidate ranking.
///
/// <para>
/// ELEVATION DATA MODEL
/// </para>
/// Uses the GEM-15 Digital Surface Model ninety-fifth
/// percentile (DSM P95) elevation layer.
///
/// GEM-15 provides elevation measurements with a native
/// spatial resolution of 15 meters.
///
/// DSM P95 represents an upper surface elevation estimate
/// that may include terrain, buildings, vegetation,
/// and other above-ground features.
///
/// Both source and target elevations are obtained from
/// their corresponding GEM-15 DSM P95 attributes.
///
/// The POP discovery model evaluates estimated rooftop-to-rooftop
/// visibility without introducing additional antenna mounting
/// heights or customer equipment installation heights.
///
/// Absolute surface elevations are used instead of normalized
/// building heights to maintain a consistent vertical
/// reference for line interpolation and obstruction testing.
///
/// <para>
/// SPATIAL COORDINATE SYSTEM
/// </para>
/// Uses GEM-15-adjusted sampling locations represented
/// in EPSG:32636 (WGS 84 / UTM Zone 36N).
///
/// Projected coordinates are expressed in meters and provide
/// a consistent metric representation for distance calculations,
/// raster indexing, and geographical radius constraints.
///
/// Original building address coordinates are preserved separately
/// from the adjusted raster sampling locations.
///
/// <para>
/// INPUT VALIDATION
/// </para>
/// Validates source and target spatial coordinates,
/// coordinate reference system consistency, elevation
/// availability, horizontal distance, and raster coverage.
///
/// Rejects invalid or unsupported visibility configurations
/// by returning an unknown visibility result.
///
/// Source and target locations must correspond to valid
/// raster positions within the relevant analysis region.
///
/// Identical raster endpoint cells do not provide sufficient
/// intermediate spatial information for a reliable
/// point-to-point visibility determination.
///
/// <para>
/// MATHEMATICAL VISIBILITY MODEL
/// </para>
/// Let the POP candidate position be:
///
/// A = (Ax, Ay, Az).
///
/// Let the target building position be:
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
/// For each intermediate sampling position:
///
/// t = i / N.
///
/// X(t) = Ax + t * (Bx - Ax).
///
/// Y(t) = Ay + t * (By - Ay).
///
/// Zlos(t) = Az + t * (Bz - Az).
///
/// The corresponding surface elevation is retrieved from
/// the shared DSM P95 raster layer:
///
/// Zsurface(t) = RasterGridView.GetDsmP95(X(t), Y(t)).
///
/// Vertical clearance is calculated as:
///
/// Clearance(t) = Zlos(t) - Zsurface(t).
///
/// A positive clearance indicates that the theoretical
/// line passes above the sampled surface.
///
/// A zero or negative clearance indicates that the sampled
/// surface intersects or exceeds the theoretical line,
/// resulting in a blocked visibility classification.
///
/// <para>
/// FIXED-STEP RASTER SAMPLING
/// </para>
/// Uses LineSampler to calculate intermediate sampling
/// positions along the source-to-target line segment.
///
/// The default sampling interval is 7.5 meters,
/// corresponding to half the GEM-15 raster cell size.
///
/// Sampling positions are evaluated between the source
/// and target endpoints.
///
/// Raster cells corresponding to the source and target
/// locations are excluded from obstruction testing.
///
/// This prevents the endpoint surfaces themselves from
/// being interpreted as intermediate obstacles.
///
/// Multiple sampling positions may correspond to the
/// same raster cell because the sampling interval is
/// smaller than the raster cell size.
///
/// The algorithm uses fixed-step sampling rather than
/// DDA-based or Bresenham-based raster traversal.
///
/// <para>
/// SHARED IN-MEMORY RASTER ACCESS
/// </para>
/// Retrieves intermediate surface elevations through
/// a candidate-specific RasterGridView.
///
/// The raster view references the shared RasterGrid
/// maintained by PopAnalysisContext.
///
/// The underlying elevation layers are stored as contiguous
/// single-precision floating-point arrays in application
/// memory (RAM).
///
/// Candidate-specific raster views provide zero-copy
/// access without duplicating the underlying elevation arrays.
///
/// Direct raster cell indexing provides O(1) lookup
/// complexity for valid sampling coordinates.
///
/// No database round trips, SQL queries, or individual
/// PostGIS raster value requests are required during
/// visibility evaluation.
///
/// <para>
/// EARLY TERMINATION
/// </para>
/// Terminates the visibility calculation immediately
/// when a valid intermediate surface sample obstructs
/// the theoretical line of sight.
///
/// Once an obstruction is identified, evaluating the
/// remaining sampling positions is unnecessary for
/// determining the blocked visibility classification.
///
/// Early termination reduces computational workload
/// for obstructed links, particularly in dense urban
/// environments and complex terrain.
///
/// The reported minimum clearance represents the minimum
/// clearance among evaluated samples rather than
/// necessarily the minimum across the complete line
/// when early termination occurs.
///
/// <para>
/// MISSING DATA HANDLING
/// </para>
/// Missing or invalid raster elevation values are
/// treated as unavailable measurements rather than
/// zero-meter surface elevations.
///
/// IEEE 754 NaN values represent missing raster samples
/// within the shared elevation arrays.
///
/// If missing intermediate data prevents a definitive
/// visibility determination, the result is classified
/// as unknown.
///
/// A confirmed obstruction takes precedence over
/// previously encountered missing elevation samples.
///
/// A link is not classified as visible solely because
/// no valid intermediate surface samples were available.
///
/// <para>
/// VISIBILITY CLASSIFICATION
/// </para>
/// Returns a LosResult containing one of the following
/// visibility states:
///
/// Visible:
/// Valid intermediate samples do not obstruct the line,
/// and no unresolved missing data prevents classification.
///
/// Blocked:
/// At least one valid intermediate surface sample
/// intersects or exceeds the theoretical line of sight.
///
/// Unknown:
/// Available spatial or elevation information is
/// insufficient for a definitive visibility determination.
///
/// The result also includes horizontal distance,
/// minimum evaluated vertical clearance, and the
/// number of evaluated samples.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Let D represent the horizontal source-to-target distance
/// and S represent the configured sampling interval.
///
/// The number of sampling segments is:
///
/// N = ceil(D / S).
///
/// Each intermediate sample requires constant-time
/// coordinate interpolation and raster cell access.
///
/// Worst-case time complexity:
///
/// O(N), equivalent to O(ceil(D / S)).
///
/// Best-case time complexity:
///
/// O(1), when validation fails immediately or an
/// obstruction is identified after a constant number
/// of sampling operations.
///
/// Auxiliary space complexity:
///
/// O(1).
///
/// The algorithm does not allocate a complete raster copy
/// or materialize the complete line sampling sequence.
///
/// Shared raster storage is maintained externally
/// and is not included in the per-link auxiliary
/// space complexity.
///
/// <para>
/// CONCURRENT EXECUTION
/// </para>
/// The algorithm operates on shared read-only elevation
/// data and candidate-specific spatial views.
///
/// Independent source-to-target visibility calculations
/// can therefore be executed concurrently by higher-level
/// parallel analysis components.
///
/// Thread scheduling, workload distribution, synchronization,
/// cancellation, and statistics aggregation are managed
/// outside this class.
///
/// <para>
/// MODELING LIMITATIONS
/// </para>
/// Implements geometric line-of-sight analysis rather
/// than a complete radio propagation model.
///
/// Does not evaluate:
///
/// - Fresnel zone clearance.
/// - Earth curvature.
/// - Atmospheric refraction.
/// - Diffraction.
/// - Reflection or multipath propagation.
/// - Free-space path loss.
/// - Antenna radiation patterns.
/// - Signal strength or receiver sensitivity.
/// - Additional antenna mounting heights.
///
/// Raster-derived surface elevations are estimates and
/// may include vegetation or neighboring structures.
///
/// Fixed-step sampling may miss obstacles smaller than
/// the native raster resolution or cells intersected
/// between consecutive sampling positions.
///
/// A visible result indicates geometric visibility under
/// the implemented model and does not independently
/// establish wireless link feasibility.
/// </remarks>
{
    public static class LosAlgorithm
    {
        public static LosResult Calculate(
            PopCandidateDto candidate,
            BinaDto target,
            RasterGridView view,
            double step = LineSampler.DefaultStep)
        {
            ArgumentNullException.ThrowIfNull(candidate);
            ArgumentNullException.ThrowIfNull(target);
            ArgumentNullException.ThrowIfNull(view);

            if (!double.IsFinite(step) || step <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(step));
            }

            var startGeometry = candidate.geometry_utm;
            var endGeometry = target.geometry_utm;

            // 1. Geometri doğrulama

            if (startGeometry is null ||
                endGeometry is null ||
                startGeometry.IsEmpty ||
                endGeometry.IsEmpty ||
                startGeometry.SRID != view.Srid ||
                endGeometry.SRID != view.Srid)
            {
                return new LosResult(
                    LosStatus.Unknown,
                    double.NaN,
                    double.NaN,
                    0);
            }

            // 2. Başlangıç ve bitiş koordinatları

            double startX = startGeometry.Coordinate.X;
            double startY = startGeometry.Coordinate.Y;

            double endX = endGeometry.Coordinate.X;
            double endY = endGeometry.Coordinate.Y;

            if (!double.IsFinite(startX) ||
                !double.IsFinite(startY) ||
                !double.IsFinite(endX) ||
                !double.IsFinite(endY))
            {
                return new LosResult(
                    LosStatus.Unknown,
                    double.NaN,
                    double.NaN,
                    0);
            }

            // 3. Yatay mesafe

            double distance = LineSampler.CalculateDistance(
                startX,
                startY,
                endX,
                endY);

            if (!double.IsFinite(distance) ||
                distance <= 0 ||
                distance > view.Radius)
            {
                return new LosResult(
                    LosStatus.Unknown,
                    distance,
                    double.NaN,
                    0);
            }

            // 4. Yükseklikleri DTO üzerinden al

            if (!candidate.gem15_dsm_p95.HasValue ||
                !target.gem15_dsm_p95.HasValue)
            {
                return new LosResult(
                    LosStatus.Unknown,
                    distance,
                    double.NaN,
                    0);
            }

            double startZ = candidate.gem15_dsm_p95.Value;
            double endZ = target.gem15_dsm_p95.Value;

            if (!double.IsFinite(startZ) ||
                !double.IsFinite(endZ))
            {
                return new LosResult(
                    LosStatus.Unknown,
                    distance,
                    double.NaN,
                    0);
            }

            // 5. Başlangıç ve bitiş raster indeksleri

            int startIndex = view.GetGlobalIndex(
                startX,
                startY);

            int endIndex = view.GetGlobalIndex(
                endX,
                endY);

            if (startIndex < 0 ||
                endIndex < 0 ||
                startIndex == endIndex)
            {
                return new LosResult(
                    LosStatus.Unknown,
                    distance,
                    double.NaN,
                    0);
            }

            // 6. Segment sayısı

            int segmentCount =
                LineSampler.CalculateSegmentCount(
                    distance,
                    step);

            // 7. Hesaplama değişkenleri

            bool hasNoData = false;

            int samplesChecked = 0;
            int validSamples = 0;

            double minimumClearance =
                double.PositiveInfinity;

            // 8. Line Sampling

            for (int i = 1; i < segmentCount; i++)
            {
                double t = (double)i / segmentCount;

                var sample = LineSampler.Interpolate(
                    startX,
                    startY,
                    startZ,
                    endX,
                    endY,
                    endZ,
                    t);

                int sampleIndex = view.GetGlobalIndex(
                    sample.X,
                    sample.Y);

                // Başlangıç ve bitiş hücrelerini atla.

                if (sampleIndex == startIndex ||
                    sampleIndex == endIndex)
                {
                    continue;
                }

                samplesChecked++;

                // Raster sınırı dışında

                if (sampleIndex < 0)
                {
                    hasNoData = true;
                    continue;
                }

                // Ara noktadaki yüzey kotu

                float obstacleZ = view.GetDsmP95(
                    sample.X,
                    sample.Y);

                // NoData kontrolü

                if (!float.IsFinite(obstacleZ))
                {
                    hasNoData = true;
                    continue;
                }

                validSamples++;

                // Görüş çizgisi ile yüzey arasındaki fark

                double clearance = sample.Z - obstacleZ;

                minimumClearance = Math.Min(
                    minimumClearance,
                    clearance);

                // 9. Early Termination

                if (clearance <= 0)
                {
                    return new LosResult(
                        LosStatus.Blocked,
                        distance,
                        minimumClearance,
                        samplesChecked);
                }
            }

            // 10. Nihai sonuç

            if (validSamples == 0)
            {
                minimumClearance = double.NaN;
            }

            LosStatus status =
                hasNoData || validSamples == 0
                    ? LosStatus.Unknown
                    : LosStatus.Visible;

            return new LosResult(
                status,
                distance,
                minimumClearance,
                samplesChecked);
        }
    }
}
