namespace WispPlanner.Application.Algorithms.Los
{
    /// <summary>
    /// Defines the execution strategies available for line-of-sight
    /// analysis across POP candidates and target buildings.
    /// </summary>
    /// <remarks>
    /// <para>
    /// SEQUENTIAL EXECUTION
    /// </para>
    /// Evaluates POP candidates and their associated target
    /// buildings sequentially without explicit parallel processing.
    ///
    /// Provides a baseline execution strategy for correctness
    /// verification, performance benchmarking, and comparison
    /// with parallel execution models.
    ///
    /// <para>
    /// TARGET-LEVEL PARALLELISM
    /// </para>
    /// Processes POP candidates individually while distributing
    /// their target building visibility calculations across
    /// multiple parallel workers.
    ///
    /// Each worker evaluates independent source-to-target
    /// line-of-sight calculations using the same candidate-specific
    /// raster view and shared in-memory elevation data.
    ///
    /// This strategy is suitable for analysis regions containing
    /// large numbers of target buildings per POP candidate.
    ///
    /// <para>
    /// POP-LEVEL PARALLELISM
    /// </para>
    /// Distributes independent POP candidate analyses across
    /// multiple parallel workers.
    ///
    /// Each candidate performs its own target building selection,
    /// raster view construction, and sequential LOS evaluation.
    ///
    /// This strategy allows multiple candidate locations to be
    /// analyzed concurrently without introducing nested
    /// target-level parallelism.
    ///
    /// <para>
    /// SHARED MEMORY ARCHITECTURE
    /// </para>
    /// All execution strategies reuse the same underlying
    /// PopAnalysisContext, RasterGrid, building collection,
    /// and STRtree-based spatial index.
    ///
    /// Parallel execution does not require duplicating the
    /// complete geographical dataset for each worker.
    ///
    /// <para>
    /// EXECUTION STRATEGY CONSIDERATIONS
    /// </para>
    /// The optimal execution strategy depends on candidate count,
    /// target building density, processor characteristics,
    /// memory bandwidth, workload distribution, and parallel
    /// scheduling overhead.
    ///
    /// Parallel execution does not change the mathematical
    /// visibility model or the underlying elevation dataset.
    ///
    /// Execution modes are intended to produce equivalent
    /// visibility classifications for identical valid inputs,
    /// while execution durations may differ.
    ///
    /// This enumeration defines execution strategies only.
    /// Actual scheduling and synchronization are implemented
    /// by the corresponding analysis algorithms.
    /// </remarks>
    public enum LosExecutionMode : byte
    {
        Sequential = 0,

        TargetLevelParallel = 1,

        PopLevelParallel = 2
    }
}