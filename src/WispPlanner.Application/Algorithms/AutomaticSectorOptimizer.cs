
using WispPlanner.Application.DTOs.Optimization;

namespace WispPlanner.Application.Algorithms;
/// <summary>
/// Performs automatic sector orientation optimization based on
/// the geographical azimuth distribution of buildings surrounding
/// a Point of Presence (POP).
/// </summary>
/// <remarks>
/// <para>
/// SECTOR CONFIGURATIONS
/// </para>
/// Evaluates four sector configurations:
///
/// - Single 90-degree sector.
/// - Single 120-degree sector.
/// - Omnidirectional 360-degree coverage.
/// - Four independent 90-degree sectors.
///
/// <para>
/// ANGULAR DATA PREPROCESSING
/// </para>
/// Normalizes building azimuths to the [0, 360) interval,
/// sorts them in ascending order, and stores them in an
/// in-memory array for subsequent optimization.
///
/// Rejects non-finite azimuth values.
///
/// <para>
/// SLIDING WINDOW AND TWO-POINTER TECHNIQUE
/// </para>
/// Uses a sliding window algorithm with two pointers to
/// determine the optimal orientation of single-sector
/// configurations.
///
/// Extends the sorted azimuth array by duplicating its
/// elements with a 360-degree offset, transforming the
/// circular search space into a linear representation.
///
/// This technique handles angular wraparound at the
/// 0/360-degree boundary without special-case searches.
///
/// Maximizes the number of buildings within a half-open
/// angular interval defined by the sector beamwidth.
///
/// The sliding window operates in O(N) time after sorting.
///
/// <para>
/// FOUR-SECTOR LOAD BALANCING
/// </para>
/// Uses exhaustive search to evaluate 90 possible base
/// orientations at one-degree resolution.
///
/// Exploits rotational symmetry to avoid evaluating
/// equivalent four-sector configurations.
///
/// Assigns each building to one of four non-overlapping
/// 90-degree sectors according to its relative azimuth.
///
/// Applies a hierarchical optimization strategy:
///
/// 1. Minimize the maximum building count per sector.
/// 2. Minimize the sum of squared sector building counts.
///
/// This approach balances the geographical distribution
/// of potential subscribers across the four sectors.
///
/// <para>
/// IN-MEMORY COMPUTATION
/// </para>
/// Reuses the same normalized and sorted azimuth array
/// across all sector configurations.
///
/// Performs optimization entirely in application memory
/// without additional database queries.
///
/// <para>
/// ALGORITHMIC COMPLEXITY
/// </para>
/// Let N represent the number of target building records.
///
/// Azimuth normalization: O(N).
/// Azimuth sorting: O(N log N).
/// Single-sector optimization: O(N).
/// Omnidirectional coverage: O(1).
/// Four-sector optimization: O(90 * N).
///
/// Overall time complexity: O(N log N).
/// Auxiliary space complexity: O(N).
///
/// <para>
/// MODEL LIMITATIONS
/// </para>
/// Coverage is determined exclusively by horizontal
/// angular distribution.
///
/// Does not evaluate antenna radiation patterns,
/// signal strength, radio link budgets, terrain
/// obstructions, LOS, or Fresnel zone clearance.
///
/// Sector load balancing represents building count
/// distribution rather than actual network traffic
/// or bandwidth demand.
///
/// Returns sector orientations, building counts,
/// and geometrical coverage percentages through
/// AutomaticSectorOptimizationDto.
/// </remarks>
public sealed class AutomaticSectorOptimizer
{
    public AutomaticSectorOptimizationDto Optimize(
        PopOptimizationContextDto context)
    {
        ArgumentNullException.ThrowIfNull(context);

        // POP çevresindeki binaların azimutlarını al.
        double[] angles = context.Buildings
            .Select(b => Normalize(b.AzimuthDegrees))
            .OrderBy(a => a)
            .ToArray();

        int total = angles.Length;

        var results = new List<SectorOptimizationResultDto>
        {
            OptimizeSingleSector(
                angles,
                90,
                SectorConfigurationType.Sector90),

            OptimizeSingleSector(
                angles,
                120,
                SectorConfigurationType.Sector120),

            OptimizeOmni(angles),

            OptimizeFourSector90(angles)
        };

        return new AutomaticSectorOptimizationDto(
            PopCandidateId: context.Pop.Id,
            TotalBuildingCount: total,
            SearchRadiusMeters: context.SearchRadiusMeters,
            Configurations: results
        );
    }

    // Azimutu [0, 360) aralığına getir.
    private static double Normalize(double angle)
    {
        if (!double.IsFinite(angle))
            throw new ArgumentException(
                "Geçersiz bina azimutu.");

        return ((angle % 360) + 360) % 360;
    }

