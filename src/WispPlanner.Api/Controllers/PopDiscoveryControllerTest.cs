using Microsoft.AspNetCore.Mvc;
using NetTopologySuite.IO;
using System.Diagnostics;
using WispPlanner.Application.DataStructures.Raster;
using WispPlanner.Application.DataStructures.Spatial;
using WispPlanner.Application.Interfaces;
using WispPlanner.Application.Services.PopDiscovery;
using WispPlanner.Application.Algorithms.Los;
using WispPlanner.Application.DTOs.PopDiscovery;
namespace WispPlanner.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PopDiscoveryControllerTest : ControllerBase
{
    private readonly IPopDiscoveryRepository _repository;
    private readonly RasterGridBuilder _rasterGridBuilder;
    private readonly PopAnalysisContextBuilder _contextBuilder;
    public PopDiscoveryControllerTest(
        IPopDiscoveryRepository repository, RasterGridBuilder rasterGridBuilder, PopAnalysisContextBuilder contextBuilder)
    {
        _repository = repository;
        _rasterGridBuilder = rasterGridBuilder;
        _contextBuilder = contextBuilder;
    }

    [HttpGet("multi-pop-los")]
    public async Task<IActionResult> MultiPopLos(
    Guid mahalleId,
    int limit = 100,
    LosExecutionMode executionMode =
        LosExecutionMode.Sequential,
    int maxDegreeOfParallelism = 4,
    double step = LineSampler.DefaultStep,
    CancellationToken cancellationToken = default)
    {
        if (mahalleId == Guid.Empty)
        {
            return BadRequest("Invalid mahalle ID.");
        }

        if (limit < 1 || limit > 300)
        {
            return BadRequest("Invalid candidate limit.");
        }

        if (maxDegreeOfParallelism < 1 ||
            maxDegreeOfParallelism >
                Environment.ProcessorCount)
        {
            return BadRequest("Invalid parallelism degree.");
        }

        if (!double.IsFinite(step) || step < 1)
        {
            return BadRequest("Invalid sampling step.");
        }

        if (!Enum.IsDefined(executionMode))
        {
            return BadRequest("Invalid execution mode.");
        }

        var totalStopwatch = Stopwatch.StartNew();

        // 1. Context hazırlanır.

        var contextStopwatch = Stopwatch.StartNew();

        var context = await _contextBuilder.BuildAsync(
            mahalleId,
            limit,
            100.0,
            10.0);

        contextStopwatch.Stop();

        cancellationToken.ThrowIfCancellationRequested();

        // 2. Bütün POP adaylarının LOS analizi

        var result = MultiPopLosAlgorithm.Calculate(
            context,
            executionMode,
            maxDegreeOfParallelism,
            step,
            cancellationToken);

        // 3. JSON sonuçları

        var candidates = result.Results.Select(r => new
        {
            r.OptimizationRank,

            OriginalPopRank =
                r.Candidate.PopRank,

            r.Candidate.Id,
            r.Candidate.YolId,
            r.Candidate.MahalleId,
            r.Candidate.Name,
            r.Candidate.IlceAdi,
            r.Candidate.MahalleAdi,
            r.Candidate.YolAdi,

            Longitude =
                r.Candidate.gem15_sample_geometry
                    ?.Coordinate.X,

            Latitude =
                r.Candidate.gem15_sample_geometry
                    ?.Coordinate.Y,

            BuildingHeight =
                r.Candidate.gem15_ndsm_p95,

            DsmP95 =
                r.Candidate.gem15_dsm_p95,

            Dtm =
                r.Candidate.gem15_dtm,

            // Önceki GDAL Viewshed istatistikleri

            GdalVisibleBuildings =
                r.Candidate.VisibleBuildings,

            GdalVisibilityRatio =
                r.Candidate.VisibilityRatio,

            // Yeni LOS istatistikleri

            r.Statistics.AnalyzedBuildings,

            r.Statistics.VisibleBuildings,

            r.Statistics.BlockedBuildings,

            r.Statistics.UnknownBuildings,

            r.Statistics.VisibilityRatio,

            r.Statistics.TotalSamplesChecked,

            LosExecutionMs =
                r.Statistics.ExecutionTimeMs,

            r.SpatialQueryMs,

            r.RasterViewCreationMs,

            r.TotalExecutionMs,

            r.Statistics.CountValidation

        }).ToList();

        totalStopwatch.Stop();

        return Ok(new
        {
            MahalleId = mahalleId,

            ExecutionMode =
                result.ExecutionMode.ToString(),

            result.MaxDegreeOfParallelism,

            result.SamplingStep,

            AnalysisRadius =
                context.AnalysisRadius,

            ProcessorCount =
                Environment.ProcessorCount,

            RequestedPopCount = limit,

            result.AnalyzedPopCount,

            SharedBuildingCount =
                context.BuildingCount,

            Summary = new
            {
                result.TotalLosCalculations,

                result.TotalVisibleBuildings,

                result.TotalBlockedBuildings,

                result.TotalUnknownBuildings,

                result.TotalSamplesChecked,

                result.LosCalculationsPerSecond,

                result.CountValidation
            },

            Performance = new
            {
                ContextBuildMs =
                    contextStopwatch.Elapsed.TotalMilliseconds,

                AnalysisMs =
                    result.ExecutionTimeMs,

                AnalysisSeconds =
                    result.ExecutionTimeSeconds,

                TotalExecutionMs =
                    totalStopwatch.Elapsed.TotalMilliseconds
            },

            BestCandidate =
                candidates.FirstOrDefault(),

            Candidates = candidates
        });
    }

