
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using WispPlanner.Application.DTOs.Optimization;
using WispPlanner.Application.DTOs.Radio;
using WispPlanner.Application.Services;
using WispPlanner.Domain.Entities;

namespace WispPlanner.Application.Algorithms;
/// <summary>
/// Performs automated antenna selection and azimuth optimization
/// for a Point of Presence (POP) using antenna radiation patterns,
/// GEM-15 elevation data, three-dimensional distance calculations,
/// radio link budget analysis, and exhaustive search optimization.
/// </summary>
/// <remarks>
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Serves as the primary antenna optimization component within
/// the wireless network planning and POP site analysis pipeline.
///
/// Evaluates compatible antenna models and their possible
/// horizontal orientations to identify the configuration
/// capable of serving the largest number of potential
/// target building records under the specified radio link
/// budget assumptions.
///
/// Combines geographical information, elevation measurements,
/// antenna radiation characteristics, radio frequency parameters,
/// and mathematical optimization techniques.
///
/// Delegates antenna radiation pattern interpretation to
/// AntennaPatternEvaluator and radio link budget calculations
/// to RadioLinkBudgetCalculator.
///
/// Receives previously prepared geographical information
/// through PopOptimizationContextDto.
///
/// Does not directly execute database queries, retrieve
/// elevation raster tiles, or construct spatial indexes.
///
/// Maintains separation of concerns between geographical
/// data acquisition, antenna pattern evaluation, radio
/// propagation modeling, and optimization logic.
///
/// <para>
/// OPTIMIZATION PROBLEM DEFINITION
/// </para>
/// The antenna optimization problem consists of selecting
/// an antenna model and its horizontal orientation that
/// maximize the number of target buildings satisfying
/// the configured radio link requirements.
///
/// The optimization search space is defined by:
///
/// - Available antenna models.
/// - Valid antenna radiation patterns.
/// - Operating frequency.
/// - Configurable azimuth sampling interval.
/// - Target building population.
/// - Geographical building distribution.
/// - POP antenna elevation.
/// - Individual subscriber antenna elevations.
/// - Transmit power.
/// - Subscriber antenna gain.
/// - Receiver sensitivity.
/// - Required fade margin.
/// - Additional propagation losses.
/// - Optional maximum EIRP constraint.
///
/// The primary optimization objective is to maximize
/// the number of reachable target building records.
///
/// The secondary optimization objective is to maximize
/// the average link margin among reachable buildings.
///
/// This approach implements a hierarchical optimization
/// strategy rather than combining multiple objectives
/// into an arbitrary weighted scoring function.
///
/// <para>
/// INPUT VALIDATION
/// </para>
/// Validates the supplied optimization context,
/// antenna collection, and radio link profile.
///
/// Requires the azimuth sampling interval to be
/// between 1 and 360 degrees.
///
/// When a maximum EIRP value is supplied, it must
/// be represented by a finite numerical value.
///
/// Requires the measured POP structure height and
/// antenna mounting height to be available,
/// finite, and non-negative.
///
/// Rejects invalid calculated POP antenna heights
/// before beginning the optimization process.
///
/// Missing terrain or rooftop elevation measurements
/// do not necessarily prevent optimization because
/// horizontal distance can be used as a fallback.
///
/// <para>
/// POP ANTENNA HEIGHT MODEL
/// </para>
/// Calculates the total POP antenna height above
/// ground level using the measured structure height
/// and antenna mounting height.
///
/// Mathematical definition:
///
/// H_pop_agl = H_structure + H_mount.
///
/// Where:
///
/// H_structure represents the measured physical
/// height of the POP supporting structure.
///
/// H_mount represents the antenna mounting height
/// above the supporting structure.
///
/// H_pop_agl represents the total antenna height
/// above local ground level.
///
/// When a valid ground elevation is available,
/// calculates the absolute POP antenna elevation:
///
/// Z_pop = DTM_pop + H_structure + H_mount.
///
/// Equivalently:
///
/// Z_pop = DTM_pop + H_pop_agl.
///
/// The ground elevation is supplied through the
/// prepared optimization context.
///
/// In the GEM-15-based data acquisition pipeline,
/// this value represents the corresponding
/// Digital Terrain Model elevation.
///
/// The measured POP structure height is preserved
/// independently of raster-derived estimated
/// building heights.
///
/// This model prioritizes measured infrastructure
/// dimensions when determining the physical
/// elevation of the POP antenna.
///
/// <para>
/// INDIVIDUAL SUBSCRIBER ANTENNA HEIGHT MODEL
/// </para>
/// Models each target building using its own
/// estimated rooftop elevation rather than
/// assuming that all subscriber antennas have
/// the same height above ground as the POP antenna.
///
/// Uses the rooftop elevation supplied through
/// OptimizationBuildingDto.RoofElevationMeters.
///
/// In the GEM-15-based data acquisition pipeline,
/// rooftop elevation is derived from the DSM P95
/// absolute surface elevation attribute.
///
/// Applies a fixed subscriber antenna mounting
/// height of 2.0 meters above the estimated
/// rooftop surface.
///
/// Mathematical definition:
///
/// Z_subscriber_i = DSM_P95_i + H_cpe.
///
/// Where:
///
/// DSM_P95_i represents the estimated absolute
/// rooftop elevation of target building i.
///
/// H_cpe represents the subscriber antenna
/// mounting height above the rooftop.
///
/// H_cpe = 2.0 meters.
///
/// Equivalently, when terrain and normalized
/// surface height values refer to the same cell:
///
/// DSM_P95_i = DTM_i + nDSM_P95_i.
///
/// Therefore:
///
/// Z_subscriber_i = DTM_i + nDSM_P95_i + H_cpe.
///
/// The implementation uses the supplied absolute
/// rooftop elevation directly rather than
/// recalculating it from DTM and nDSM values.
///
/// This approach preserves individual elevation
/// differences between target buildings.
///
/// Subscriber antennas are not assumed to have
/// identical absolute elevations or identical
/// heights above local ground level.
///
/// The 2.0-meter mounting height is a fixed
/// modeling assumption rather than an individually
/// measured installation height.
///
/// <para>
/// GEM-15 ELEVATION DATA INTEGRATION
/// </para>
/// Uses elevation attributes supplied by the
/// geographical data preparation pipeline.
///
/// GEM-15 provides elevation data with a native
/// spatial resolution of 15 meters.
///
/// The Digital Terrain Model represents estimated
/// bare-earth terrain elevation.
///
/// The Digital Surface Model represents surface
/// elevation, including terrain and above-ground
/// features such as buildings and vegetation.
///
/// DSM P95 represents the ninety-fifth percentile
/// surface elevation within the corresponding
/// raster measurement model.
///
/// Normalized DSM P95 is defined as:
///
/// nDSM_P95 = DSM_P95 - DTM.
///
/// The optimization process distinguishes between
/// absolute elevation and height above ground.
///
/// Absolute elevations are required to calculate
/// vertical differences between transmitting
/// and receiving antenna positions.
///
/// The POP antenna elevation uses terrain elevation
/// and measured infrastructure dimensions.
///
/// Subscriber antenna elevations use estimated
/// rooftop elevations and the fixed mounting height.
///
/// GEM-15-derived rooftop elevations are estimates
/// and must not be interpreted as exact field
/// measurements of individual building rooftops.
///
/// <para>
/// THREE-DIMENSIONAL DISTANCE CALCULATION
/// </para>
/// Calculates the spatial separation between
/// the POP antenna and each subscriber antenna
/// using horizontal distance and vertical
/// elevation difference.
///
/// Horizontal distance is supplied by the
/// geographical optimization context.
///
/// Let:
///
/// D_horizontal_i represent the horizontal
/// geographical distance between the POP
/// and target building i.
///
/// Z_pop represent the absolute POP antenna
/// elevation.
///
/// Z_subscriber_i represent the absolute
/// subscriber antenna elevation.
///
/// The vertical elevation difference is:
///
/// DeltaZ_i = Z_subscriber_i - Z_pop.
///
/// The three-dimensional distance is:
///
/// D_3D_i = sqrt(D_horizontal_i^2 + DeltaZ_i^2).
///
/// This calculation applies the Pythagorean
/// relationship between horizontal separation
/// and vertical elevation difference.
///
/// A positive vertical difference indicates
/// that the subscriber antenna is located
/// above the POP antenna elevation.
///
/// A negative vertical difference indicates
/// that the subscriber antenna is located
/// below the POP antenna elevation.
///
/// Squaring the elevation difference ensures
/// that both conditions contribute positively
/// to the calculated spatial distance.
///
/// The resulting distance is expressed in meters
/// and is supplied to the radio link budget
/// calculation component.
///
/// This represents a local three-dimensional
/// distance approximation rather than a complete
/// Earth-centered geodetic distance model.
///
/// <para>
/// MISSING ELEVATION DATA AND DISTANCE FALLBACK
/// </para>
/// Initializes the effective distance of each
/// target building using its supplied horizontal
/// geographical distance.
///
/// Replaces the horizontal distance with a
/// calculated three-dimensional distance only
/// when both antenna elevations are available
/// and the calculated distance is finite.
///
/// Missing POP terrain elevation prevents
/// calculation of the absolute POP antenna
/// elevation.
///
/// Missing subscriber rooftop elevation prevents
/// calculation of the corresponding absolute
/// subscriber antenna elevation.
///
/// In either case, the algorithm retains the
/// original horizontal distance for link
/// budget evaluation.
///
/// This fallback allows antenna optimization
/// to continue when elevation information
/// is incomplete.
///
/// However, horizontal distance does not
/// account for vertical antenna separation
/// and may underestimate the corresponding
/// three-dimensional link distance.
///
/// Consequently, fallback-based link budget
/// results may be more optimistic than results
/// obtained using complete elevation data.
///
/// The presence of subscriber DTM information
/// is counted independently for diagnostics.
///
/// Subscriber DTM availability is not itself
/// a prerequisite for three-dimensional
/// distance calculation when an absolute
/// rooftop elevation is already available.
///
/// <para>
/// DISTANCE PRECOMPUTATION
/// </para>
/// Calculates the effective link distance
/// of every target building before evaluating
/// individual antenna models and azimuths.
///
/// Materializes the precomputed building-distance
/// associations into an in-memory array.
///
/// Each array element contains:
///
/// - A reference to the original building record.
/// - The effective three-dimensional or
///   fallback horizontal distance.
///
/// The distance between a fixed POP antenna
/// and a target subscriber antenna does not
/// change when the transmitting antenna model
/// or horizontal orientation changes under
/// the implemented height assumptions.
///
/// Consequently, distance calculations are
/// performed once and reused throughout
/// the optimization search.
///
/// Avoids repeatedly performing elevation
/// validation, vertical difference calculations,
/// multiplication, addition, and square-root
/// operations inside the antenna-azimuth
/// evaluation loops.
///
/// Let:
///
/// A represent the number of compatible antennas.
///
/// K represent the number of evaluated azimuths
/// per antenna.
///
/// B represent the number of target buildings.
///
/// Without distance precomputation, the same
/// distance calculation could be repeated
/// approximately A * K * B times.
///
/// With distance precomputation, effective
/// building distances are calculated in
/// O(B) time before the optimization loops.
///
/// The precomputed distance array requires
/// O(B) additional storage.
///
/// This approach trades a linear amount of
/// application memory for the elimination
/// of redundant mathematical operations.
///
/// Distance precomputation reduces the constant
/// computational cost of the exhaustive search
/// without changing its overall asymptotic
/// evaluation complexity.
///
/// <para>
/// IN-MEMORY DATA REUSE
/// </para>
/// Operates on building records and antenna
/// pattern information already materialized
/// in application memory (RAM).
///
/// Reuses the same target building population
/// and precomputed distance array for every
/// compatible antenna model and evaluated
/// azimuth orientation.
///
/// Does not retrieve target building records
/// independently for each antenna or azimuth.
///
/// Does not perform database round trips
/// during individual radio link evaluations.
///
/// The precomputed distance array retains
/// references to existing building records
/// rather than constructing independent
/// copies of the complete building dataset.
///
/// Antenna-specific radiation samples are
/// parsed before evaluating the corresponding
/// antenna's possible orientations.
///
/// This architecture separates data acquisition
/// from the computationally intensive
/// optimization workload.
///
/// Unlike the POP discovery LOS pipeline,
/// this optimizer does not directly access
/// RasterGrid, RasterGridView, or STRtree.
///
/// Instead, it operates on the geographical
/// and elevation attributes supplied by
/// the prepared optimization context.
///
/// <para>
/// ANTENNA PATTERN QUALITY FILTERING
/// </para>
/// Evaluates only antenna patterns satisfying
/// explicit angular data quality requirements.
///
/// Requires the following quality status:
///
/// EXPLICIT_ANGLE_DATA.
///
/// Requires one of the following angle
/// mapping representations:
///
/// - EXPLICIT_CSV_ANGLES.
/// - MSI_EXPLICIT_ANGLES.
///
/// Requires exactly 360 declared radiation
/// pattern samples.
///
/// These restrictions exclude antenna patterns
/// whose angular interpretation cannot be
/// established through the accepted metadata.
///
/// Prevents optimization from intentionally
/// relying on unsupported or ambiguous
/// angle mapping representations.
///
/// Pattern sample parsing is delegated to
/// AntennaPatternEvaluator.
///
/// The metadata checks do not independently
/// prove that every radiation sample is
/// physically accurate or correctly calibrated.
///
/// <para>
/// ANTENNA TECHNICAL SPECIFICATION VALIDATION
/// </para>
/// Reads antenna technical specifications
/// from the associated JSON document.
///
/// Requires the following specification fields:
///
/// - Frequency Start (MHz).
/// - Frequency End (MHz).
/// - Nominal Gain (dBi).
/// - Beamwidth (Degrees).
///
/// Supports numerical JSON values and
/// numerical values represented as strings.
///
/// String-based numerical values are parsed
/// using invariant culture to avoid dependence
/// on regional decimal separator conventions.
///
/// Rejects missing, unsupported, or non-finite
/// numerical specification values.
///
/// Requires the minimum supported frequency
/// to be greater than zero.
///
/// Requires the maximum supported frequency
/// to be greater than or equal to the
/// minimum supported frequency.
///
/// The requested operating frequency must
/// fall within the antenna's declared
/// frequency interval, including its boundaries.
///
/// Requires the declared beamwidth to be
/// greater than zero and no greater than
/// 360 degrees.
///
/// Antennas that do not satisfy these
/// requirements are excluded from the
/// optimization search space.
///
/// Nominal gain and beamwidth are retained
/// as descriptive antenna result attributes.
///
/// Individual link evaluations use directional
/// radiation pattern values rather than
/// applying the nominal gain uniformly
/// in every geographical direction.
///
/// <para>
/// ANTENNA RADIATION PATTERN EVALUATION
/// </para>
/// Uses the antenna's horizontal radiation
/// pattern to determine directional gain
/// toward individual target buildings.
///
/// Antenna radiation samples are parsed once
/// per compatible antenna before evaluating
/// its possible azimuth orientations.
///
/// For each antenna orientation, the gain
/// toward a target building is obtained
/// through AntennaPatternEvaluator.
///
/// The evaluator receives:
///
/// - Parsed antenna radiation samples.
/// - Candidate antenna azimuth orientation.
/// - Geographical azimuth toward the target.
///
/// Conceptually, the relative angular position
/// of a target is determined by the difference
/// between its geographical azimuth and the
/// antenna orientation.
///
/// RelativeAngle = TargetAzimuth - AntennaAzimuth.
///
/// Angular normalization and radiation pattern
/// sample interpretation are delegated to
/// AntennaPatternEvaluator.
///
/// The directional gain can vary between
/// target buildings even when the same
/// antenna model and transmit power are used.
///
/// This allows the optimization process to
/// account for non-uniform horizontal
/// antenna radiation characteristics.
///
/// The implementation assumes that evaluated
/// radiation pattern values represent
/// absolute directional gain in dBi.
///
/// Relative attenuation values would require
/// appropriate conversion before being
/// interpreted as absolute antenna gain.
///
/// The optimizer does not independently
/// convert relative attenuation measurements
/// into absolute gain values.
///
/// <para>
/// EXHAUSTIVE SEARCH OPTIMIZATION
/// </para>
/// Implements a deterministic exhaustive
/// search strategy over compatible antenna
/// models and discrete azimuth orientations.
///
/// Also referred to as brute-force search,
/// exhaustive search systematically evaluates
/// every configuration within the defined
/// discrete search space.
///
/// Candidate antenna orientations begin
/// at zero degrees and increase according
/// to the configured azimuth interval.
///
/// The orientation search excludes 360
/// degrees because it represents the
/// same circular direction as zero degrees.
///
/// Mathematical representation:
///
/// Theta_k = k * AzimuthStep.
///
/// Where:
///
/// k is a non-negative integer and
/// Theta_k remains below 360 degrees.
///
/// With the default one-degree interval,
/// the algorithm evaluates 360 possible
/// horizontal orientations per compatible
/// antenna model.
///
/// Example search resolutions:
///
/// - 1 degree: 360 orientations.
/// - 2 degrees: 180 orientations.
/// - 5 degrees: 72 orientations.
/// - 10 degrees: 36 orientations.
/// - 15 degrees: 24 orientations.
/// - 30 degrees: 12 orientations.
/// - 90 degrees: 4 orientations.
/// - 360 degrees: 1 orientation.
///
/// For a positive integer azimuth interval S:
///
/// K = ceil(360 / S).
///
/// Where K represents the number of
/// evaluated azimuth orientations.
///
/// Each orientation is evaluated against
/// the complete supplied target building
/// population.
///
/// Unlike heuristic optimization methods,
/// exhaustive search does not randomly
/// select orientations or terminate after
/// finding an approximately suitable
/// antenna configuration.
///
/// The algorithm does not use genetic
/// algorithms, simulated annealing,
/// particle swarm optimization, gradient
/// descent, or stochastic search.
///
/// It evaluates the complete discrete
/// configuration space defined by the
/// compatible antenna collection and
/// configured azimuth interval.
///
/// <para>
/// AZIMUTH RESOLUTION AND SEARCH ACCURACY
/// </para>
/// The azimuth sampling interval determines
/// the angular resolution of the optimization
/// search space.
///
/// Smaller intervals evaluate more candidate
/// orientations and provide finer angular
/// search resolution.
///
/// Larger intervals reduce the number of
/// evaluated configurations and therefore
/// reduce computational workload.
///
/// A one-degree search interval identifies
/// the best evaluated integer-degree
/// orientation under the implemented
/// optimization criteria.
///
/// However, it does not guarantee that the
/// selected orientation is the mathematically
/// optimal orientation over a continuous
/// angular domain.
///
/// An optimal orientation may exist between
/// two evaluated discrete azimuth values.
///
/// Exhaustive search guarantees selection
/// according to the implemented comparison
/// criteria within the evaluated discrete
/// search space, assuming valid and
/// deterministic numerical evaluations.
///
/// <para>
/// RADIO LINK BUDGET EVALUATION
/// </para>
/// Delegates individual radio link budget
/// calculations to RadioLinkBudgetCalculator.
///
/// Supplies the effective link distance,
/// evaluated directional antenna gain,
/// and configured RadioLinkProfile.
///
/// The radio link budget model accounts for:
///
/// - Transmitter power in dBm.
/// - Directional transmitting antenna gain in dBi.
/// - Subscriber antenna gain in dBi.
/// - Operating frequency.
/// - Effective link distance.
/// - Free-space path loss.
/// - Additional configured losses.
/// - Receiver sensitivity.
/// - Required fade margin.
///
/// The free-space path loss model can be
/// expressed as:
///
/// FSPL_dB = 32.44
///         + 20 * log10(Frequency_MHz)
///         + 20 * log10(Distance_km).
///
/// Received power is conceptually calculated as:
///
/// P_rx = P_tx + G_tx + G_rx
///        - FSPL - L_additional.
///
/// Where:
///
/// P_rx represents estimated received
/// signal power in dBm.
///
/// P_tx represents transmitter power in dBm.
///
/// G_tx represents directional transmitting
/// antenna gain in dBi.
///
/// G_rx represents subscriber antenna
/// gain in dBi.
///
/// FSPL represents free-space path loss
/// in decibels.
///
/// L_additional represents additional
/// configured losses in decibels.
///
/// Link margin is calculated relative to
/// the configured receiver sensitivity:
///
/// LinkMargin = P_rx - ReceiverSensitivity.
///
/// A link satisfies the configured link
/// budget requirement when its calculated
/// margin is at least the required
/// fade margin.
///
/// The actual mathematical link budget
/// implementation and numerical validation
/// remain the responsibility of
/// RadioLinkBudgetCalculator.
///
/// <para>
/// EFFECTIVE ISOTROPIC RADIATED POWER
/// </para>
/// Supports an optional maximum Effective
/// Isotropic Radiated Power (EIRP) constraint.
///
/// Calculates directional EIRP using:
///
/// EIRP = TransmitPower + DirectionalGain.
///
/// Where transmitter power is expressed
/// in dBm and directional gain in dBi.
///
/// When a maximum EIRP value is supplied,
/// target evaluations whose directional
/// EIRP exceeds the configured limit
/// are excluded from the reachable
/// building population.
///
/// Mathematical constraint:
///
/// EIRP_directional must not exceed
/// MaximumEirpDbm.
///
/// This implementation applies the constraint
/// to individual target directions.
///
/// It does not automatically reduce
/// transmitter power when the limit
/// is exceeded.
///
/// It also does not reject the complete
/// antenna orientation solely because
/// an individual target direction
/// exceeds the configured threshold.
///
/// This directional constraint is not
/// equivalent to validating the maximum
/// radiated power across the complete
/// antenna radiation pattern.
///
/// Regulatory compliance may require
/// additional evaluation of peak antenna
/// gain, feeder losses, frequency-specific
/// restrictions, and applicable regulations.
///
/// <para>
/// TARGET BUILDING REACHABILITY
/// </para>
/// Evaluates every target building for
/// each compatible antenna and candidate
/// azimuth orientation.
///
/// A target building contributes to the
/// reachable building count only when
/// its evaluation satisfies the optional
/// directional EIRP constraint and the
/// configured radio link budget criteria.
///
/// Buildings that fail either condition
/// are excluded from the corresponding
/// reachable building statistics.
///
/// Conceptually, the reachability function
/// can be expressed as:
///
/// Reachable(a, theta, b) = 1
///
/// when the target satisfies the configured
/// radio link requirements.
///
/// Otherwise:
///
/// Reachable(a, theta, b) = 0.
///
/// Where:
///
/// a represents an antenna model.
///
/// theta represents an evaluated
/// antenna azimuth orientation.
///
/// b represents an individual
/// target building record.
///
/// The total reachable building count
/// for a configuration is the sum of
/// its individual reachability values.
///
/// Reachability in this context refers
/// specifically to the implemented
/// radio link budget threshold model.
///
/// It does not independently establish
/// geometric line-of-sight visibility
/// or unobstructed wireless connectivity.
///
/// <para>
/// OPTIMIZATION OBJECTIVE FUNCTION
/// </para>
/// Defines the primary objective as
/// maximizing the total number of
/// reachable target building records.
///
/// Let R(a, theta) represent the
/// reachable building count for antenna
/// a at orientation theta.
///
/// The primary objective is:
///
/// Maximize R(a, theta).
///
/// When two configurations produce
/// identical reachable building counts,
/// the algorithm compares their average
/// link margins.
///
/// Let M(a, theta) represent the average
/// link margin of reachable buildings
/// for the corresponding configuration.
///
/// The secondary objective is:
///
/// Maximize M(a, theta).
///
/// The implemented comparison therefore
/// follows a lexicographic ordering:
///
/// 1. Maximize reachable building count.
///
/// 2. Among configurations with equal
///    reachable building counts, maximize
///    average link margin.
///
/// This hierarchical comparison ensures
/// that a configuration serving more
/// buildings is preferred even if another
/// configuration has a higher average
/// link margin over a smaller population.
///
/// Average received power and minimum
/// link margin are recorded as descriptive
/// performance metrics.
///
/// They are not independent optimization
/// objectives or additional tie-breaking
/// criteria in the current implementation.
///
/// <para>
/// BEST AZIMUTH SELECTION
/// </para>
/// Maintains the best evaluated orientation
/// independently for each compatible antenna.
///
/// During the exhaustive azimuth scan,
/// compares the current orientation with
/// the best previously evaluated orientation.
///
/// Replaces the stored best configuration
/// when the current orientation provides:
///
/// - A greater reachable building count.
///
/// Or:
///
/// - An equal reachable building count
///   and a greater average link margin.
///
/// When both comparison criteria are
/// identical, the previously selected
/// orientation is preserved.
///
/// Because orientations are evaluated
/// in ascending order, exact ties retain
/// the earliest evaluated azimuth.
///
/// The initial best reachable count
/// is set to negative one, ensuring
/// that the first evaluated orientation
/// establishes an initial result even
/// when no target building is reachable.
///
/// Stores only the best configuration
/// for each antenna rather than retaining
/// every evaluated orientation.
///
/// <para>
/// RADIO PERFORMANCE STATISTICS
/// </para>
/// Aggregates radio link performance
/// measurements for reachable buildings
/// within each evaluated configuration.
///
/// Maintains:
///
/// - Reachable building count.
/// - Sum of received signal powers.
/// - Sum of link margins.
/// - Minimum observed link margin.
///
/// Average received power is calculated as:
///
/// AveragePower = SumReceivedPower
///                / ReachableBuildingCount.
///
/// Average link margin is calculated as:
///
/// AverageMargin = SumLinkMargin
///                 / ReachableBuildingCount.
///
/// Minimum link margin represents the
/// smallest calculated margin among
/// reachable target buildings.
///
/// Statistics are accumulated incrementally
/// during target evaluation.
///
/// This avoids retaining a complete
/// collection of individual radio link
/// results for each evaluated orientation.
///
/// When no buildings satisfy the configured
/// link budget requirements, average
/// received power, average link margin,
/// and minimum link margin are represented
/// as null in the stored antenna result.
///
/// Negative infinity is used internally
/// as a comparison sentinel when an
/// average link margin is unavailable.
///
/// The average received power is an
/// arithmetic mean of dBm values.
///
/// It is not equivalent to averaging
/// linear received power measurements
/// in milliwatts and converting the
/// result back into dBm.
///
/// <para>
/// COVERAGE PERCENTAGE CALCULATION
/// </para>
/// Calculates the percentage of the
/// supplied target building population
/// satisfying the link budget requirements
/// at the selected antenna orientation.
///
/// Mathematical definition:
///
/// CoveragePercentage =
///     100 * ReachableBuildingCount
///         / TotalBuildingCount.
///
/// Returns zero coverage when the
/// supplied total building count is zero.
///
/// Coverage percentage describes the
/// proportion of evaluated target
/// building records satisfying the
/// implemented reachability model.
///
/// It does not represent the percentage
/// of geographical land area covered
/// by the antenna radiation pattern.
///
/// It also does not represent guaranteed
/// subscriber acquisition, household
/// coverage, or available network capacity.
///
/// <para>
/// ANTENNA RESULT CONSTRUCTION
/// </para>
/// Produces one AntennaOptimizationResultDto
/// for each antenna that satisfies the
/// pattern metadata and technical
/// specification requirements.
///
/// Each result preserves:
///
/// - Antenna pattern SHA-256 identifier.
/// - Manufacturer.
/// - Model name.
/// - Polarization.
/// - Nominal antenna gain.
/// - Declared beamwidth.
/// - Best evaluated azimuth.
/// - Reachable building count.
/// - Coverage percentage.
/// - Average received power.
/// - Average link margin.
/// - Minimum link margin.
///
/// Antennas with zero reachable buildings
/// may still produce optimization results
/// when their pattern metadata and
/// technical specifications are valid.
///
/// This preserves the distinction between
/// an incompatible antenna and a compatible
/// antenna that fails to reach the
/// supplied target population.
///
/// <para>
/// FINAL ANTENNA RANKING
/// </para>
/// Orders the optimized antenna results
/// after completing the orientation
/// search for all compatible models.
///
/// Applies the following ranking criteria:
///
/// 1. Reachable building count in
///    descending order.
///
/// 2. Average link margin in
///    descending order.
///
/// The first result represents the
/// highest-ranked evaluated antenna
/// configuration according to the
/// implemented optimization objective.
///
/// The final ranking preserves the best
/// evaluated orientation of each
/// compatible antenna model.
///
/// Nominal gain, manufacturer, polarization,
/// beamwidth, average received power,
/// and minimum link margin are not
/// additional sorting criteria.
///
/// This allows antenna models to be
/// compared using their calculated
/// performance over the supplied
/// geographical target population
/// rather than nominal gain alone.
///
/// <para>
/// OPTIMIZATION SEARCH SPACE
/// </para>
/// Evaluates the antenna collection
/// supplied by the calling component.
///
/// Excludes antenna models that fail
/// the required metadata or technical
/// specification validation.
///
/// The selected best antenna is therefore
/// optimal only within the compatible
/// antenna population and discrete
/// azimuth search space evaluated by
/// the algorithm.
///
/// Does not guarantee global optimality
/// across every commercially available
/// antenna model or continuous antenna
/// orientation.
///
/// Does not independently optimize
/// transmitter power, operating frequency,
/// subscriber antenna gain, antenna
/// mounting height, or electrical tilt.
///
/// These parameters remain fixed during
/// the corresponding optimization run.
///
/// <para>
/// SEQUENTIAL COMPUTATIONAL EXECUTION
/// </para>
/// Executes antenna evaluation, azimuth
/// enumeration, and target building
/// link calculations sequentially.
///
/// The computational structure consists
/// of three nested evaluation levels:
///
/// 1. Compatible antenna models.
///
/// 2. Candidate azimuth orientations.
///
/// 3. Target building records.
///
/// Individual antenna and azimuth
/// evaluations are conceptually independent
/// under fixed geographical and radio
/// link parameters.
///
/// This independence provides potential
/// opportunities for future parallel
/// execution strategies.
///
/// However, the current implementation
/// does not use Parallel.For, Parallel.ForEach,
/// explicit worker threads, GPU computing,
/// or distributed processing.
///
/// Does not claim parallel execution
/// or thread-local aggregation as
/// implemented optimization features.
///
/// <para>
/// TIME COMPLEXITY
/// </para>
/// Let:
///
/// A_total represent the number of
/// supplied antenna records.
///
/// A represent the number of compatible
/// antenna records passing validation.
///
/// B represent the number of target
/// building records.
///
/// S represent the configured azimuth
/// sampling interval in degrees.
///
/// K represent the number of evaluated
/// orientations per compatible antenna.
///
/// K = ceil(360 / S).
///
/// Let E represent the computational
/// cost of evaluating one directional
/// antenna pattern value.
///
/// Let L represent the computational
/// cost of one radio link budget
/// calculation.
///
/// Distance precomputation requires:
///
/// O(B) time.
///
/// Antenna metadata and technical
/// specification validation require
/// processing the supplied antenna
/// collection.
///
/// For bounded specification sizes,
/// the validation workload is:
///
/// O(A_total).
///
/// The exhaustive optimization workload
/// consists of A * K * B potential
/// target evaluations.
///
/// The corresponding computational
/// complexity is:
///
/// O(A * K * B * (E + L)).
///
/// Assuming constant-time directional
/// gain evaluation and constant-time
/// link budget calculations:
///
/// O(A * K * B).
///
/// With a one-degree azimuth interval:
///
/// K = 360.
///
/// Therefore, the number of potential
/// target evaluations is:
///
/// A * 360 * B.
///
/// Antenna radiation sample parsing
/// introduces an additional cost for
/// each compatible antenna.
///
/// With the required fixed sample count
/// of 360, this parsing cost is bounded
/// with respect to the target population.
///
/// Final antenna result sorting requires:
///
/// O(A log A) time.
///
/// Under the stated bounded-input and
/// constant-time evaluation assumptions,
/// the combined time complexity is:
///
/// O(B + A_total + A * K * B + A log A).
///
/// The dominant computational cost is
/// normally the exhaustive antenna,
/// azimuth, and target evaluation loop.
///
/// Optional EIRP filtering can prevent
/// some radio link budget calculations
/// but does not eliminate the need
/// to examine the corresponding
/// target directions.
///
/// <para>
/// SPACE COMPLEXITY
/// </para>
/// Let B represent the number of
/// target building records.
///
/// Let A represent the number of
/// compatible antenna models.
///
/// Let P represent the number of
/// parsed radiation pattern samples
/// for an individual antenna.
///
/// The precomputed building-distance
/// array requires:
///
/// O(B) additional storage.
///
/// The antenna optimization result
/// collection requires:
///
/// O(A) storage.
///
/// Parsed radiation pattern samples
/// require storage dependent on the
/// evaluator's internal representation.
///
/// For a linear sample representation,
/// this storage requirement is:
///
/// O(P).
///
/// The required declared radiation
/// sample count is fixed at 360.
///
/// Individual orientation evaluations
/// maintain a fixed number of counters,
/// sums, and comparison values.
///
/// The optimizer does not retain all
/// antenna-azimuth-building combinations.
///
/// It also does not construct a complete
/// matrix containing every calculated
/// directional gain or radio link result.
///
/// Consequently, the optimization does
/// not require O(A * K * B) persistent
/// result storage.
///
/// Under bounded metadata and linear
/// pattern representation assumptions,
/// the principal additional storage
/// requirement is approximately:
///
/// O(B + A + P).
///
/// With a fixed radiation sample count,
/// this simplifies to:
///
/// O(B + A).
///
/// These estimates exclude the original
/// input collections, variable-length
/// antenna metadata, JSON document
/// storage, temporary allocations,
/// sorting implementation details,
/// and runtime-managed memory overhead.
///
/// <para>
/// PERFORMANCE ENGINEERING
/// </para>
/// Uses several implementation strategies
/// to reduce redundant computational work:
///
/// - Precomputes effective link distances.
/// - Reuses target building records.
/// - Parses radiation samples once
///   per compatible antenna.
/// - Filters incompatible antennas
///   before exhaustive evaluation.
/// - Applies optional EIRP filtering
///   before radio link budget calculation.
/// - Accumulates numerical statistics
///   without retaining individual links.
/// - Retains only the best orientation
///   for each antenna.
/// - Sorts antenna results only after
///   the exhaustive search completes.
///
/// These strategies reduce repeated
/// calculations and unnecessary
/// memory allocations.
///
/// The algorithm prioritizes exhaustive
/// evaluation of the defined search
/// space while avoiding storage of
/// intermediate configurations that
/// are not required by the final result.
///
/// Actual execution time depends on
/// antenna count, azimuth resolution,
/// target building count, directional
/// pattern evaluation cost, radio
/// link calculation cost, and available
/// hardware resources.
///
/// <para>
/// EXECUTION TIME MEASUREMENT
/// </para>
/// Uses System.Diagnostics.Stopwatch
/// to measure elapsed processing time.
///
/// The measured scope includes height
/// preparation, distance precomputation,
/// antenna validation, exhaustive
/// orientation evaluation, result
/// construction, and final sorting.
///
/// The stopwatch is stopped before
/// writing the final diagnostic summary.
///
/// The current implementation does not
/// expose the measured elapsed duration
/// through AutomaticAntennaOptimizationDto
/// or print the stopwatch duration
/// in the final diagnostic output.
///
/// Database retrieval and optimization
/// context preparation occur outside
/// the measured optimization operation.
///
/// <para>
/// DIAGNOSTIC LOGGING
/// </para>
/// Produces console diagnostics describing
/// the selected POP and the highest-ranked
/// antenna optimization result.
///
/// Diagnostic information includes:
///
/// - POP identification by name.
/// - POP ground elevation.
/// - Measured supporting structure height.
/// - POP antenna mounting height.
/// - Total POP antenna height above ground.
/// - Absolute POP antenna elevation.
/// - Subscriber antenna mounting height.
/// - Number of buildings with valid DTM.
/// - Number of buildings evaluated using
///   three-dimensional distances.
/// - Highest-ranked antenna manufacturer.
/// - Highest-ranked antenna model.
/// - Nominal antenna gain.
/// - Declared beamwidth.
/// - Selected azimuth orientation.
/// - Reachable building count.
/// - Coverage percentage.
///
/// Uses invariant culture when formatting
/// numerical diagnostic values.
///
/// Missing or non-finite nullable values
/// are represented using the text NULL.
///
/// Avoids printing every individual
/// antenna, azimuth, or target building
/// evaluation to the console.
///
/// Emits a diagnostic warning when
/// the recalculated POP antenna height
/// differs from the height supplied
/// by the optimization context beyond
/// the configured numerical tolerance.
///
/// Emits a warning when the absolute
/// POP antenna elevation is unavailable
/// and horizontal distances are used.
///
/// The height consistency warning does
/// not modify the supplied context or
/// interrupt the optimization process.
///
/// <para>
/// OPTIMIZATION RESULT REPRESENTATION
/// </para>
/// Returns AutomaticAntennaOptimizationDto
/// containing the completed optimization
/// results and relevant analysis metadata.
///
/// The returned result includes:
///
/// - POP candidate identifier.
/// - Total target building count.
/// - Geographical search radius.
/// - Operating frequency.
/// - Number of evaluated compatible antennas.
/// - Ordered antenna optimization results.
///
/// The evaluated antenna count represents
/// the number of antenna results produced
/// after compatibility filtering.
///
/// It does not represent the number
/// of antenna-azimuth combinations
/// or individual radio link evaluations.
///
/// When no compatible antenna is found,
/// returns an empty ordered antenna
/// result collection.
///
/// <para>
/// NUMERICAL AND MODELING ASSUMPTIONS
/// </para>
/// Assumes that geographical distances
/// and antenna elevations are expressed
/// in meters.
///
/// Assumes that supplied absolute POP
/// and subscriber elevations use a
/// consistent vertical reference system.
///
/// Assumes that antenna radiation pattern
/// values represent absolute directional
/// gain in dBi.
///
/// Uses a common configured subscriber
/// antenna gain for the evaluated
/// target building population.
///
/// Uses a fixed subscriber antenna
/// mounting height of 2.0 meters
/// above each estimated rooftop.
///
/// Uses a local three-dimensional
/// distance approximation.
///
/// Uses the radio link budget model
/// implemented by RadioLinkBudgetCalculator.
///
/// These assumptions define the
/// mathematical scope of the optimization
/// and must be considered when interpreting
/// its resulting antenna recommendations.
///
/// <para>
/// RADIO PROPAGATION LIMITATIONS
/// </para>
/// The optimization evaluates directional
/// antenna gain and radio link budget
/// feasibility under the configured
/// propagation assumptions.
///
/// Does not independently perform:
///
/// - Geometric line-of-sight analysis.
/// - Raster-based obstacle detection.
/// - Fresnel zone clearance analysis.
/// - Terrain diffraction modeling.
/// - Building penetration loss modeling.
/// - Vegetation attenuation modeling.
/// - Atmospheric refraction modeling.
/// - Earth curvature correction.
/// - Multipath propagation modeling.
/// - Interference analysis.
/// - Vertical antenna pattern evaluation.
/// - Electrical or mechanical tilt optimization.
/// - Polarization mismatch loss calculation.
/// - Rain attenuation modeling.
/// - Network capacity allocation.
/// - Subscriber traffic demand estimation.
///
/// Three-dimensional distance calculation
/// accounts for vertical antenna separation
/// but does not establish that the
/// corresponding propagation path
/// is unobstructed.
///
/// Horizontal radiation pattern evaluation
/// does not account for changes in
/// directional gain caused by the
/// vertical elevation angle toward
/// the subscriber antenna.
///
/// Free-space path loss represents an
/// idealized propagation model and
/// may underestimate losses in obstructed
/// or complex real-world environments.
///
/// Additional configured losses can
/// represent simplified engineering
/// allowances but do not replace
/// detailed propagation modeling.
///
/// <para>
/// DISTINCTION FROM POP DISCOVERY
/// </para>
/// The antenna optimization pipeline
/// is distinct from the GEM-15-based
/// POP discovery LOS pipeline.
///
/// POP discovery evaluates geometrical
/// visibility between candidate locations
/// and surrounding target buildings.
///
/// Antenna optimization evaluates
/// compatible antenna radiation patterns,
/// directional gain, link distances,
/// and radio link budget thresholds
/// for a previously selected POP.
///
/// The current antenna optimizer does
/// not directly execute LosAlgorithm
/// or require that every evaluated
/// target building has a visible
/// LOS classification.
///
/// Consequently, the number of reachable
/// buildings reported by antenna
/// optimization may differ from the
/// number of visible buildings reported
/// by POP discovery.
///
/// These results represent different
/// engineering evaluation criteria
/// and must not be interpreted as
/// interchangeable measurements.
///
/// <para>
/// OVERALL DESIGN OBJECTIVE
/// </para>
/// Provides a deterministic, mathematically
/// defined antenna selection and horizontal
/// orientation optimization mechanism
/// for wireless network planning.
///
/// Combines individual GEM-15 rooftop
/// elevations, measured POP infrastructure
/// dimensions, three-dimensional link
/// distances, distance precomputation,
/// antenna radiation pattern evaluation,
/// radio link budget calculations,
/// optional directional EIRP constraints,
/// and exhaustive discrete search.
///
/// Maximizes the number of target building
/// records satisfying the configured
/// radio link requirements while using
/// average link margin as a secondary
/// optimization criterion.
///
/// Reduces redundant computational work
/// through in-memory data reuse,
/// precomputed distances, selective
/// antenna filtering, incremental
/// statistics aggregation, and retention
/// of only the best orientation
/// for each compatible antenna.
///
/// Provides reproducible antenna rankings
/// for equivalent valid inputs without
/// introducing stochastic optimization
/// decisions.
///
/// The resulting antenna recommendations
/// support engineering decision-making
/// but require additional visibility,
/// propagation, regulatory, infrastructure,
/// and field assessments before
/// physical wireless network deployment.
/// </remarks>
public sealed class AutomaticAntennaOptimizer
{
    private readonly AntennaPatternEvaluator _patternEvaluator;
    private readonly RadioLinkBudgetCalculator _linkCalculator;