    // Tek 90° veya 120° sektör için
    // en fazla binayı kapsayan yönü bul.
    private static SectorOptimizationResultDto
        OptimizeSingleSector(
            double[] angles,
            double beamwidth,
            SectorConfigurationType type)
    {
        int n = angles.Length;

        if (n == 0)
        {
            return CreateResult(
                type,
                0,
                0,
                new[]
                {
                    new OptimizedSectorDto(
                        1, 0, beamwidth, 0)
                });
        }

        // Dairesel açıları doğrusal hale getir.
        double[] extended = new double[n * 2];

        for (int i = 0; i < n; i++)
        {
            extended[i] = angles[i];
            extended[i + n] = angles[i] + 360;
        }

        int right = 0;
        int bestCount = 0;
        double bestStart = 0;

        // Sliding Window: [start, start + beamwidth)
        for (int left = 0; left < n; left++)
        {
            if (right < left)
                right = left;

            double end = extended[left] + beamwidth;

            while (right < left + n &&
                   extended[right] < end)
            {
                right++;
            }

            int count = right - left;

            if (count > bestCount)
            {
                bestCount = count;
                bestStart = extended[left];
            }
        }

        // Sektörün merkez azimutu
        double centerAzimuth =
            Normalize(bestStart + beamwidth / 2);

        var sectors = new[]
        {
            new OptimizedSectorDto(
                SectorNumber: 1,
                AzimuthDegrees: centerAzimuth,
                BeamwidthDegrees: beamwidth,
                BuildingCount: bestCount)
        };

        return CreateResult(
            type,
            n,
            bestCount,
            sectors);
    }

    // Omni anten: bütün yönleri geometrik olarak kapsar.
    private static SectorOptimizationResultDto
        OptimizeOmni(double[] angles)
    {
        int n = angles.Length;

        return CreateResult(
            SectorConfigurationType.Omni360,
            n,
            n,
            new[]
            {
                new OptimizedSectorDto(
                    SectorNumber: 1,
                    AzimuthDegrees: 0,
                    BeamwidthDegrees: 360,
                    BuildingCount: n)
            });
    }

    // Dört 90° sektör toplamda 360° kapsar.
    // Amaç: binaları sektörler arasında dengeli dağıtmak.
    private static SectorOptimizationResultDto
        OptimizeFourSector90(double[] angles)
    {
        int n = angles.Length;

        int[] bestCounts = new int[4];
        int bestMaximum = int.MaxValue;
        long bestSquaredLoad = long.MaxValue;
        double bestBaseAzimuth = 0;

        // İlk sürüm: 1 derecelik çözünürlük.
        // 90° döndürülmüş düzenler eşdeğer olduğu için
        // 0-89° aralığını incelemek yeterli.
        for (int baseAzimuth = 0;
             baseAzimuth < 90;
             baseAzimuth++)
        {
            int[] counts = new int[4];

            foreach (double angle in angles)
            {
                double relative =
                    Normalize(angle - baseAzimuth);

                int sectorIndex =
                    (int)Math.Floor(relative / 90);

                counts[sectorIndex]++;
            }

            int maximum = counts.Max();

            long squaredLoad = counts.Sum(
                c => (long)c * c);

            // Önce en kalabalık sektörü küçült.
            // Eşitlikte toplam yük dengesini iyileştir.
            if (maximum < bestMaximum ||
                (maximum == bestMaximum &&
                 squaredLoad < bestSquaredLoad))
            {
                bestMaximum = maximum;
                bestSquaredLoad = squaredLoad;
                bestBaseAzimuth = baseAzimuth;
                bestCounts = counts;
            }
        }

        var sectors = new List<OptimizedSectorDto>();

        for (int i = 0; i < 4; i++)
        {
            // Her sektörün merkez yönü
            double azimuth = Normalize(
                bestBaseAzimuth + i * 90 + 45);

            sectors.Add(
                new OptimizedSectorDto(
                    SectorNumber: i + 1,
                    AzimuthDegrees: azimuth,
                    BeamwidthDegrees: 90,
                    BuildingCount: bestCounts[i])
            );
        }

        return CreateResult(
            SectorConfigurationType.FourSector90,
            n,
            n,
            sectors);
    }

    private static SectorOptimizationResultDto
        CreateResult(
            SectorConfigurationType type,
            int total,
            int covered,
            IReadOnlyList<OptimizedSectorDto> sectors)
    {
        double percentage = total == 0
            ? 0
            : covered * 100.0 / total;

        return new SectorOptimizationResultDto(
            Configuration: type,
            SectorCount: sectors.Count,
            CoveredBuildingCount: covered,
            CoveragePercentage: percentage,
            Sectors: sectors
        );
    }
}