    [HttpGet("benchmark-parallel-los")]
    public async Task<IActionResult> BenchmarkParallelLos(
    Guid mahalleId,
    int popRank = 1,
    double step = LineSampler.DefaultStep,
    int repetitions = 3,
    CancellationToken cancellationToken = default)
    {
        if (mahalleId == Guid.Empty)
        {
            return BadRequest("Invalid mahalle ID.");
        }

        if (popRank < 1 || popRank > 100)
        {
            return BadRequest("Invalid POP rank.");
        }

        if (!double.IsFinite(step) || step < 1)
        {
            return BadRequest("Sampling step must be at least 1.");
        }

        if (repetitions < 1 || repetitions > 10)
        {
            return BadRequest("Invalid repetition count.");
        }

        var totalStopwatch = Stopwatch.StartNew();

        // 1. Context yalnızca bir defa oluşturulur.

        var contextStopwatch = Stopwatch.StartNew();

        var context = await _contextBuilder.BuildAsync(
            mahalleId,
            100,
            100.0,
            10.0);

        contextStopwatch.Stop();

        // 2. POP adayını seç.

        var candidate = context.Candidates
            .FirstOrDefault(c => c.PopRank == popRank);

        if (candidate is null ||
            candidate.geometry_utm is null ||
            candidate.geometry_utm.IsEmpty)
        {
            return NotFound("POP candidate not found.");
        }

        double popX = candidate.geometry_utm.Coordinate.X;
        double popY = candidate.geometry_utm.Coordinate.Y;

        if (!context.RasterGrid.Contains(popX, popY))
        {
            return BadRequest("POP is outside the raster.");
        }

        // 3. Ortak RasterGridView

        var view = new RasterGridView(
            context.RasterGrid,
            popX,
            popY,
            context.AnalysisRadius);

        // 4. STRtree sorgusu yalnızca bir defa yapılır.

        var spatialStopwatch = Stopwatch.StartNew();

        var targetIndices = context.SpatialIndex.QueryRadius(
            popX,
            popY,
            context.AnalysisRadius);

        spatialStopwatch.Stop();

        int[] degrees = { 1, 2, 4 };

        // 5. Warm-up: JIT etkisini azalt.

        var warmupIndices = targetIndices
            .Take(500)
            .ToArray();

        foreach (int degree in degrees)
        {
            ParallelLosAlgorithm.Calculate(
                candidate,
                context.SpatialIndex,
                warmupIndices,
                view,
                degree,
                step,
                cancellationToken);
        }

        // 6. Benchmark sonuçları

        var runs = new Dictionary<int, List<LosStatistics>>();

        foreach (int degree in degrees)
        {
            runs[degree] = new List<LosStatistics>();
        }

        // Her tekrarda farklı çalışma sırası kullan.
        // Böylece sıra etkisini bir miktar azalt.

        for (int repetition = 0;
             repetition < repetitions;
             repetition++)
        {
            for (int i = 0; i < degrees.Length; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int degree =
                    degrees[(i + repetition) % degrees.Length];

                LosStatistics statistics =
                    ParallelLosAlgorithm.Calculate(
                        candidate,
                        context.SpatialIndex,
                        targetIndices,
                        view,
                        degree,
                        step,
                        cancellationToken);

                runs[degree].Add(statistics);
            }
        }

        // 7. Tek worker referans süresi

        double baselineMs = runs[1]
            .Average(r => r.ExecutionTimeMs);

        LosStatistics reference = runs[1][0];

        // 8. Sonuçları karşılaştır.

        var benchmarks = degrees.Select(degree =>
        {
            var measurements = runs[degree];

            double averageMs = measurements
                .Average(r => r.ExecutionTimeMs);

            double speedup = averageMs > 0
                ? baselineMs / averageMs
                : 0;

            bool resultsMatch = measurements.All(r =>
                r.AnalyzedBuildings ==
                    reference.AnalyzedBuildings &&

                r.VisibleBuildings ==
                    reference.VisibleBuildings &&

                r.BlockedBuildings ==
                    reference.BlockedBuildings &&

                r.UnknownBuildings ==
                    reference.UnknownBuildings &&

                r.TotalSamplesChecked ==
                    reference.TotalSamplesChecked);

            return new
            {
                MaxDegreeOfParallelism = degree,

                Repetitions = repetitions,

                AverageExecutionMs = averageMs,

                MinimumExecutionMs = measurements
                    .Min(r => r.ExecutionTimeMs),

                MaximumExecutionMs = measurements
                    .Max(r => r.ExecutionTimeMs),

                ExecutionTimesMs = measurements
                    .Select(r => r.ExecutionTimeMs)
                    .ToArray(),

                Speedup = speedup,

                ParallelEfficiency =
                    speedup / degree * 100.0,

                AverageBuildingsPerSecond =
                    averageMs > 0
                        ? reference.AnalyzedBuildings *
                            1000.0 / averageMs
                        : 0,

                ResultsMatch = resultsMatch,

                Statistics = measurements[0]
            };
        }).ToList();

        var fastest = benchmarks
            .OrderBy(b => b.AverageExecutionMs)
            .First();

        totalStopwatch.Stop();

        return Ok(new
        {
            MahalleId = mahalleId,

            SamplingStep = step,

            AnalysisRadius = context.AnalysisRadius,

            ProcessorCount = Environment.ProcessorCount,

            Pop = new
            {
                candidate.Id,
                candidate.Name,
                candidate.PopRank,
                candidate.gem15_ndsm_p95
            },

            TotalBuildings = context.BuildingCount,

            RadiusQueryCount = targetIndices.Count,

            ContextBuildMs =
                contextStopwatch.Elapsed.TotalMilliseconds,

            SpatialQueryMs =
                spatialStopwatch.Elapsed.TotalMilliseconds,

            Benchmarks = benchmarks,

            AllResultsMatch =
                benchmarks.All(b => b.ResultsMatch),

            FastestConfiguration = new
            {
                fastest.MaxDegreeOfParallelism,

                fastest.AverageExecutionMs,

                fastest.Speedup,

                fastest.ParallelEfficiency,

                fastest.AverageBuildingsPerSecond
            },

            TotalExecutionMs =
                totalStopwatch.Elapsed.TotalMilliseconds
        });
    }