    public AutomaticAntennaOptimizer(
        AntennaPatternEvaluator patternEvaluator,
        RadioLinkBudgetCalculator linkCalculator)
    {
        _patternEvaluator = patternEvaluator;
        _linkCalculator = linkCalculator;
    }

    public AutomaticAntennaOptimizationDto Optimize(
        PopOptimizationContextDto context,
        IReadOnlyList<AntennaPattern> antennas,
        RadioLinkProfile profile,
        int azimuthStepDegrees = 1,
        double? maxEirpDbm = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(antennas);
        ArgumentNullException.ThrowIfNull(profile);

        if (azimuthStepDegrees < 1 ||
            azimuthStepDegrees > 360)
        {
            throw new ArgumentOutOfRangeException(
                nameof(azimuthStepDegrees));
        }

        if (maxEirpDbm.HasValue &&
            !double.IsFinite(maxEirpDbm.Value))
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxEirpDbm));
        }

        var stopwatch = Stopwatch.StartNew();

        void Log(string message)
        {
            Console.WriteLine($"[POP-OPT] {message}");
        }

        static string Format(double value)
        {
            return value.ToString(
                "F4",
                CultureInfo.InvariantCulture);
        }

        static string FormatNullable(double? value)
        {
            return value.HasValue &&
                   double.IsFinite(value.Value)
                ? Format(value.Value)
                : "NULL";
        }

        // ================================================
        // 1. POP YUKSEKLIK VERILERINI DOGRULA
        // ================================================

        double? buildingHeight =
            context.Pop.MeasuredBuildingHeightMeters;

        double? antennaMountHeight =
            context.Pop.AntennaHeightMeters;

        if (!buildingHeight.HasValue ||
            !double.IsFinite(buildingHeight.Value) ||
            buildingHeight.Value < 0)
        {
            throw new InvalidOperationException(
                "POP yapı yüksekliği eksik veya geçersiz.");
        }

        if (!antennaMountHeight.HasValue ||
            !double.IsFinite(antennaMountHeight.Value) ||
            antennaMountHeight.Value < 0)
        {
            throw new InvalidOperationException(
                "POP anten yüksekliği eksik veya geçersiz.");
        }

        // POP anteninin zeminden toplam yüksekliği:
        // olculen_yapi_yuksekligi + anten_yuksekligi

        double popAntennaHeightAgl =
            buildingHeight.Value +
            antennaMountHeight.Value;

        if (!double.IsFinite(popAntennaHeightAgl))
        {
            throw new InvalidOperationException(
                "Hesaplanan POP anten yüksekliği geçersiz.");
        }

        // Mevcut model:
        // Müşteri anten yüksekliği de POP toplam
        // anten yüksekliğine eşit kabul ediliyor.

        // Müşteri anteninin çatıdan montaj yüksekliği.
        const double subscriberAntennaMountHeight = 2.0;

        double? popGroundElevation =
            context.Pop.GroundElevationMeters;

        double? popAntennaElevationAmsl = null;

        if (popGroundElevation is double ground &&
            double.IsFinite(ground))
        {
            double calculatedAmsl =
                ground + popAntennaHeightAgl;

            if (double.IsFinite(calculatedAmsl))
            {
                popAntennaElevationAmsl =
                    calculatedAmsl;
            }
        }

        // ================================================
        // 2. BINA MESAFELERINI ONCEDEN HESAPLA
        // ================================================

        int buildingsWithDtm = 0;
        int buildingsWithRoofElevation = 0;
        int buildingsUsing3D = 0;

        var buildingDistances = context.Buildings
            .Select(building =>
            {
                double distance3D =
                    building.DistanceMeters;

                if (building.GroundElevationMeters
                        is double buildingGround &&
                    double.IsFinite(buildingGround))
                {
                    buildingsWithDtm++;
                }

                double? subscriberAntennaAmsl = null;

                // Her binanın kendi GEM-15 çatı kotunu kullan.
                if (building.RoofElevationMeters
                        is double roofElevation &&
                    double.IsFinite(roofElevation))
                {
                    buildingsWithRoofElevation++;

                    subscriberAntennaAmsl =
                        roofElevation +
                        subscriberAntennaMountHeight;
                }

                // Her iki antenin mutlak kotu mevcutsa
                // gerçek 3B mesafeyi hesapla.
                if (popAntennaElevationAmsl
                        is double popAmsl &&
                    subscriberAntennaAmsl
                        is double subscriberAmsl)
                {
                    double elevationDifference =
                        subscriberAmsl - popAmsl;

                    double horizontalDistance =
                        building.DistanceMeters;

                    double calculatedDistance = Math.Sqrt(
                        horizontalDistance *
                        horizontalDistance +
                        elevationDifference *
                        elevationDifference
                    );

                    if (double.IsFinite(calculatedDistance))
                    {
                        distance3D = calculatedDistance;
                        buildingsUsing3D++;
                    }
                }

                return new
                {
                    Building = building,
                    Distance3D = distance3D
                };
            })
            .ToArray();

        // ================================================
        // 3. ANTEN OPTIMIZASYONU
        // ================================================

        var results =
            new List<AntennaOptimizationResultDto>();

        foreach (var antenna in antennas)
        {
            // Yalnızca doğrulanabilir açı eşlemeli
            // anten paternleri değerlendirilir.

            if (antenna.QualityStatus !=
                    "EXPLICIT_ANGLE_DATA" ||
                (
                    antenna.AngleMapping !=
                        "EXPLICIT_CSV_ANGLES" &&
                    antenna.AngleMapping !=
                        "MSI_EXPLICIT_ANGLES"
                ) ||
                antenna.SampleCount != 360)
            {
                continue;
            }

            if (!TryReadSpecs(
                    antenna,
                    profile.FrequencyMHz,
                    out double nominalGain,
                    out double beamwidth))
            {
                continue;
            }

            var samples =
                _patternEvaluator.ParseSamples(
                    antenna.Samples);

            int bestCount = -1;
            double bestAzimuth = 0;

            double? bestAveragePower = null;
            double? bestAverageMargin = null;
            double? bestMinimumMargin = null;

            // 360 derecelik azimut taraması.

            for (int azimuth = 0;
                 azimuth < 360;
                 azimuth += azimuthStepDegrees)
            {
                int reachableCount = 0;

                double powerSum = 0;
                double marginSum = 0;

                double minimumMargin =
                    double.PositiveInfinity;

                foreach (var item in buildingDistances)
                {
                    var building = item.Building;

                    // Gerçek yatay anten paterni.
                    // Patern değerlerinin mutlak dBi
                    // olduğu varsayımı korunuyor.

                    double directionalGain =
                        _patternEvaluator
                            .EvaluateAzimuthValue(
                                samples,
                                azimuth,
                                building.AzimuthDegrees);

                    // İsteğe bağlı EIRP kontrolü.

                    if (maxEirpDbm.HasValue)
                    {
                        double eirp =
                            profile.TransmitPowerDbm +
                            directionalGain;

                        if (eirp > maxEirpDbm.Value)
                        {
                            continue;
                        }
                    }

                    // DTM mevcutsa 3B mesafe,
                    // değilse yatay mesafe kullanılır.

                    var link =
                        _linkCalculator.Calculate(
                            item.Distance3D,
                            directionalGain,
                            profile);

                    if (!link.IsLinkViable)
                    {
                        continue;
                    }

                    reachableCount++;

                    powerSum +=
                        link.ReceivedPowerDbm;

                    marginSum +=
                        link.LinkMarginDb;

                    minimumMargin = Math.Min(
                        minimumMargin,
                        link.LinkMarginDb);
                }

                // Öncelik erişilebilir bina sayısı.
                // Eşitlikte ortalama link margin.

                double averageMargin =
                    reachableCount > 0
                        ? marginSum / reachableCount
                        : double.NegativeInfinity;

                double currentBestAverageMargin =
                    bestAverageMargin ??
                    double.NegativeInfinity;

                bool isBetter =
                    reachableCount > bestCount ||
                    (
                        reachableCount == bestCount &&
                        averageMargin >
                        currentBestAverageMargin
                    );

                if (!isBetter)
                {
                    continue;
                }

                bestCount = reachableCount;
                bestAzimuth = azimuth;

                bestAveragePower =
                    reachableCount > 0
                        ? powerSum / reachableCount
                        : null;

                bestAverageMargin =
                    reachableCount > 0
                        ? averageMargin
                        : null;

                bestMinimumMargin =
                    reachableCount > 0
                        ? minimumMargin
                        : null;
            }

            double coverage =
                context.BuildingCount > 0
                    ? 100.0 * bestCount /
                      context.BuildingCount
                    : 0;

            // Her antenin sonucu saklanır.
            // Ancak burada konsola yazılmaz.

            results.Add(
                new AntennaOptimizationResultDto(
                    PatternSha256:
                        antenna.PatternSha256,
                    Manufacturer:
                        antenna.Manufacturer,
                    ModelName:
                        antenna.ModelName,
                    Polarization:
                        antenna.Polarization,
                    NominalGainDbi:
                        nominalGain,
                    BeamwidthDegrees:
                        beamwidth,
                    BestAzimuthDegrees:
                        bestAzimuth,
                    ReachableBuildingCount:
                        bestCount,
                    CoveragePercentage:
                        coverage,
                    AverageReceivedPowerDbm:
                        bestAveragePower,
                    AverageLinkMarginDb:
                        bestAverageMargin,
                    MinimumLinkMarginDb:
                        bestMinimumMargin
                ));
        }

        // ================================================
        // 4. ANTENLERI SIRALA
        // ================================================

        var ordered = results
            .OrderByDescending(
                x => x.ReachableBuildingCount)
            .ThenByDescending(
                x => x.AverageLinkMarginDb)
            .ToList();

        var bestAntenna =
            ordered.FirstOrDefault();

        stopwatch.Stop();

        // ================================================
        // 5. YALNIZCA SECILEN POP'UN OZETINI YAZ
        // ================================================

        Log("OTOMATIK ANTEN OPTIMIZASYONU BASLADI");
        Log("");

        Log($"POP adi: {context.Pop.Name}");

        Log(
            $"POP DTM zemin kotu: " +
            $"{FormatNullable(popGroundElevation)} m");

        Log(
            $"POP yapi yuksekligi: " +
            $"{Format(buildingHeight.Value)} m");

        Log(
            $"POP anten montaj yuksekligi: " +
            $"{Format(antennaMountHeight.Value)} m");

        Log(
            $"POP toplam anten yuksekligi (AGL): " +
            $"{Format(popAntennaHeightAgl)} m");

        Log(
            $"POP anten kotu (AMSL): " +
            $"{FormatNullable(popAntennaElevationAmsl)} m");

        Log(
      $"Musteri anten montaj yuksekligi: " +
      $"{Format(subscriberAntennaMountHeight)} m");

        Log("");

        Log(
            $"DTM bulunan bina: " +
            $"{buildingsWithDtm}");

        Log(
            $"3B mesafe kullanilan bina: " +
            $"{buildingsUsing3D}");

        Log("");

        if (bestAntenna is not null)
        {
            Log(
                $"ANTEN: " +
                $"{bestAntenna.Manufacturer} " +
                $"{bestAntenna.ModelName}");

            Log(
                $"Nominal kazanc: " +
                $"{Format(bestAntenna.NominalGainDbi)} dBi");

            Log(
                $"Huzme genisligi: " +
                $"{Format(bestAntenna.BeamwidthDegrees)} derece");

            Log("");

            Log(
                $"AZIMUT=" +
                $"{Format(bestAntenna.BestAzimuthDegrees)} " +
                $"ERISILEBILIR_BINA=" +
                $"{bestAntenna.ReachableBuildingCount}");

            Log(
                $"En iyi azimut: " +
                $"{Format(bestAntenna.BestAzimuthDegrees)} derece");

            Log(
                $"Kapsama: " +
                $"{Format(bestAntenna.CoveragePercentage)} %");
        }
        else
        {
            Log(
                "Uygun anten bulunamadi.");
        }

        // POP yüksekliği ile context yüksekliği
        // arasında tutarsızlık varsa bildir.

        if (!double.IsFinite(
                context.PopAntennaHeightAglMeters) ||
            Math.Abs(
                context.PopAntennaHeightAglMeters -
                popAntennaHeightAgl) > 0.000001)
        {
            Log(
                "UYARI: POP yuksekligi ile " +
                "context yuksekligi uyusmuyor.");
        }

        if (!popAntennaElevationAmsl.HasValue)
        {
            Log(
                "UYARI: POP DTM eksik. " +
                "Yatay mesafe kullanildi.");
        }

        Log("");

        // ================================================
        // 6. API SONUCUNU DONDUR
        // ================================================

        return new AutomaticAntennaOptimizationDto(
            PopCandidateId:
                context.Pop.Id,
            TotalBuildingCount:
                context.BuildingCount,
            SearchRadiusMeters:
                context.SearchRadiusMeters,
            FrequencyMHz:
                profile.FrequencyMHz,
            EvaluatedAntennaCount:
                ordered.Count,
            Antennas:
                ordered
        );
    }

    private static bool TryReadSpecs(
        AntennaPattern antenna,
        double frequencyMHz,
        out double gain,
        out double beamwidth)
    {
        gain = 0;
        beamwidth = 0;

        JsonElement specs =
            antenna.TechnicalSpecs.RootElement;

        if (specs.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        if (!ReadDouble(
                specs,
                "Frequency Start (MHz)",
                out double start))
        {
            return false;
        }

        if (!ReadDouble(
                specs,
                "Frequency End (MHz)",
                out double end))
        {
            return false;
        }

        if (!ReadDouble(
                specs,
                "Nominal Gain (dBi)",
                out gain))
        {
            return false;
        }

        if (!ReadDouble(
                specs,
                "Beamwidth (Degrees)",
                out beamwidth))
        {
            return false;
        }

        return start > 0 &&
               end >= start &&
               frequencyMHz >= start &&
               frequencyMHz <= end &&
               beamwidth > 0 &&
               beamwidth <= 360;
    }

    private static bool ReadDouble(
        JsonElement json,
        string key,
        out double value)
    {
        value = 0;

        if (!json.TryGetProperty(
                key,
                out var item))
        {
            return false;
        }

        bool parsed = item.ValueKind switch
        {
            JsonValueKind.Number =>
                item.TryGetDouble(out value),

            JsonValueKind.String =>
                double.TryParse(
                    item.GetString(),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value),

            _ => false
        };

        return parsed &&
               double.IsFinite(value);
    }
}