    [HttpGet("test-single-pop-los")]
    public async Task<IActionResult> TestSinglePopLos(
    Guid mahalleId,
    int popRank = 1,
    double step = LineSampler.DefaultStep)
    {
        if (mahalleId == Guid.Empty)
        {
            return BadRequest("Invalid mahalle ID.");
        }

        if (popRank < 1 || popRank > 100)
        {
            return BadRequest("Invalid POP rank.");
        }

        if (!double.IsFinite(step) || step <= 0)
        {
            return BadRequest("Invalid sampling step.");
        }

        var totalStopwatch = Stopwatch.StartNew();

        // 1. Ortak analiz context'ini oluştur.

        var contextStopwatch = Stopwatch.StartNew();

        var context = await _contextBuilder.BuildAsync(
            mahalleId,
            100,
            100.0,
            10.0);

        contextStopwatch.Stop();

        // 2. POP adayını seç.

        var candidate = context.Candidates
            .FirstOrDefault(c => c.PopRank == popRank);

        if (candidate is null ||
            candidate.geometry_utm is null ||
            candidate.geometry_utm.IsEmpty)
        {
            return NotFound("POP candidate not found.");
        }

        double popX = candidate.geometry_utm.Coordinate.X;
        double popY = candidate.geometry_utm.Coordinate.Y;

        if (!context.RasterGrid.Contains(popX, popY))
        {
            return BadRequest("POP is outside the raster.");
        }

        // 3. Zero-Copy RasterGridView oluştur.

        var viewStopwatch = Stopwatch.StartNew();

        var view = new RasterGridView(
            context.RasterGrid,
            popX,
            popY,
            context.AnalysisRadius);

        viewStopwatch.Stop();

        // 4. STRtree ile hedef binaları bul.

        var spatialStopwatch = Stopwatch.StartNew();

        var targetIndices = context.SpatialIndex.QueryRadius(
            popX,
            popY,
            context.AnalysisRadius);

        spatialStopwatch.Stop();

        // 5. İstatistik değişkenleri.

        int analyzedBuildings = 0;
        int visibleBuildings = 0;
        int blockedBuildings = 0;
        int unknownBuildings = 0;
        int excludedSelf = 0;

        long totalSamplesChecked = 0;
        long totalMaximumSamples = 0;

        double totalDistance = 0;
        int validDistanceCount = 0;

        // 6. Sequential LOS hesaplaması.

        var losStopwatch = Stopwatch.StartNew();

        foreach (int index in targetIndices)
        {
            var target =
                context.SpatialIndex.GetBuilding(index);

            // POP'un kendisini analiz etme.

            if (target.Id == candidate.Id &&
                target.YolId == candidate.YolId &&
                target.MahalleId == candidate.MahalleId)
            {
                excludedSelf++;
                continue;
            }

            LosResult result = LosAlgorithm.Calculate(
                candidate,
                target,
                view,
                step);

            analyzedBuildings++;

            totalSamplesChecked += result.SamplesChecked;

            if (double.IsFinite(result.Distance))
            {
                totalDistance += result.Distance;
                validDistanceCount++;

                if (result.Distance > 0 &&
                    result.Distance <= context.AnalysisRadius)
                {
                    totalMaximumSamples += Math.Max(
                        0,
                        LineSampler.CalculateSegmentCount(
                            result.Distance,
                            step) - 1);
                }
            }

            switch (result.Status)
            {
                case LosStatus.Visible:
                    visibleBuildings++;
                    break;

                case LosStatus.Blocked:
                    blockedBuildings++;
                    break;

                case LosStatus.Unknown:
                    unknownBuildings++;
                    break;
            }
        }

        losStopwatch.Stop();

        // 7. İstatistikleri hesapla.

        double visibilityRatio = analyzedBuildings > 0
            ? visibleBuildings * 100.0 / analyzedBuildings
            : 0;

        double blockedRatio = analyzedBuildings > 0
            ? blockedBuildings * 100.0 / analyzedBuildings
            : 0;

        double unknownRatio = analyzedBuildings > 0
            ? unknownBuildings * 100.0 / analyzedBuildings
            : 0;

        double averageDistance = validDistanceCount > 0
            ? totalDistance / validDistanceCount
            : 0;

        double averageSamples = analyzedBuildings > 0
            ? (double)totalSamplesChecked / analyzedBuildings
            : 0;

        double uncheckedSampleRatio = totalMaximumSamples > 0
            ? 100.0 * (1.0 -
                (double)totalSamplesChecked /
                totalMaximumSamples)
            : 0;

        double losSeconds =
            losStopwatch.Elapsed.TotalSeconds;

        double buildingsPerSecond = losSeconds > 0
            ? analyzedBuildings / losSeconds
            : 0;

        double averageLosMicroseconds = analyzedBuildings > 0
            ? losStopwatch.Elapsed.TotalMilliseconds *
                1000.0 / analyzedBuildings
            : 0;

        totalStopwatch.Stop();

        // 8. Sonuçları döndür.

        return Ok(new
        {
            MahalleId = mahalleId,

            ExecutionMode = "Sequential",

            AnalysisRadius = context.AnalysisRadius,

            SamplingStep = step,

            Pop = new
            {
                candidate.Id,
                candidate.Name,
                candidate.PopRank,
                candidate.IlceAdi,
                candidate.MahalleAdi,
                candidate.YolAdi,

                X = popX,
                Y = popY,

                Longitude =
                    candidate.gem15_sample_geometry?.Coordinate.X,

                Latitude =
                    candidate.gem15_sample_geometry?.Coordinate.Y,

                Dsm = candidate.gem15_dsm,
                Dtm = candidate.gem15_dtm,
                DsmP95 = candidate.gem15_dsm_p95,

                BuildingHeight = candidate.gem15_ndsm_p95
            },

            RasterView = new
            {
                view.Srid,
                view.Width,
                view.Height,
                view.PixelCount,
                view.CellSize
            },

            SpatialIndex = new
            {
                TotalBuildings = context.BuildingCount,
                RadiusQueryCount = targetIndices.Count,
                ExcludedSelf = excludedSelf
            },

            LosStatistics = new
            {
                AnalyzedBuildings = analyzedBuildings,
                VisibleBuildings = visibleBuildings,
                BlockedBuildings = blockedBuildings,
                UnknownBuildings = unknownBuildings,

                VisibilityRatio = visibilityRatio,
                BlockedRatio = blockedRatio,
                UnknownRatio = unknownRatio,

                AverageDistance = averageDistance,

                CountValidation =
                    analyzedBuildings ==
                    visibleBuildings +
                    blockedBuildings +
                    unknownBuildings
            },

            SamplingStatistics = new
            {
                TotalMaximumSamples = totalMaximumSamples,

                TotalSamplesChecked = totalSamplesChecked,

                AverageSamplesPerBuilding = averageSamples,

                UncheckedSampleRatio = uncheckedSampleRatio
            },

            Performance = new
            {
                ContextBuildMs =
                    contextStopwatch.Elapsed.TotalMilliseconds,

                ViewCreationMs =
                    viewStopwatch.Elapsed.TotalMilliseconds,

                SpatialQueryMs =
                    spatialStopwatch.Elapsed.TotalMilliseconds,

                TotalLosCalculationMs =
                    losStopwatch.Elapsed.TotalMilliseconds,

                TotalLosCalculationSeconds = losSeconds,

                AverageLosMicroseconds =
                    averageLosMicroseconds,

                BuildingsPerSecond = buildingsPerSecond,

                TotalExecutionMs =
                    totalStopwatch.Elapsed.TotalMilliseconds
            }
        });
    }

    [HttpGet("test-single-los")]
    public async Task<IActionResult> TestSingleLos(
    Guid mahalleId,
    int popRank = 1,
    double targetDistance = 1500.0,
    double step = LineSampler.DefaultStep)
    {
        if (mahalleId == Guid.Empty)
        {
            return BadRequest("Invalid mahalle ID.");
        }

        if (popRank < 1 || popRank > 100)
        {
            return BadRequest("Invalid POP rank.");
        }

        if (!double.IsFinite(targetDistance) ||
            targetDistance <= 0 ||
            targetDistance > 3000)
        {
            return BadRequest("Invalid target distance.");
        }

        if (!double.IsFinite(step) || step <= 0)
        {
            return BadRequest("Invalid sampling step.");
        }

        var totalStopwatch = Stopwatch.StartNew();

        // 1. Ortak veri havuzunu oluştur.

        var contextStopwatch = Stopwatch.StartNew();

        var context = await _contextBuilder.BuildAsync(
            mahalleId,
            100,
            100.0,
            10.0);

        contextStopwatch.Stop();

        // 2. POP adayını seç.

        var candidate = context.Candidates
            .FirstOrDefault(c => c.PopRank == popRank);

        if (candidate is null ||
            candidate.geometry_utm is null ||
            candidate.geometry_utm.IsEmpty)
        {
            return NotFound("POP candidate not found.");
        }

        double popX = candidate.geometry_utm.Coordinate.X;
        double popY = candidate.geometry_utm.Coordinate.Y;

        if (!context.RasterGrid.Contains(popX, popY))
        {
            return BadRequest("POP is outside the raster.");
        }

        // 3. POP'a özel RasterGridView oluştur.

        var viewStopwatch = Stopwatch.StartNew();

        var view = new RasterGridView(
            context.RasterGrid,
            popX,
            popY,
            context.AnalysisRadius);

        viewStopwatch.Stop();

        // 4. STRtree ile hedef binaları bul.

        var spatialStopwatch = Stopwatch.StartNew();

        var targetIndices = context.SpatialIndex.QueryRadius(
            popX,
            popY,
            context.AnalysisRadius);

        spatialStopwatch.Stop();

        // 5. İstenen mesafeye en yakın hedefi seç.

        var targetStopwatch = Stopwatch.StartNew();

        BinaDto? selectedTarget = null;

        double bestDistanceDifference =
            double.PositiveInfinity;

        int eligibleTargetCount = 0;

        int popCellIndex = view.GetGlobalIndex(popX, popY);

        foreach (int index in targetIndices)
        {
            var building =
                context.SpatialIndex.GetBuilding(index);

            // POP'un kendisini hariç tut.

            if (building.Id == candidate.Id &&
                building.YolId == candidate.YolId &&
                building.MahalleId == candidate.MahalleId)
            {
                continue;
            }

            if (building.geometry_utm is null ||
                building.geometry_utm.IsEmpty ||
                !building.gem15_dsm_p95.HasValue ||
                !double.IsFinite(building.gem15_dsm_p95.Value))
            {
                continue;
            }

            double targetX =
                building.geometry_utm.Coordinate.X;

            double targetY =
                building.geometry_utm.Coordinate.Y;

            int targetCellIndex =
                view.GetGlobalIndex(targetX, targetY);

            if (targetCellIndex < 0 ||
                targetCellIndex == popCellIndex)
            {
                continue;
            }

            double distance =
                LineSampler.CalculateDistance(
                    popX,
                    popY,
                    targetX,
                    targetY);

            if (distance <= 0 ||
                distance > context.AnalysisRadius)
            {
                continue;
            }

            eligibleTargetCount++;

            double difference =
                Math.Abs(distance - targetDistance);

            if (difference < bestDistanceDifference)
            {
                bestDistanceDifference = difference;
                selectedTarget = building;
            }
        }

        targetStopwatch.Stop();

        if (selectedTarget is null)
        {
            return NotFound("No suitable target found.");
        }

        // 6. LOS hesaplamasını gerçekleştir.

        var losStopwatch = Stopwatch.StartNew();

        LosResult result = LosAlgorithm.Calculate(
            candidate,
            selectedTarget,
            view,
            step);

        losStopwatch.Stop();
        totalStopwatch.Stop();

        // 7. Test sonucunu döndür.

        return Ok(new
        {
            MahalleId = mahalleId,

            AnalysisRadius = context.AnalysisRadius,

            RequestedTargetDistance = targetDistance,

            SamplingStep = step,

            Pop = new
            {
                candidate.Id,
                candidate.Name,
                candidate.PopRank,
                candidate.IlceAdi,
                candidate.MahalleAdi,
                candidate.YolAdi,

                X = popX,
                Y = popY,

                Longitude =
                    candidate.gem15_sample_geometry?.Coordinate.X,

                Latitude =
                    candidate.gem15_sample_geometry?.Coordinate.Y,

                Dsm = candidate.gem15_dsm,
                Dtm = candidate.gem15_dtm,
                DsmP95 = candidate.gem15_dsm_p95,
                BuildingHeight = candidate.gem15_ndsm_p95
            },

            Target = new
            {
                selectedTarget.Id,
                selectedTarget.Name,
                selectedTarget.IlceAdi,
                selectedTarget.MahalleAdi,
                selectedTarget.YolAdi,

                X = selectedTarget.geometry_utm!.Coordinate.X,
                Y = selectedTarget.geometry_utm.Coordinate.Y,

                Longitude =
                    selectedTarget.gem15_sample_geometry?.Coordinate.X,

                Latitude =
                    selectedTarget.gem15_sample_geometry?.Coordinate.Y,

                Dsm = selectedTarget.gem15_dsm,
                Dtm = selectedTarget.gem15_dtm,
                DsmP95 = selectedTarget.gem15_dsm_p95,
                BuildingHeight = selectedTarget.gem15_ndsm_p95
            },

            RasterView = new
            {
                view.Srid,
                view.Width,
                view.Height,
                view.PixelCount,
                view.CellSize,
                view.OriginX,
                view.OriginY
            },

            SpatialIndex = new
            {
                TotalBuildings = context.BuildingCount,
                RadiusQueryCount = targetIndices.Count,
                EligibleTargets = eligibleTargetCount
            },

            Los = new
            {
                Status = result.Status.ToString(),

                result.IsVisible,
                result.IsBlocked,
                result.IsUnknown,

                Distance = double.IsFinite(result.Distance)
                    ? (double?)result.Distance
                    : null,

                MinimumClearance =
                    double.IsFinite(result.MinimumClearance)
                        ? (double?)result.MinimumClearance
                        : null,

                result.SamplesChecked,

                MaximumPossibleSamples =
                    double.IsFinite(result.Distance) &&
                    result.Distance > 0
                        ? Math.Max(
                            0,
                            LineSampler.CalculateSegmentCount(
                                result.Distance,
                                step) - 1)
                        : 0
            },

            Performance = new
            {
                ContextBuildMs =
                    contextStopwatch.Elapsed.TotalMilliseconds,

                ViewCreationMs =
                    viewStopwatch.Elapsed.TotalMilliseconds,

                SpatialQueryMs =
                    spatialStopwatch.Elapsed.TotalMilliseconds,

                TargetSelectionMs =
                    targetStopwatch.Elapsed.TotalMilliseconds,

                LosCalculationMs =
                    losStopwatch.Elapsed.TotalMilliseconds,

                LosCalculationMicroseconds =
                    losStopwatch.Elapsed.TotalMilliseconds * 1000,

                TotalExecutionMs =
                    totalStopwatch.Elapsed.TotalMilliseconds
            }
        });
    }


    [HttpGet("validate-raster-grid-view")]
    public async Task<IActionResult> ValidateRasterGridView(
    Guid mahalleId,
    int limit = 100,
    double minimumSpacing = 100.0,
    double minimumHeight = 10.0)
    {
        if (mahalleId == Guid.Empty)
        {
            return BadRequest("Invalid mahalle ID.");
        }

        var totalStopwatch = Stopwatch.StartNew();

        var context = await _contextBuilder.BuildAsync(
            mahalleId,
            limit,
            minimumSpacing,
            minimumHeight);

        double contextBuildMs =
            totalStopwatch.Elapsed.TotalMilliseconds;

        var grid = context.RasterGrid;

        var random = new Random(42);

        const int samplesPerView = 1000;

        int createdViews = 0;
        int invalidCandidates = 0;
        int invalidBounds = 0;

        long totalSamples = 0;
        long matchedSamples = 0;
        long mismatchedSamples = 0;
        long noDataSamples = 0;

        int outsideTests = 0;
        int outsideTestsPassed = 0;

        double viewCreationMs = 0;

        var validationStopwatch = Stopwatch.StartNew();

        foreach (var candidate in context.Candidates)
        {
            var geometry = candidate.geometry_utm;

            if (geometry is null ||
                geometry.IsEmpty ||
                geometry.SRID != 32636)
            {
                invalidCandidates++;
                continue;
            }

            double x = geometry.Coordinate.X;
            double y = geometry.Coordinate.Y;

            if (!double.IsFinite(x) ||
                !double.IsFinite(y) ||
                !grid.Contains(x, y))
            {
                invalidCandidates++;
                continue;
            }

            // 1. Zero-Copy RasterGridView oluştur.

            long startTimestamp = Stopwatch.GetTimestamp();

            var view = new RasterGridView(
                grid,
                x,
                y,
                context.AnalysisRadius);

            viewCreationMs += Stopwatch
                .GetElapsedTime(startTimestamp)
                .TotalMilliseconds;

            createdViews++;

            // 2. View sınırlarını kontrol et.

            if (view.MinCol < 0 ||
                view.MaxCol >= grid.Width ||
                view.MinRow < 0 ||
                view.MaxRow >= grid.Height ||
                view.Width <= 0 ||
                view.Height <= 0)
            {
                invalidBounds++;
                continue;
            }

            // 3. View içerisindeki rastgele hücreleri test et.

            for (int i = 0; i < samplesPerView; i++)
            {
                int col = random.Next(
                    view.MinCol,
                    view.MaxCol + 1);

                int row = random.Next(
                    view.MinRow,
                    view.MaxRow + 1);

                // Hücrenin merkez koordinatları.

                double sampleX =
                    grid.OriginX +
                    (col + 0.5) * grid.CellSize;

                double sampleY =
                    grid.OriginY -
                    (row + 0.5) * grid.CellSize;

                int expectedIndex =
                    row * grid.Width + col;

                int actualIndex =
                    view.GetGlobalIndex(sampleX, sampleY);

                float expectedDsm =
                    grid.Dsm[expectedIndex];

                float expectedDsmP95 =
                    grid.DsmP95[expectedIndex];

                float expectedDtm =
                    grid.Dtm[expectedIndex];

                float actualDsm =
                    view.GetDsm(sampleX, sampleY);

                float actualDsmP95 =
                    view.GetDsmP95(sampleX, sampleY);

                float actualDtm =
                    view.GetDtm(sampleX, sampleY);

                totalSamples++;

                if (!float.IsFinite(expectedDsm) ||
                    !float.IsFinite(expectedDsmP95) ||
                    !float.IsFinite(expectedDtm))
                {
                    noDataSamples++;
                }

                bool matched =
                    expectedIndex == actualIndex &&
                    expectedDsm.Equals(actualDsm) &&
                    expectedDsmP95.Equals(actualDsmP95) &&
                    expectedDtm.Equals(actualDtm);

                if (matched)
                {
                    matchedSamples++;
                }
                else
                {
                    mismatchedSamples++;
                }
            }

            // 4. View dışındaki dört noktayı kontrol et.

            var outsidePoints = new (double X, double Y)[]
            {
            (view.OriginX - view.CellSize, y),

            (view.OriginX +
                (view.Width + 1) * view.CellSize, y),

            (x, view.OriginY + view.CellSize),

            (x, view.OriginY -
                (view.Height + 1) * view.CellSize)
            };

            foreach (var point in outsidePoints)
            {
                outsideTests++;

                if (!view.Contains(point.X, point.Y) &&
                    view.GetGlobalIndex(point.X, point.Y) == -1 &&
                    float.IsNaN(view.GetDsm(point.X, point.Y)) &&
                    float.IsNaN(view.GetDsmP95(point.X, point.Y)) &&
                    float.IsNaN(view.GetDtm(point.X, point.Y)))
                {
                    outsideTestsPassed++;
                }
            }
        }

        validationStopwatch.Stop();
        totalStopwatch.Stop();

        bool success =
            createdViews > 0 &&
            createdViews == context.CandidateCount &&
            invalidCandidates == 0 &&
            invalidBounds == 0 &&
            mismatchedSamples == 0 &&
            outsideTests == outsideTestsPassed;

        return Ok(new
        {
            Success = success,

            context.MahalleId,

            context.CandidateCount,

            CreatedViews = createdViews,

            InvalidCandidates = invalidCandidates,

            InvalidBounds = invalidBounds,

            SamplesPerView = samplesPerView,

            TotalSamples = totalSamples,

            MatchedSamples = matchedSamples,

            MismatchedSamples = mismatchedSamples,

            NoDataSamples = noDataSamples,

            MatchPercentage = totalSamples > 0
                ? matchedSamples * 100.0 / totalSamples
                : 0,

            OutsideTests = outsideTests,

            OutsideTestsPassed = outsideTestsPassed,

            RasterMemoryMiB =
                (long)grid.PixelCount * sizeof(float) * 3
                / (1024.0 * 1024.0),

            Performance = new
            {
                ContextBuildMs = contextBuildMs,

                ViewCreationMs = viewCreationMs,

                AverageViewCreationMicroseconds =
                    createdViews > 0
                        ? viewCreationMs * 1000 / createdViews
                        : 0,

                ValidationMs =
                    validationStopwatch.Elapsed.TotalMilliseconds,

                TotalExecutionMs =
                    totalStopwatch.Elapsed.TotalMilliseconds
            }
        });
    }



    [HttpGet("analysis-context")]
    public async Task<IActionResult> GetAnalysisContext(
    Guid mahalleId,
    int limit = 100,
    double minimumSpacing = 100.0,
    double minimumHeight = 10.0)
    {
        if (mahalleId == Guid.Empty)
        {
            return BadRequest("Invalid mahalle ID.");
        }

        if (limit <= 0 ||
            !double.IsFinite(minimumSpacing) ||
            minimumSpacing < 0 ||
            !double.IsFinite(minimumHeight) ||
            minimumHeight < 0)
        {
            return BadRequest("Invalid analysis parameters.");
        }

        var stopwatch = Stopwatch.StartNew();

        var context = await _contextBuilder.BuildAsync(
            mahalleId,
            limit,
            minimumSpacing,
            minimumHeight);

        stopwatch.Stop();

        var grid = context.RasterGrid;

        long rasterMemoryBytes =
            (long)grid.PixelCount * sizeof(float) * 3;

        return Ok(new
        {
            context.MahalleId,

            context.AnalysisRadius,

            CandidateCount = context.CandidateCount,

            BuildingCount = context.BuildingCount,

            Buffer = new
            {
                Srid = context.BufferGeometry.SRID,

                AreaKm2 =
                    context.BufferGeometry.Area / 1_000_000.0,

                MinX =
                    context.BufferGeometry.EnvelopeInternal.MinX,

                MinY =
                    context.BufferGeometry.EnvelopeInternal.MinY,

                MaxX =
                    context.BufferGeometry.EnvelopeInternal.MaxX,

                MaxY =
                    context.BufferGeometry.EnvelopeInternal.MaxY
            },

            RasterGrid = new
            {
                grid.Srid,
                grid.OriginX,
                grid.OriginY,
                grid.CellSize,
                grid.Width,
                grid.Height,
                grid.PixelCount,

                BandCount = 3,

                MemoryBytes = rasterMemoryBytes,

                MemoryMiB =
                    rasterMemoryBytes / (1024.0 * 1024.0)
            },

            SpatialIndex = new
            {
                Type = "STRtree<int>",

                BuildingCount = context.BuildingCount
            },

            ExecutionTimeMilliseconds =
                stopwatch.Elapsed.TotalMilliseconds,

            ExecutionTimeSeconds =
                stopwatch.Elapsed.TotalSeconds
        });
    }


    [HttpGet("mahalle-buffer")]
    public async Task<IActionResult> GetMahalleBuffer(
     [FromQuery] Guid mahalleId,
     [FromQuery] double bufferDistance = 3000)
    {
        if (!double.IsFinite(bufferDistance) ||
            bufferDistance <= 0)
        {
            return BadRequest("Geçersiz buffer mesafesi.");
        }

        var geometry = await _repository
            .GetMahalleBufferGeometryAsync(
                mahalleId,
                bufferDistance);

        if (geometry is null || geometry.IsEmpty)
        {
            return NotFound("Mahalle geometrisi bulunamadı.");
        }

        var writer = new WKBWriter(
            ByteOrder.LittleEndian,
            true
        );

        byte[] bytes = writer.Write(geometry);

        string hex = Convert.ToHexString(bytes);

        return Ok(hex);
    }

    [HttpGet("tallest-buildings")]
    public async Task<IActionResult> GetTallestBuildings(
       [FromQuery] Guid mahalleId,
       [FromQuery] int limit = 100,
       [FromQuery] double minimumSpacing = 100.0,
       [FromQuery] double minimumHeight = 10.0)
    {
        if (mahalleId == Guid.Empty)
            return BadRequest("Geçersiz mahalle ID.");

        if (limit <= 0)
            return BadRequest("Aday limiti sıfırdan büyük olmalıdır.");

        if (!double.IsFinite(minimumSpacing) || minimumSpacing <= 0)
            return BadRequest("Minimum mesafe geçerli ve pozitif olmalıdır.");

        if (!double.IsFinite(minimumHeight) || minimumHeight < 0)
            return BadRequest("Minimum yükseklik geçersiz.");

        var stopwatch = Stopwatch.StartNew();

        var buildings =
            await _repository.GetTallestBuildingsInMahalleAsync(
                mahalleId,
                limit,
                minimumSpacing,
                minimumHeight);

        stopwatch.Stop();

        return Ok(new
        {
            MahalleId = mahalleId,

            // ANALYSIS PARAMETERS

            CandidateLimit = Math.Max(300, limit),
            ResultLimit = limit,

            MinimumSpacing = minimumSpacing,
            MinimumHeight = minimumHeight,

            AnalysisRadius = 3000.0,

            Count = buildings.Count,

            ExecutionTimeMilliseconds =
                stopwatch.Elapsed.TotalMilliseconds,

            ExecutionTimeSeconds =
                stopwatch.Elapsed.TotalSeconds,

            Buildings = buildings.Select(b => new
            {
                // POP RANKING

                b.PopRank,

                // BUILDING IDENTIFICATION

                b.Id,
                b.YolId,
                b.MahalleId,
                b.Name,

                // ADDRESS INFORMATION

                b.IlceAdi,
                b.MahalleAdi,
                b.YolAdi,

                // METADATA

                b.Properties,
                b.RawGeometry,

                b.CreatedAt,
                b.UpdatedAt,

                // LEGACY ELEVATION DATA

                b.DsmYukseklik,
                b.DtmYukseklik,
                b.TahminiBinaYuksekligi,

                // GEM15 ELEVATION DATA

                b.gem15_dsm,
                b.gem15_dtm,

                b.gem15_dsm_p05,
                b.gem15_dsm_p50,
                b.gem15_dsm_p95,

                b.gem15_dsm_std,

                // GEM15 NORMALIZED ELEVATION

                b.gem15_ndsm,
                b.gem15_ndsm_p05,
                b.gem15_ndsm_p50,
                b.gem15_ndsm_p95,

                // GEM15 STATISTICS

                b.gem15_percentile_spread,
                b.gem15_upper_deviation,
                b.gem15_lower_deviation,

                // GEM15 SAMPLING

                b.gem15_offset_x,
                b.gem15_offset_y,

                b.gem15_center_ndsm_p95,
                b.gem15_height_gain,

                // ORIGINAL GEOMETRY - EPSG:4326

                OriginalSrid =
                    b.Geometry?.SRID,

                OriginalLongitude =
                    b.Geometry?.Coordinate?.X,

                OriginalLatitude =
                    b.Geometry?.Coordinate?.Y,

                // SAMPLE GEOMETRY - EPSG:4326

                SampleSrid =
                    b.gem15_sample_geometry?.SRID,

                SampleLongitude =
                    b.gem15_sample_geometry?.Coordinate?.X,

                SampleLatitude =
                    b.gem15_sample_geometry?.Coordinate?.Y,

                // UTM GEOMETRY - EPSG:32636

                Srid = b.geometry_utm?.SRID,

                X = b.geometry_utm?.Coordinate?.X,
                Y = b.geometry_utm?.Coordinate?.Y,
                Z = b.gem15_dsm_p95,

                // VIEWSHED ANALYSIS

                b.TotalBuildings,
                b.VisibleBuildings,
                b.InvisibleBuildings,
                b.UnknownBuildings,

                b.VisibilityRatio,
                b.VisibleAreaKm2,

                // LOS ANALYSIS

                b.LosAnalyzedBuildings,
                b.LosVisibleBuildings,
                b.LosBlockedBuildings,
                b.LosUnknownBuildings,

                b.LosVisibilityRatio,
                b.LosAnalysisTimeMs
            })
        });
    }
    [HttpPost("buildings-in-buffer")]
    public async Task<IActionResult> GetBuildingsInBuffer(
       [FromBody] string bufferGeometryHex)
    {
        var reader = new WKBReader();

        byte[] bytes = Convert.FromHexString(bufferGeometryHex);

        var bufferGeometry = reader.Read(bytes);

        if (bufferGeometry.IsEmpty ||
            bufferGeometry.SRID != 32636)
        {
            return BadRequest("Geçersiz buffer geometrisi.");
        }

        var stopwatch = Stopwatch.StartNew();

        var binalar = await _repository
            .GetBinalarInBufferAsync(bufferGeometry);

        stopwatch.Stop();

        return Ok(new
        {
            Count = binalar.Count,

            ExecutionTimeMilliseconds =
                stopwatch.Elapsed.TotalMilliseconds,

            ExecutionTimeSeconds =
                stopwatch.Elapsed.TotalSeconds
        });
    }
    [HttpPost("dsm-raster-tiles")]
    public async Task<IActionResult> GetDsmRasterTiles(
        [FromBody] string bufferGeometryHex)
    {
        var reader = new WKBReader();

        byte[] bytes =
            Convert.FromHexString(bufferGeometryHex);

        var bufferGeometry = reader.Read(bytes);

        if (bufferGeometry.IsEmpty ||
            bufferGeometry.SRID != 32636)
        {
            return BadRequest("Geçersiz buffer geometrisi.");
        }

        var stopwatch = Stopwatch.StartNew();

        var tiles = await _repository
            .GetDsmRasterTilesInBufferAsync(bufferGeometry);

        stopwatch.Stop();

        return Ok(new
        {
            Count = tiles.Count,

            ExecutionTimeMilliseconds =
                stopwatch.Elapsed.TotalMilliseconds,

            ExecutionTimeSeconds =
                stopwatch.Elapsed.TotalSeconds,

            TotalPixels = tiles.Sum(t =>
                (long)t.Width * t.Height),

            TotalRasterValues = tiles.Sum(t =>
                (long)t.DsmValues.Length +
                t.DsmP95Values.Length),

            MemorySizeMiB = tiles.Sum(t =>
                ((long)t.DsmValues.Length +
                 t.DsmP95Values.Length) * sizeof(float))
                 / 1048576.0,

            Tiles = tiles.Take(5).Select(t => new
            {
                t.Rid,
                t.OriginX,
                t.OriginY,
                t.Width,
                t.Height,

                DsmValuesCount =
                    t.DsmValues.Length,

                DsmP95ValuesCount =
                    t.DsmP95Values.Length,

                DsmNoDataCount =
                    t.DsmValues.Count(v => float.IsNaN(v)),

                DsmP95NoDataCount =
                    t.DsmP95Values.Count(v => float.IsNaN(v)),

                DsmSampleValues = t.DsmValues
                    .Where(v => float.IsFinite(v))
                    .Take(10),

                DsmP95SampleValues = t.DsmP95Values
                    .Where(v => float.IsFinite(v))
                    .Take(10)
            })
        });
    }
    [HttpPost("dtm-raster-tiles")]
    public async Task<IActionResult> GetDtmRasterTiles(
    [FromBody] string bufferGeometryHex)
    {
        var reader = new WKBReader();

        byte[] bytes =
            Convert.FromHexString(bufferGeometryHex);

        var bufferGeometry = reader.Read(bytes);

        if (bufferGeometry.IsEmpty ||
            bufferGeometry.SRID != 32636)
        {
            return BadRequest("Geçersiz buffer geometrisi.");
        }

        var stopwatch = Stopwatch.StartNew();

        var tiles = await _repository
            .GetDtmRasterTilesInBufferAsync(bufferGeometry);

        stopwatch.Stop();

        return Ok(new
        {
            Count = tiles.Count,

            ExecutionTimeMilliseconds =
                stopwatch.Elapsed.TotalMilliseconds,

            ExecutionTimeSeconds =
                stopwatch.Elapsed.TotalSeconds,

            TotalPixels = tiles.Sum(t =>
                (long)t.Width * t.Height),

            TotalRasterValues = tiles.Sum(t =>
                (long)t.DtmValues.Length),

            MemorySizeMiB = tiles.Sum(t =>
                (long)t.DtmValues.Length * sizeof(float))
                / 1048576.0,

            Tiles = tiles.Take(5).Select(t => new
            {
                t.Rid,
                t.OriginX,
                t.OriginY,
                t.Width,
                t.Height,

                DtmValuesCount =
                    t.DtmValues.Length,

                DtmNoDataCount =
                    t.DtmValues.Count(v => float.IsNaN(v)),

                DtmSampleValues = t.DtmValues
                    .Where(v => float.IsFinite(v))
                    .Take(10)
            })
        });
    }

    [HttpPost("raster-grid")]
    public async Task<IActionResult> GetRasterGrid(
    [FromBody] string bufferGeometryHex)
    {
        var reader = new WKBReader();

        byte[] bytes =
            Convert.FromHexString(bufferGeometryHex);

        var bufferGeometry = reader.Read(bytes);

        if (bufferGeometry.IsEmpty ||
            bufferGeometry.SRID != 32636)
        {
            return BadRequest("Geçersiz buffer geometrisi.");
        }

        // DSM ve DTM tile'larını yükle.

        var stopwatch = Stopwatch.StartNew();

        var dsmTiles = await _repository
            .GetDsmRasterTilesInBufferAsync(bufferGeometry);

        var dtmTiles = await _repository
            .GetDtmRasterTilesInBufferAsync(bufferGeometry);

        stopwatch.Stop();

        double loadingTime =
            stopwatch.Elapsed.TotalMilliseconds;

        // RasterGrid oluştur.

        stopwatch.Restart();

        var rasterGrid = _rasterGridBuilder.Build(
            dsmTiles,
            dtmTiles);

        stopwatch.Stop();

        double buildingTime =
            stopwatch.Elapsed.TotalMilliseconds;

        // NoData hücrelerini say.

        int dsmNoDataCount = 0;

        int dsmP95NoDataCount = 0;

        int dtmNoDataCount = 0;

        for (int i = 0; i < rasterGrid.PixelCount; i++)
        {
            if (float.IsNaN(rasterGrid.Dsm[i]))
            {
                dsmNoDataCount++;
            }

            if (float.IsNaN(rasterGrid.DsmP95[i]))
            {
                dsmP95NoDataCount++;
            }

            if (float.IsNaN(rasterGrid.Dtm[i]))
            {
                dtmNoDataCount++;
            }
        }

        return Ok(new
        {
            rasterGrid.Srid,
            rasterGrid.OriginX,
            rasterGrid.OriginY,
            rasterGrid.CellSize,
            rasterGrid.Width,
            rasterGrid.Height,
            rasterGrid.PixelCount,

            DsmTileCount = dsmTiles.Count,

            DtmTileCount = dtmTiles.Count,

            DsmValuesCount = rasterGrid.Dsm.Length,

            DsmP95ValuesCount = rasterGrid.DsmP95.Length,

            DtmValuesCount = rasterGrid.Dtm.Length,

            DsmNoDataCount = dsmNoDataCount,

            DsmP95NoDataCount = dsmP95NoDataCount,

            DtmNoDataCount = dtmNoDataCount,

            LoadingTimeMilliseconds = loadingTime,

            BuildingTimeMilliseconds = buildingTime,

            TotalTimeMilliseconds =
                loadingTime + buildingTime,

            MemorySizeMiB =
                (long)rasterGrid.PixelCount
                * 3 * sizeof(float) / 1048576.0
        });
    }


    [HttpPost("validate-raster-grid")]
    public async Task<IActionResult> ValidateRasterGrid(
    [FromBody] string bufferGeometryHex)
    {
        var reader = new WKBReader();

        var bufferGeometry = reader.Read(
            Convert.FromHexString(bufferGeometryHex));

        if (bufferGeometry.IsEmpty ||
            bufferGeometry.SRID != 32636)
        {
            return BadRequest("Geçersiz buffer geometrisi.");
        }

        var binalar = await _repository
            .GetBinalarInBufferAsync(bufferGeometry);

        var dsmTiles = await _repository
            .GetDsmRasterTilesInBufferAsync(bufferGeometry);

        var dtmTiles = await _repository
            .GetDtmRasterTilesInBufferAsync(bufferGeometry);

        var rasterGrid = _rasterGridBuilder.Build(
            dsmTiles,
            dtmTiles);

        const double tolerance = 0.0001;

        int matchedCount = 0;
        int mismatchedCount = 0;
        int noDataCount = 0;
        int outsideGridCount = 0;
        int invalidBuildingCount = 0;

        double maxDsmDifference = 0;
        double maxDsmP95Difference = 0;
        double maxDtmDifference = 0;

        var mismatches = new List<object>();

        var stopwatch = Stopwatch.StartNew();

        foreach (var bina in binalar)
        {
            var coordinate = bina.geometry_utm?.Coordinate;

            if (coordinate is null ||
                bina.gem15_dsm is not double dbDsm ||
                bina.gem15_dsm_p95 is not double dbDsmP95 ||
                bina.gem15_dtm is not double dbDtm ||
                !double.IsFinite(dbDsm) ||
                !double.IsFinite(dbDsmP95) ||
                !double.IsFinite(dbDtm))
            {
                invalidBuildingCount++;
                continue;
            }

            double x = coordinate.X;
            double y = coordinate.Y;

            int index = rasterGrid.GetIndex(x, y);

            if (index < 0)
            {
                outsideGridCount++;
                continue;
            }

            float ramDsm = rasterGrid.Dsm[index];

            float ramDsmP95 = rasterGrid.DsmP95[index];

            float ramDtm = rasterGrid.Dtm[index];

            if (!float.IsFinite(ramDsm) ||
                !float.IsFinite(ramDsmP95) ||
                !float.IsFinite(ramDtm))
            {
                noDataCount++;
                continue;
            }

            double dsmDifference = Math.Abs(
                dbDsm - ramDsm);

            double dsmP95Difference = Math.Abs(
                dbDsmP95 - ramDsmP95);

            double dtmDifference = Math.Abs(
                dbDtm - ramDtm);

            maxDsmDifference = Math.Max(
                maxDsmDifference, dsmDifference);

            maxDsmP95Difference = Math.Max(
                maxDsmP95Difference, dsmP95Difference);

            maxDtmDifference = Math.Max(
                maxDtmDifference, dtmDifference);

            if (dsmDifference <= tolerance &&
                dsmP95Difference <= tolerance &&
                dtmDifference <= tolerance)
            {
                matchedCount++;
            }
            else
            {
                mismatchedCount++;

                if (mismatches.Count < 10)
                {
                    mismatches.Add(new
                    {
                        bina.Id,
                        bina.Name,

                        X = x,
                        Y = y,
                        Index = index,

                        DatabaseDsm = dbDsm,
                        RamDsm = ramDsm,

                        DatabaseDsmP95 = dbDsmP95,
                        RamDsmP95 = ramDsmP95,

                        DatabaseDtm = dbDtm,
                        RamDtm = ramDtm,

                        DsmDifference = dsmDifference,
                        DsmP95Difference = dsmP95Difference,
                        DtmDifference = dtmDifference
                    });
                }
            }
        }

        stopwatch.Stop();

        return Ok(new
        {
            TotalBuildings = binalar.Count,

            MatchedCount = matchedCount,

            MismatchedCount = mismatchedCount,

            NoDataCount = noDataCount,

            OutsideGridCount = outsideGridCount,

            InvalidBuildingCount = invalidBuildingCount,

            MatchPercentage = binalar.Count == 0
                ? 0.0
                : matchedCount * 100.0 / binalar.Count,

            MaxDsmDifference = maxDsmDifference,

            MaxDsmP95Difference = maxDsmP95Difference,

            MaxDtmDifference = maxDtmDifference,

            Tolerance = tolerance,

            ExecutionTimeMilliseconds =
                stopwatch.Elapsed.TotalMilliseconds,

            MismatchSamples = mismatches
        });
    }
    [HttpPost("spatial-index")]
    public async Task<IActionResult> TestSpatialIndex(
    [FromBody] string bufferGeometryHex,
    [FromQuery] Guid mahalleId,
    [FromQuery] int limit = 100,
    [FromQuery] double radius = 3000)
    {
        if (limit <= 0 ||
            !double.IsFinite(radius) ||
            radius <= 0)
        {
            return BadRequest("Geçersiz sorgu parametreleri.");
        }

        var reader = new WKBReader();

        var bufferGeometry = reader.Read(
            Convert.FromHexString(bufferGeometryHex));

        if (bufferGeometry.IsEmpty ||
            bufferGeometry.SRID != 32636)
        {
            return BadRequest("Geçersiz buffer geometrisi.");
        }

        // 1. Bina veri havuzunu yükle.

        var stopwatch = Stopwatch.StartNew();

        var buildings = await _repository
            .GetBinalarInBufferAsync(bufferGeometry);

        stopwatch.Stop();

        double loadingTime =
            stopwatch.Elapsed.TotalMilliseconds;

        // 2. POP adaylarını getir.

        var popCandidates = await _repository
            .GetTallestBuildingsInMahalleAsync(
                mahalleId, limit);

        // 3. STRtree oluştur.

        stopwatch.Restart();

        var spatialIndex =
            new BuildingSpatialIndex(buildings);

        stopwatch.Stop();

        double indexBuildingTime =
            stopwatch.Elapsed.TotalMilliseconds;

        // 4. Her POP için STRtree sorgusu gerçekleştir.

        var results = new List<object>();

        double totalQueryTime = 0;

        long totalTargetCount = 0;

        int processedCandidateCount = 0;

        foreach (var candidate in popCandidates)
        {
            var coordinate =
                candidate.geometry_utm?.Coordinate;

            if (coordinate is null ||
                !double.IsFinite(coordinate.X) ||
                !double.IsFinite(coordinate.Y))
            {
                continue;
            }

            stopwatch.Restart();

            var targetIndices = spatialIndex.QueryRadius(
                coordinate.X,
                coordinate.Y,
                radius);

            // POP adayının kendisini sonuçlardan çıkar.

            targetIndices.RemoveAll(index =>
            {
                var building =
                    spatialIndex.GetBuilding(index);

                return building.Id == candidate.Id &&
                       building.YolId == candidate.YolId &&
                       building.MahalleId == candidate.MahalleId;
            });

            stopwatch.Stop();

            double queryTime =
                stopwatch.Elapsed.TotalMilliseconds;

            totalQueryTime += queryTime;

            totalTargetCount += targetIndices.Count;

            processedCandidateCount++;

            results.Add(new
            {
                candidate.Id,
                candidate.Name,

                X = coordinate.X,
                Y = coordinate.Y,

                BuildingHeight =
                    candidate.gem15_ndsm_p95,

                SurfaceElevation =
                    candidate.gem15_dsm_p95,

                TargetCount = targetIndices.Count,

                QueryTimeMilliseconds = queryTime
            });
        }

        return Ok(new
        {
            TotalBuildings = buildings.Count,

            IndexedBuildings = spatialIndex.Count,

            PopCandidateCount = popCandidates.Count,

            ProcessedCandidateCount =
                processedCandidateCount,

            Radius = radius,

            LoadingTimeMilliseconds = loadingTime,

            IndexBuildingTimeMilliseconds =
                indexBuildingTime,

            TotalQueryTimeMilliseconds =
                totalQueryTime,

            AverageQueryTimeMilliseconds =
                processedCandidateCount == 0
                    ? 0
                    : totalQueryTime / processedCandidateCount,

            TotalTargetCount = totalTargetCount,

            Candidates = results
        });
    }
}