using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using WispPlanner.Application.DTOs.PopDiscovery;
using WispPlanner.Application.Interfaces;
using WispPlanner.Infrastructure.Persistence;
using Npgsql;
using NpgsqlTypes;
using NetTopologySuite.IO;
namespace WispPlanner.Infrastructure.Repositories;
/// <summary>
/// Provides specialized geospatial data access and database-side
/// spatial processing capabilities for automated Point of Presence
/// (POP) discovery, terrain analysis, building visibility evaluation,
/// and shared in-memory geospatial analysis within WispPlanner.
/// </summary>
/// <remarks>
/// <para>
/// ARCHITECTURAL RESPONSIBILITIES
/// </para>
/// Implements the IPopDiscoveryRepository abstraction and serves
/// as the primary data access component connecting PostgreSQL,
/// PostGIS, GEM-15 elevation datasets, database-side GDAL viewshed
/// processing, and application-side line-of-sight algorithms.
///
/// Combines Entity Framework Core and direct Npgsql data access
/// to support relational queries, spatial geometry operations,
/// statistical aggregation, and specialized raster data retrieval.
///
/// Uses asynchronous database operations to avoid blocking the
/// calling thread during database communication.
///
/// Establishes the data acquisition boundary between persistent
/// geospatial datasets and computational analysis components
/// operating within the Application layer.
///
/// Maintains separation of concerns between database access,
/// database-side spatial processing, in-memory data structure
/// construction, mathematical modeling, parallel computation,
/// and application-level candidate optimization.
///
/// <para>
/// COORDINATE REFERENCE SYSTEMS AND SPATIAL CONSISTENCY
/// </para>
/// Supports two coordinate reference systems throughout the
/// geospatial data retrieval and analysis pipeline:
///
/// - EPSG:4326 (WGS 84):
///   Geographic coordinates expressed as longitude and latitude
///   in decimal degrees.
///
/// - EPSG:32636 (WGS 84 / UTM Zone 36N):
///   Projected coordinates expressed in meters.
///
/// Geographic coordinates preserve original building locations
/// and administrative boundaries, while projected coordinates
/// provide a metric spatial representation suitable for distance
/// calculations, geographical buffering, spatial indexing,
/// raster cell indexing, and line-of-sight analysis.
///
/// Uses PostGIS ST_Transform to maintain coordinate reference
/// system consistency between vector geometries and raster datasets.
///
/// Projected coordinates allow downstream analysis components
/// to perform metric spatial calculations without repeatedly
/// transforming geographic coordinates during LOS execution.
///
/// Preserves original building geometries independently of
/// GEM-15-adjusted raster sampling locations.
///
/// <para>
/// NEIGHBORHOOD GEOMETRY AND SPATIAL BUFFER CONSTRUCTION
/// </para>
/// Retrieves the geographical boundary of a selected neighborhood
/// and constructs a surrounding analysis region using PostGIS.
///
/// Applies ST_MakeValid to repair invalid input geometries before
/// performing coordinate transformations and spatial buffering.
///
/// Transforms neighborhood geometries into EPSG:32636 before
/// applying ST_Buffer, ensuring that buffer distances are
/// interpreted in meters rather than angular degrees.
///
/// The repository method uses a default buffer distance of
/// 3000 meters, which can be overridden by the calling component.
///
/// Extending the analysis region beyond administrative boundaries
/// allows surrounding buildings and terrain features to participate
/// in visibility analysis regardless of their neighborhood
/// membership.
///
/// This approach prevents administrative boundaries from
/// artificially restricting the geographical analysis region.
///
/// The resulting buffer geometry defines the common geographical
/// data acquisition region used to retrieve building records
/// and elevation raster tiles for an analysis run.
///
/// <para>
/// AUTOMATED POP CANDIDATE RETRIEVAL
/// </para>
/// Delegates database-side candidate selection and preliminary
/// viewshed processing to the PostgreSQL function:
///
/// terrain.find_best_pop_candidates.
///
/// Supports configurable candidate selection parameters:
///
/// - Neighborhood identifier.
/// - Maximum number of returned POP candidates.
/// - Preliminary candidate pool size.
/// - Minimum spatial separation between candidates.
/// - Minimum estimated building height.
///
/// The preliminary candidate pool size is determined using
/// Math.Max(300, limit), providing a candidate pool limit
/// of at least 300 records to the database function.
///
/// Candidate selection uses previously prepared GEM-15 elevation
/// attributes to identify potential infrastructure locations.
///
/// The minimum spatial separation parameter supports geographical
/// diversity by limiting the selection of closely positioned
/// candidate locations.
///
/// Retrieves candidate identification, administrative address
/// information, original geometries, source metadata,
/// GEM-15 elevation attributes, raster sampling information,
/// and database-generated visibility results.
///
/// Uses the composite building identifier consisting of
/// building ID, road ID, and neighborhood ID when joining
/// candidate results with persistent building records.
///
/// Composite-key matching preserves the identity of building
/// address records within their associated administrative
/// and road relationships.
///
/// Preserves the database-generated candidate ranking through
/// explicit ordering by the returned POP rank.
///
/// The repository retrieves the initial candidate population
/// and its preliminary visibility metrics but does not determine
/// the final application-side LOS optimization ranking.
///
/// <para>
/// DATABASE-SIDE GDAL VIEWSHED INTEGRATION
/// </para>
/// Retrieves preliminary geographical visibility results
/// generated by the database-side POP discovery function.
///
/// Returned viewshed metrics include:
///
/// - Total number of evaluated building records.
/// - Number of visible buildings.
/// - Number of invisible buildings.
/// - Number of buildings with unknown visibility.
/// - Visibility ratio.
/// - Visible geographical area in square kilometers.
/// - Database-generated candidate rank.
///
/// These results provide an initial spatial assessment of
/// candidate locations before application-side LOS evaluation.
///
/// GDAL viewshed results are maintained independently of
/// C# line-of-sight results, allowing the application to
/// compare the outputs of two distinct visibility analysis
/// approaches.
///
/// Differences between these approaches may result from
/// raster traversal methods, sampling strategies, numerical
/// assumptions, and missing elevation data handling.
///
/// Application-side LOS fields are initially returned as
/// explicitly typed SQL NULL values because their results
/// have not yet been calculated at the repository stage.
///
/// Final LOS statistics and optimization rankings are populated
/// by downstream application-level analysis components.
///
/// <para>
/// GEM-15 ELEVATION DATA INTEGRATION
/// </para>
/// Retrieves elevation information derived from the GEM-15
/// dataset with a spatial resolution of 15 meters.
///
/// GEM-15 elevation attributes include:
///
/// - Digital Surface Model (DSM) elevation.
/// - Digital Terrain Model (DTM) elevation.
/// - DSM fifth percentile (P05).
/// - DSM fiftieth percentile (P50).
/// - DSM ninety-fifth percentile (P95).
/// - DSM standard deviation.
/// - Normalized Digital Surface Model (nDSM) values.
/// - Normalized P05, P50, and P95 surface heights.
/// - Percentile spread.
/// - Upper and lower elevation deviations.
/// - Horizontal and vertical raster sampling offsets.
/// - Adjusted raster sampling geometry.
/// - Original center-cell nDSM P95 value.
/// - Height gain resulting from neighborhood sampling.
///
/// DSM represents surface elevation, including terrain
/// and above-ground features such as buildings and vegetation.
///
/// DTM represents estimated bare-earth terrain elevation.
///
/// Normalized surface heights represent the difference between
/// surface elevation and estimated terrain elevation.
///
/// Mathematical definitions:
///
/// nDSM = DSM - DTM.
///
/// nDSM P05 = DSM P05 - DTM.
///
/// nDSM P50 = DSM P50 - DTM.
///
/// nDSM P95 = DSM P95 - DTM.
///
/// Percentile Spread = DSM P95 - DSM P05.
///
/// Upper Deviation = DSM P95 - DSM P50.
///
/// Lower Deviation = DSM P50 - DSM P05.
///
/// Height Gain = Selected nDSM P95 - Center nDSM P95.
///
/// The nDSM P95 attribute provides an estimated upper surface
/// height above ground level, while DSM P95 represents the
/// corresponding absolute surface elevation.
///
/// Building-level GEM-15 attributes are retrieved directly
/// from previously populated database columns, avoiding
/// repeated raster sampling for each building during
/// repository queries.
///
/// Legacy DSM, DTM, and estimated building height attributes
/// are also retrieved to preserve compatibility with existing
/// application data structures.
///
/// <para>
/// GEM-15 NEIGHBORHOOD SAMPLING STRATEGY
/// </para>
/// Retrieves elevation attributes prepared through a
/// neighborhood-based raster sampling strategy.
///
/// During elevation data preparation, the raster cell with
/// the highest nDSM P95 value within a 3x3 neighborhood
/// surrounding the original building location is selected.
///
/// The sampling neighborhood consists of the original
/// raster cell and its eight adjacent cells.
///
/// All associated GEM-15 elevation attributes are obtained
/// from the selected raster cell to preserve consistency
/// between terrain elevation, surface elevation, and
/// normalized surface height measurements.
///
/// The selected sampling location is represented through
/// horizontal and vertical raster cell offsets and a
/// corresponding adjusted sampling geometry.
///
/// Each raster cell offset corresponds to a displacement
/// of 15 meters in the projected coordinate reference system.
///
/// The original building geometry remains unchanged.
///
/// This sampling strategy attempts to reduce the effect
/// of spatial misalignment between building address points
/// and raster-derived elevated surface features.
///
/// However, selecting the maximum neighboring surface height
/// may also introduce measurements associated with vegetation,
/// adjacent buildings, or other elevated objects.
///
/// The repository retrieves the results of this preprocessing
/// strategy rather than repeating the 3x3 sampling operation
/// during every analysis request.
///
/// <para>
/// SPATIAL BUILDING RETRIEVAL
/// </para>
/// Retrieves building address records intersecting the
/// buffered geographical analysis region.
///
/// Uses ST_Intersects to evaluate spatial relationships
/// between building sampling geometries and the supplied
/// analysis boundary.
///
/// Spatial filtering is performed using the GEM-15-adjusted
/// sampling geometry rather than the original building location.
///
/// Transforms the supplied buffer geometry into EPSG:4326
/// before evaluating spatial intersections.
///
/// Excludes building records with missing DSM P95 values,
/// ensuring that returned records contain the surface elevation
/// attribute required by subsequent visibility analysis.
///
/// Additional numerical validity checks, including finite-value
/// validation, remain the responsibility of downstream
/// analysis components.
///
/// Returns both original geographical coordinates and projected
/// GEM-15 sampling coordinates in EPSG:32636.
///
/// The projected coordinates provide input for metric spatial
/// indexing, radius-based building searches, distance
/// calculations, and raster cell coordinate calculations.
///
/// Administrative information is retrieved through relational
/// joins with neighborhood, district, and road records.
///
/// Spatial filtering is performed at the database level to
/// restrict data transfer to the requested geographical region.
///
/// This region-based retrieval strategy avoids loading the
/// entire provincial building dataset into application memory.
///
/// <para>
/// RASTER TILE RETRIEVAL AND BAND SELECTION
/// </para>
/// Retrieves GEM-15 raster tiles directly from the following
/// PostGIS raster tables:
///
/// - terrain.gem15_v11_dsm_antalya.
/// - terrain.gem15_v11_dtm_antalya.
///
/// Selects raster tiles intersecting the supplied analysis
/// geometry using PostGIS ST_Intersects.
///
/// Only raster bands required by downstream analysis
/// components are extracted:
///
/// - DSM band 1:
///   Mean surface elevation.
///
/// - DSM band 4:
///   Ninety-fifth percentile surface elevation.
///
/// - DTM band 1:
///   Estimated bare-earth terrain elevation.
///
/// Each raster tile includes its unique raster identifier,
/// upper-left origin coordinates, width, height, and
/// corresponding elevation sample arrays.
///
/// Raster tile metadata is retrieved using:
///
/// - ST_UpperLeftX.
/// - ST_UpperLeftY.
/// - ST_Width.
/// - ST_Height.
///
/// Raster values are extracted using ST_DumpValues and
/// flattened into one-dimensional PostgreSQL arrays
/// through the unnest operation.
///
/// The flattened arrays preserve the raster sample sequence
/// required by downstream regular-grid construction.
///
/// Intersecting tiles are retrieved in their entirety rather
/// than clipped to the analysis boundary, preserving their
/// original dimensions and spatial alignment for subsequent
/// in-memory raster grid construction.
///
/// Selective raster band extraction reduces the volume of
/// elevation data transferred from PostgreSQL to the application.
///
/// <para>
/// RASTER DATA REPRESENTATION AND MEMORY EFFICIENCY
/// </para>
/// Converts raster elevation values into single-precision
/// floating-point arrays using the PostgreSQL real data type
/// and the corresponding C# float representation.
///
/// Each elevation sample occupies four bytes, providing
/// a more compact representation than double-precision
/// floating-point storage, which requires eight bytes per value.
///
/// For a raster tile containing P pixels:
///
/// - Mean DSM storage requires approximately 4 * P bytes.
/// - DSM P95 storage requires approximately 4 * P bytes.
/// - DTM storage requires approximately 4 * P bytes.
///
/// The combined raw elevation sample storage for corresponding
/// DSM and DTM tiles requires approximately 12 * P bytes.
///
/// These estimates exclude array headers, DTO objects,
/// collection allocations, database protocol overhead,
/// temporary buffers, and other runtime allocations.
///
/// Returns raster values as contiguous one-dimensional arrays
/// suitable for efficient downstream array indexing.
///
/// Missing raster values returned as SQL NULL are converted
/// into IEEE 754 floating-point NaN values.
///
/// Preserving missing values as NaN prevents unavailable
/// elevation measurements from being incorrectly interpreted
/// as zero-meter terrain or surface elevations.
///
/// The returned raster tile DTOs provide the spatial metadata
/// and elevation arrays required to construct a regular,
/// application-side raster grid.
///
/// <para>
/// SHARED IN-MEMORY GEOSPATIAL DATA POOL
/// </para>
/// Serves as the data acquisition layer for a shared
/// in-memory geospatial analysis architecture.
///
/// Instead of retrieving building records and elevation raster
/// data independently for every POP candidate, the surrounding
/// geographical analysis region is loaded once during the
/// initialization of an analysis run.
///
/// The retrieved building records and raster tiles are
/// transferred from PostgreSQL/PostGIS into application
/// memory (RAM).
///
/// Downstream application components construct a shared
/// analysis context containing the geographical datasets
/// required by all POP candidates within the analysis run.
///
/// The shared PopAnalysisContext contains:
///
/// - Selected POP candidate records.
/// - A common collection of surrounding building records.
/// - A regular in-memory RasterGrid.
/// - A shared BuildingSpatialIndex.
/// - The geographical analysis buffer.
/// - Analysis configuration information.
///
/// PopAnalysisContextBuilder coordinates the data acquisition
/// process and initializes the shared analysis context.
///
/// RasterGridBuilder combines the retrieved raster tiles into
/// a common regular raster grid.
///
/// BuildingSpatialIndex constructs a spatial index over the
/// shared building collection.
///
/// All POP candidates within the same analysis run reuse
/// these common geographical data structures.
///
/// This architecture avoids repeatedly loading overlapping
/// geographical datasets for individual POP candidates.
///
/// The repository supplies the source data required by this
/// architecture but does not directly construct or own
/// the shared in-memory analysis context.
///
/// <para>
/// REGULAR RASTER GRID AND CONSTANT-TIME CELL ACCESS
/// </para>
/// Supplies raster tiles to downstream components responsible
/// for constructing a regular, spatially aligned raster grid.
///
/// The shared RasterGrid stores three elevation layers:
///
/// - Mean DSM.
/// - DSM P95.
/// - DTM.
///
/// Each elevation layer is represented by a contiguous
/// single-precision floating-point array.
///
/// Raster cells are addressed using projected coordinates,
/// the grid origin, cell size, width, and height.
///
/// Conceptually, raster coordinates are calculated as:
///
/// Column = floor((X - OriginX) / CellSize).
///
/// Row = floor((OriginY - Y) / CellSize).
///
/// LinearIndex = Row * Width + Column.
///
/// For valid coordinates within the raster grid, direct
/// array indexing provides O(1) raster cell lookup complexity.
///
/// This representation avoids repeated searches through
/// individual raster tiles during LOS calculations.
///
/// It also avoids database-side ST_Value queries for
/// every intermediate point evaluated along a visibility line.
///
/// The resulting architecture shifts repeated elevation
/// lookups from database operations to direct in-memory
/// array access.
///
/// This is particularly important for computational workloads
/// involving large numbers of POP candidates, target buildings,
/// and intermediate LOS sampling positions.
///
/// <para>
/// SHARED BUILDING SPATIAL INDEX
/// </para>
/// Supplies spatially filtered building records and projected
/// sampling coordinates required by BuildingSpatialIndex.
///
/// The downstream spatial index uses an STRtree-based
/// spatial indexing structure to organize building locations.
///
/// STRtree is a spatial search tree constructed using
/// the Sort-Tile-Recursive packing strategy.
///
/// The shared building index allows candidate-specific
/// geographical searches without repeatedly scanning
/// the entire building collection.
///
/// Radius-based target building selection is performed
/// through spatial bounding-box queries followed by
/// exact distance filtering.
///
/// The spatial index is constructed once for the common
/// building collection and reused by all POP candidates
/// within the same analysis run.
///
/// This approach avoids repeated spatial index construction
/// and reduces unnecessary building distance evaluations.
///
/// Actual spatial query performance depends on the
/// geographical distribution of indexed buildings,
/// query radius, spatial overlap, and result cardinality.
///
/// The repository does not construct or query the STRtree
/// directly; it supplies the building records required
/// by the application-side spatial index.
///
/// <para>
/// ZERO-COPY CANDIDATE-SPECIFIC RASTER VIEWS
/// </para>
/// Supports an analysis architecture in which individual
/// POP candidates access a common underlying raster grid.
///
/// Candidate-specific RasterGridView instances provide
/// bounded access to the relevant geographical portion
/// of the shared raster grid.
///
/// Each raster view references the existing RasterGrid
/// rather than allocating independent elevation arrays.
///
/// The raster view maintains candidate-specific spatial
/// boundaries and provides access to the underlying
/// raster values through shared grid indexing.
///
/// This zero-copy design avoids duplicating the complete
/// elevation dataset for every POP candidate.
///
/// Creating a candidate-specific raster view requires
/// O(1) auxiliary storage with respect to the number
/// of raster pixels.
///
/// Raster view construction does not copy the underlying
/// DSM, DSM P95, or DTM elevation arrays.
///
/// The resulting architecture separates the ownership
/// of elevation data from candidate-specific spatial access.
///
/// Zero-copy refers specifically to candidate-level raster
/// views; database retrieval and initial raster grid
/// construction still require data materialization
/// and memory allocation.
///
/// <para>
/// PARALLEL LINE-OF-SIGHT ANALYSIS SUPPORT
/// </para>
/// Provides the geographical and elevation inputs required
/// by sequential and parallel LOS analysis algorithms.
///
/// Once the shared analysis context has been initialized,
/// individual LOS evaluations operate on in-memory
/// geographical data rather than issuing database queries.
///
/// The shared elevation arrays are treated as read-only
/// during visibility analysis, allowing concurrent raster
/// access without requiring independent raster copies.
///
/// The shared building spatial index supports target
/// selection for individual POP candidates.
///
/// Downstream LOS algorithms evaluate visibility using
/// fixed-step line sampling over the shared DSM P95
/// elevation layer.
///
/// Candidate-specific raster views restrict raster access
/// to the relevant geographical analysis region.
///
/// The architecture supports multiple execution strategies,
/// including sequential execution, target-level parallelism,
/// and POP-level parallelism.
///
/// Parallel execution and synchronization are managed
/// by Application-layer analysis components rather
/// than by the repository.
///
/// Entity Framework Core DbContext instances are not
/// shared across concurrent LOS calculations.
///
/// Database access is completed during analysis preparation,
/// while computationally intensive visibility evaluations
/// operate on the retrieved in-memory datasets.
///
/// This separation prevents individual LOS workers from
/// repeatedly accessing the database or requiring separate
/// database connections for each visibility calculation.
///
/// <para>
/// DATABASE ROUND-TRIP REDUCTION
/// </para>
/// The shared in-memory analysis architecture avoids:
///
/// - Repeated database queries for individual POP candidates.
/// - Repeated retrieval of overlapping raster tiles.
/// - Repeated retrieval of the same surrounding buildings.
/// - Repeated raster grid construction.
/// - Duplicate elevation arrays for individual candidates.
/// - Repeated construction of building spatial indexes.
/// - Database queries for individual raster cell lookups.
/// - Database round trips during individual LOS evaluations.
///
/// Data acquisition is performed at the analysis-region
/// level rather than independently for each candidate
/// or target building.
///
/// The number of repository retrieval operations is
/// therefore not directly proportional to the number
/// of individual LOS samples evaluated by the application.
///
/// This design reduces database communication overhead
/// and allows the computational workload to be handled
/// primarily through application-side memory access
/// and CPU-based parallel processing.
///
/// Actual performance improvements depend on analysis
/// region size, raster coverage, candidate count,
/// building density, hardware characteristics, and
/// database execution plans.
///
/// <para>
/// MEMORY SCALABILITY AND STORAGE COMPLEXITY
/// </para>
/// Let:
///
/// P represent the number of pixels in the shared raster grid.
///
/// B represent the number of building records in the
/// shared geographical analysis region.
///
/// C represent the number of selected POP candidates.
///
/// A design that independently allocates a complete raster
/// grid for every candidate would require:
///
/// O(C * P) raster storage.
///
/// The shared raster grid architecture reduces the
/// underlying raster storage requirement to:
///
/// O(P).
///
/// The shared building collection and its spatial index
/// require O(B) storage, assuming bounded record sizes.
///
/// Candidate-specific raster views require O(1) auxiliary
/// storage per view with respect to raster pixel count.
///
/// If C candidate-specific views are retained simultaneously,
/// their combined auxiliary storage requirement is O(C).
///
/// The combined storage complexity of the shared raster
/// grid, building collection, spatial index, candidate
/// records, and candidate views is therefore:
///
/// O(P + B + C).
///
/// This expression excludes temporary construction buffers,
/// database query results, variable-length metadata,
/// target query result collections, parallel worker state,
/// and optional per-target analysis details.
///
/// For three single-precision elevation layers, the raw
/// shared raster grid storage requirement is approximately:
///
/// MemoryBytes = 3 * P * sizeof(float).
///
/// MemoryBytes = 12 * P.
///
/// The number of POP candidates does not multiply the
/// underlying shared elevation array storage.
///
/// However, increasing the number of candidates may
/// increase computational workload, result storage,
/// temporary allocations, and total analysis duration.
///
/// The architecture trades bounded, region-specific
/// application memory consumption for reduced database
/// communication and repeated spatial data processing.
///
/// <para>
/// ANALYSIS CONTEXT LIFETIME AND RESOURCE OWNERSHIP
/// </para>
/// The shared geographical data pool is scoped to an
/// individual analysis run rather than maintained as
/// a permanent global application cache.
///
/// Building records, raster arrays, spatial indexes,
/// and candidate-specific analysis structures remain
/// available while the corresponding analysis context
/// is referenced by downstream components.
///
/// Once the analysis completes and the associated
/// objects are no longer reachable, their managed
/// memory becomes eligible for reclamation by the
/// .NET garbage collector.
///
/// Actual memory reclamation timing is controlled by
/// the .NET runtime and is not guaranteed to occur
/// immediately after an analysis completes.
///
/// The repository does not explicitly invoke garbage
/// collection or maintain a permanent shared raster cache.
///
/// A subsequent analysis run may retrieve and construct
/// a new geographical analysis context based on its
/// selected neighborhood and analysis parameters.
///
/// The repository supplies the data required by the
/// shared in-memory architecture but does not directly
/// manage the lifetime of the analysis context.
///
/// Raster grid construction, spatial index initialization,
/// candidate-specific raster views, and parallel LOS
/// execution remain the responsibilities of the
/// Application layer.
///
/// <para>
/// BINARY GEOMETRY SERIALIZATION
/// </para>
/// Uses NetTopologySuite WKBWriter to serialize the supplied
/// analysis geometry into Well-Known Binary (WKB) format.
///
/// Transfers serialized geometry through parameterized
/// Npgsql commands using the PostgreSQL bytea data type.
///
/// Reconstructs the spatial geometry inside PostgreSQL
/// using ST_GeomFromWKB with EPSG:32636 explicitly assigned.
///
/// The supplied buffer geometry is therefore expected to
/// already use the EPSG:32636 coordinate reference system.
///
/// Assigning an SRID during geometry reconstruction does
/// not perform a coordinate transformation.
///
/// WKB serialization provides a standardized binary
/// representation for transferring spatial geometries
/// between the application and PostgreSQL/PostGIS.
///
/// <para>
/// NEIGHBORHOOD-LEVEL GEOGRAPHICAL STATISTICS
/// </para>
/// Calculates geographical statistics dynamically for the
/// selected neighborhood using database-side spatial and
/// statistical aggregation operations.
///
/// Repairs invalid neighborhood geometries when necessary
/// and extracts polygonal components using ST_CollectionExtract.
///
/// Uses materialized Common Table Expressions (CTEs) to
/// retain the prepared neighborhood geometry and its
/// coordinate-transformed representation within the query.
///
/// Identifies relevant DSM and DTM raster tiles through
/// spatial intersection tests between raster convex hulls
/// and the neighborhood boundary.
///
/// Clips raster data to the actual neighborhood geometry
/// using ST_Clip before calculating elevation statistics.
///
/// Uses ST_SummaryStatsAgg with NoData exclusion and a
/// sampling fraction of 1.0 to aggregate all valid raster
/// samples included in the clipped raster region.
///
/// Neighborhood elevation statistics are therefore derived
/// from raster coverage rather than only from building
/// locations or selected POP candidates.
///
/// Calculated geographical metrics include:
///
/// - Mean DSM elevation.
/// - Mean DTM elevation.
/// - Minimum DSM elevation.
/// - Maximum DSM elevation.
/// - Minimum DTM elevation.
/// - Maximum DTM elevation.
/// - Terrain elevation range.
/// - DTM elevation standard deviation.
/// - Neighborhood geographical area.
/// - Total building address record count.
/// - Mean estimated building height.
/// - Maximum estimated building height.
/// - Median estimated building height.
///
/// Terrain elevation range is calculated as:
///
/// Terrain Range = Maximum DTM - Minimum DTM.
///
/// Neighborhood area is calculated in the projected
/// coordinate reference system and converted from
/// square meters to square kilometers:
///
/// Area (km2) = ST_Area(geometry_32636) / 1,000,000.
///
/// Building membership is determined geometrically using
/// ST_Covers against the original building geometry rather
/// than relying exclusively on stored neighborhood identifiers.
///
/// This approach includes building locations situated on
/// the neighborhood boundary and avoids depending solely
/// on administrative foreign-key assignments.
///
/// Total building count includes all matching address records,
/// while building height statistics exclude missing,
/// non-positive, and non-finite nDSM P95 values.
///
/// Median building height is calculated using the PostgreSQL
/// continuous percentile function PERCENTILE_CONT(0.5).
///
/// The resulting statistics describe the selected neighborhood
/// without including the surrounding POP discovery buffer.
///
/// Statistical aggregation is performed directly within
/// PostgreSQL, avoiding the transfer of complete raster
/// datasets to application memory solely for neighborhood
/// summary calculations.
///
/// <para>
/// DATABASE ACCESS STRATEGY
/// </para>
/// Uses Entity Framework Core Database.SqlQuery for:
///
/// - Neighborhood geometry retrieval.
/// - Spatial buffer construction.
/// - POP candidate retrieval.
/// - Building record retrieval.
/// - Neighborhood statistical aggregation.
///
/// Projects query results directly into application DTOs
/// without requiring tracked domain entity instances.
///
/// Uses direct Npgsql commands for specialized raster
/// tile retrieval operations.
///
/// Direct Npgsql access provides explicit control over
/// geometry serialization, query parameters, asynchronous
/// data readers, raster metadata, and typed floating-point
/// array materialization.
///
/// This hybrid data access strategy combines the
/// convenience of Entity Framework Core DTO projections
/// with explicit low-level control over raster data retrieval.
///
/// Query parameters are supplied through Entity Framework
/// Core interpolated SQL parameterization or explicit
/// Npgsql command parameters.
///
/// Separating query values from SQL command definitions
/// reduces SQL injection risks associated with manually
/// concatenated SQL statements.
///
/// <para>
/// DATABASE RESOURCE MANAGEMENT
/// </para>
/// Database connections, commands, and data readers used
/// during raster retrieval are managed through asynchronous
/// disposal with await using.
///
/// Each raster retrieval operation obtains its own
/// database connection through the DatabaseConnection
/// abstraction.
///
/// The repository does not retain a permanently open
/// Npgsql connection.
///
/// Proper disposal ensures that database resources are
/// released when retrieval operations complete or fail.
///
/// When Npgsql connection pooling is enabled, disposing
/// a connection allows the underlying physical connection
/// to be reused according to the configured pooling policy.
///
/// Database resource lifetime is independent of the
/// lifetime of the materialized building records,
/// raster arrays, and shared analysis context.
///
/// Retrieved DTOs and elevation arrays remain available
/// in managed application memory after the associated
/// database connections and data readers have been disposed.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY AND SCALABILITY
/// </para>
/// Let:
///
/// B represent the number of building records returned
/// from the buffered geographical analysis region.
///
/// T represent the total number of intersecting raster
/// tiles returned by the raster retrieval operations.
///
/// R represent the total number of retrieved raster
/// sample positions across those tiles.
///
/// P represent the number of pixels in the final
/// shared regular raster grid.
///
/// C represent the number of selected POP candidates.
///
/// Application-side building result materialization
/// requires O(B) time and O(B) storage, assuming
/// bounded record sizes.
///
/// Raster tile materialization requires O(T + R) time
/// and O(T + R) storage for a fixed number of raster bands.
///
/// Raster sample storage grows linearly with the number
/// of retrieved pixels.
///
/// Downstream regular raster grid construction requires
/// initialization of the destination grid and copying
/// of the retrieved raster samples.
///
/// Its construction cost is therefore dependent on both
/// the final grid size and the number of retrieved samples.
///
/// Once constructed, direct raster cell lookup requires
/// O(1) time for valid coordinates within the shared grid.
///
/// Candidate-specific raster view creation requires
/// O(1) auxiliary storage with respect to raster size.
///
/// Shared raster storage requires O(P) space rather
/// than O(C * P) space.
///
/// The complete database query complexity additionally
/// depends on:
///
/// - Spatial index availability.
/// - PostgreSQL query execution plans.
/// - Geometry complexity.
/// - Raster tile distribution.
/// - Building density.
/// - Candidate selection parameters.
/// - Spatial query selectivity.
/// - Database-side GDAL viewshed processing costs.
///
/// Median building height aggregation may require sorting
/// valid height measurements, introducing an additional
/// sorting cost within the database execution plan.
///
/// Spatial filtering, selective raster band extraction,
/// region-based data retrieval, and shared in-memory
/// data structures are used to limit unnecessary
/// data transfer and repeated processing.
///
/// These complexity descriptions characterize data
/// materialization, storage, and downstream access
/// requirements rather than guaranteeing the execution
/// time of complete spatial queries.
///
/// <para>
/// INTEGRATION WITH THE POP DISCOVERY PIPELINE
/// </para>
/// Participates in a multi-stage geospatial analysis pipeline
/// consisting of the following conceptual operations:
///
/// 1. Retrieve the selected neighborhood geometry.
///
/// 2. Repair invalid geometry and construct a projected
///    geographical analysis buffer.
///
/// 3. Retrieve initial POP candidates and database-side
///    GDAL viewshed results.
///
/// 4. Retrieve surrounding building records and their
///    previously calculated GEM-15 elevation attributes.
///
/// 5. Retrieve intersecting DSM and DTM raster tiles.
///
/// 6. Transfer building records and elevation arrays
///    into managed application memory.
///
/// 7. Construct the shared regular raster grid.
///
/// 8. Construct the shared STRtree-based building index.
///
/// 9. Initialize the common PopAnalysisContext.
///
/// 10. Perform candidate-specific spatial radius queries.
///
/// 11. Construct zero-copy candidate-specific raster views.
///
/// 12. Execute sequential or parallel LOS calculations.
///
/// 13. Aggregate visibility statistics and execution metrics.
///
/// 14. Determine final application-side POP candidate rankings.
///
/// The repository is directly responsible for the
/// database access and spatial data acquisition stages.
///
/// In-memory raster construction, spatial index construction,
/// analysis context initialization, LOS calculations,
/// parallel execution, and final candidate optimization
/// are delegated to downstream Application-layer components.
///
/// This separation allows data access and computational
/// analysis responsibilities to evolve independently.
///
/// <para>
/// DATA QUALITY AND ANALYSIS LIMITATIONS
/// </para>
/// GEM-15 elevation values represent raster-derived estimates
/// rather than exact field-measured building or rooftop heights.
///
/// Surface elevation measurements may include vegetation,
/// neighboring structures, and other above-ground features.
///
/// Adjusted sampling geometries may differ from original
/// building locations due to neighborhood-based raster
/// sampling performed during elevation data preparation.
///
/// The spatial resolution of 15 meters limits the ability
/// to represent small structures, narrow obstacles,
/// and detailed rooftop geometry.
///
/// Building counts represent database address records and
/// should not automatically be interpreted as counts of
/// unique physical structures, households, or subscribers.
///
/// Missing raster measurements are preserved as NaN
/// values and require appropriate handling by downstream
/// visibility analysis components.
///
/// GDAL viewshed results and C# LOS results represent
/// geographical visibility estimates under their respective
/// modeling assumptions.
///
/// These results do not independently establish RF link
/// feasibility, Fresnel zone clearance, antenna compatibility,
/// available network capacity, or actual wireless
/// service availability.
///
/// Final infrastructure deployment decisions require
/// additional radio frequency engineering evaluation,
/// structural assessment, property permissions,
/// electrical infrastructure verification, backhaul
/// feasibility assessment, and field measurements.
///
/// <para>
/// OVERALL DESIGN OBJECTIVE
/// </para>
/// Provides a scalable geospatial data acquisition foundation
/// for automated POP discovery by combining database-side
/// spatial processing with application-side shared-memory
/// computational analysis.
///
/// The central design objective is to retrieve relevant
/// geographical data once per analysis run and reuse it
/// across multiple POP candidates and large numbers of
/// line-of-sight evaluations.
///
/// Combines PostgreSQL/PostGIS spatial filtering, GEM-15
/// elevation data, GDAL viewshed integration, contiguous
/// floating-point raster arrays, shared spatial indexing,
/// zero-copy raster views, and parallel LOS processing
/// within a layered software architecture.
///
/// This design minimizes redundant data acquisition and
/// unnecessary raster duplication while maintaining clear
/// architectural boundaries between persistence,
/// spatial data preparation, and computational algorithms.
/// </remarks>
public class PopDiscoveryRepository : IPopDiscoveryRepository
{
    private readonly WispPlannerDbContext _context;

    private readonly DatabaseConnection _databaseConnection;

    public PopDiscoveryRepository(
        WispPlannerDbContext context,
        DatabaseConnection databaseConnection)
    {
        _context = context;
        _databaseConnection = databaseConnection;
    }

    public async Task<MahalleStatisticsDto?> GetMahalleStatisticsAsync(
    Guid mahalleId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Database
            .SqlQuery<MahalleStatisticsDto>($"""
            WITH mahalle_geometri AS MATERIALIZED (
                SELECT
                    id,
                    ST_CollectionExtract(
                        CASE
                            WHEN ST_IsValid(geometry)
                            THEN geometry
                            ELSE ST_MakeValid(geometry)
                        END,
                        3
                    ) AS geom
                FROM public.mahalleler
                WHERE id = {mahalleId}
            ),

            mahalle AS MATERIALIZED (
                SELECT
                    id,
                    geom AS geom_4326,
                    ST_Transform(geom, 32636) AS geom_32636
                FROM mahalle_geometri
            ),

            dsm AS (
                SELECT
                    ST_SummaryStatsAgg(
                        ST_Clip(
                            r.rast,
                            1,
                            m.geom_32636,
                            TRUE
                        ),
                        1,
                        TRUE,
                        1.0
                    ) AS stats

                FROM terrain.gem15_v11_dsm_antalya r
                CROSS JOIN mahalle m

                WHERE ST_Intersects(
                    ST_ConvexHull(r.rast),
                    m.geom_32636
                )
            ),

            dtm AS (
                SELECT
                    ST_SummaryStatsAgg(
                        ST_Clip(
                            r.rast,
                            1,
                            m.geom_32636,
                            TRUE
                        ),
                        1,
                        TRUE,
                        1.0
                    ) AS stats

                FROM terrain.gem15_v11_dtm_antalya r
                CROSS JOIN mahalle m

                WHERE ST_Intersects(
                    ST_ConvexHull(r.rast),
                    m.geom_32636
                )
            ),

            bina AS (
                SELECT
                    COUNT(*) AS toplam_bina_sayisi,

                    AVG(yukseklik)
                        AS ortalama_bina_yuksekligi,

                    MAX(yukseklik)
                        AS maksimum_bina_yuksekligi,

                    PERCENTILE_CONT(0.5)
                        WITHIN GROUP (ORDER BY yukseklik)
                        AS ortanca_bina_yuksekligi

                FROM (
                    SELECT
                        CASE
                            WHEN b.gem15_ndsm_p95 > 0
                             AND b.gem15_ndsm_p95
                                 < 'Infinity'::double precision
                            THEN b.gem15_ndsm_p95
                            ELSE NULL
                        END AS yukseklik

                    FROM public.binalar b
                    INNER JOIN mahalle m
                        ON ST_Covers(
                            m.geom_4326,
                            b.geometry
                        )

                ) bina_verileri
            )

            SELECT
                (dsm.stats).mean
                    AS ortalama_dsm_kotu,

                (dtm.stats).mean
                    AS ortalama_dtm_kotu,

                bina.ortalama_bina_yuksekligi,

                (dtm.stats).max - (dtm.stats).min
                    AS arazi_kot_farki,

                (dsm.stats).min
                    AS minimum_dsm_kotu,

                (dsm.stats).max
                    AS maksimum_dsm_kotu,

                (dtm.stats).min
                    AS minimum_dtm_kotu,

                (dtm.stats).max
                    AS maksimum_dtm_kotu,

                ST_Area(m.geom_32636) / 1000000.0
                    AS mahalle_yuzolcumu_km2,

                bina.toplam_bina_sayisi,

                bina.maksimum_bina_yuksekligi,

                bina.ortanca_bina_yuksekligi,

                (dtm.stats).stddev
                    AS dtm_standart_sapmasi

            FROM mahalle m
            CROSS JOIN dsm
            CROSS JOIN dtm
            CROSS JOIN bina
            """)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<Geometry?> GetMahalleBufferGeometryAsync(
        Guid mahalleId,
        double bufferDistance = 3000)
    {
        return await _context.Database
            .SqlQuery<Geometry>($"""
            SELECT
                ST_Buffer(
                    ST_Transform(
                        ST_MakeValid(geometry),
                        32636
                    ),
                    {bufferDistance}
                ) AS "Value"
            FROM public.mahalleler
            WHERE id = {mahalleId}
            """)
            .FirstOrDefaultAsync();
    }

    public async Task<List<PopCandidateDto>>
    GetTallestBuildingsInMahalleAsync(
        Guid mahalleId,
        int limit = 100,
        double minimumSpacing = 100.0,
        double minimumHeight = 10.0)
    {
        int candidateLimit = Math.Max(300, limit);

        return await _context.Database
            .SqlQuery<PopCandidateDto>($"""

        SELECT
            -- BUILDING IDENTIFICATION

            b.id AS "Id",
            b.yol_id AS "YolId",
            b.mahalle_id AS "MahalleId",
            b.name AS "Name",

            -- ADDRESS INFORMATION

            i.name AS "IlceAdi",
            m.name AS "MahalleAdi",
            y.name AS "YolAdi",

            -- GEOMETRY AND METADATA

            b.geometry AS "Geometry",
            b.properties AS "Properties",
            b.raw_geometry AS "RawGeometry",

            b.created_at AS "CreatedAt",
            b.updated_at AS "UpdatedAt",

            -- LEGACY ELEVATION DATA

            b.dsm_yukseklik AS "DsmYukseklik",
            b.dtm_yukseklik AS "DtmYukseklik",

            b.tahmini_bina_yuksekligi
                AS "TahminiBinaYuksekligi",

            -- GEM15 ELEVATION DATA

            b.gem15_dsm,
            b.gem15_dtm,

            b.gem15_dsm_p05,
            b.gem15_dsm_p50,
            b.gem15_dsm_p95,

            b.gem15_dsm_std,

            -- GEM15 NORMALIZED ELEVATION

            b.gem15_ndsm,
            b.gem15_ndsm_p05,
            b.gem15_ndsm_p50,
            b.gem15_ndsm_p95,

            -- GEM15 STATISTICS

            b.gem15_percentile_spread,
            b.gem15_upper_deviation,
            b.gem15_lower_deviation,

            -- GEM15 SAMPLING

            b.gem15_offset_x,
            b.gem15_offset_y,

            b.gem15_sample_geometry,

            b.gem15_center_ndsm_p95,
            b.gem15_height_gain,

            -- UTM COORDINATES

            ST_Transform(
                b.gem15_sample_geometry,
                32636
            ) AS geometry_utm,

            -- POP RANKING

            pop.rank AS "PopRank",

            -- VIEWSHED ANALYSIS

            pop.total_buildings
                AS "TotalBuildings",

            pop.visible_buildings
                AS "VisibleBuildings",

            pop.invisible_buildings
                AS "InvisibleBuildings",

            pop.unknown_buildings
                AS "UnknownBuildings",

            pop.visibility_ratio
                AS "VisibilityRatio",

            pop.visible_area_km2
                AS "VisibleAreaKm2",

            -- LOS ANALYSIS

            NULL::integer
                AS "LosAnalyzedBuildings",

            NULL::integer
                AS "LosVisibleBuildings",

            NULL::integer
                AS "LosBlockedBuildings",

            NULL::integer
                AS "LosUnknownBuildings",

            NULL::double precision
                AS "LosVisibilityRatio",

            NULL::double precision
                AS "LosAnalysisTimeMs"

        FROM terrain.find_best_pop_candidates(
            {mahalleId}::uuid,
            {limit}::integer,
            {candidateLimit}::integer,
            {minimumSpacing}::double precision,
            {minimumHeight}::double precision
        ) AS pop

        INNER JOIN public.binalar b
            ON b.id = pop.id
            AND b.yol_id = pop.yol_id
            AND b.mahalle_id = pop.mahalle_id

        LEFT JOIN public.mahalleler m
            ON m.id = b.mahalle_id

        LEFT JOIN public.ilceler i
            ON i.id = m.ilce_id

        LEFT JOIN public.yollar y
            ON y.id = b.yol_id
            AND y.mahalle_id = b.mahalle_id

        ORDER BY pop.rank

        """).ToListAsync();
    }

    public async Task<List<BinaDto>> GetBinalarInBufferAsync(
     Geometry bufferGeometry)
    {
        return await _context.Database
            .SqlQuery<BinaDto>($"""

        SELECT
            -- BUILDING IDENTIFICATION

            b.id AS "Id",
            b.yol_id AS "YolId",
            b.mahalle_id AS "MahalleId",
            b.name AS "Name",

            -- ADDRESS INFORMATION

            i.name AS "IlceAdi",
            m.name AS "MahalleAdi",
            y.name AS "YolAdi",

            -- GEOMETRY AND METADATA

            b.geometry AS "Geometry",
            b.properties AS "Properties",
            b.raw_geometry AS "RawGeometry",

            b.created_at AS "CreatedAt",
            b.updated_at AS "UpdatedAt",

            -- LEGACY ELEVATION DATA

            b.dsm_yukseklik AS "DsmYukseklik",
            b.dtm_yukseklik AS "DtmYukseklik",

            b.tahmini_bina_yuksekligi
                AS "TahminiBinaYuksekligi",

            -- GEM15 ELEVATION DATA

            b.gem15_dsm,
            b.gem15_dtm,

            b.gem15_dsm_p05,
            b.gem15_dsm_p50,
            b.gem15_dsm_p95,

            b.gem15_dsm_std,

            -- GEM15 NORMALIZED ELEVATION

            b.gem15_ndsm,
            b.gem15_ndsm_p05,
            b.gem15_ndsm_p50,
            b.gem15_ndsm_p95,

            -- GEM15 STATISTICS

            b.gem15_percentile_spread,
            b.gem15_upper_deviation,
            b.gem15_lower_deviation,

            -- GEM15 SAMPLING

            b.gem15_offset_x,
            b.gem15_offset_y,

            b.gem15_sample_geometry,

            b.gem15_center_ndsm_p95,
            b.gem15_height_gain,

            -- UTM COORDINATES

            ST_Transform(
                b.gem15_sample_geometry,
                32636
            ) AS geometry_utm

        FROM public.binalar b

        LEFT JOIN public.mahalleler m
            ON m.id = b.mahalle_id

        LEFT JOIN public.ilceler i
            ON i.id = m.ilce_id

        LEFT JOIN public.yollar y
            ON y.id = b.yol_id
            AND y.mahalle_id = b.mahalle_id

        WHERE ST_Intersects(
            b.gem15_sample_geometry,
            ST_Transform({bufferGeometry}, 4326)
        )

        AND b.gem15_dsm_p95 IS NOT NULL

        """)
            .ToListAsync();
    }

    public async Task<List<DsmRasterTileDto>>
       GetDsmRasterTilesInBufferAsync(Geometry bufferGeometry)
    {
        var tiles = new List<DsmRasterTileDto>();

        await using var connection =
            await _databaseConnection.OpenAsync();

        const string sql = """
        SELECT
            rid,
            ST_UpperLeftX(rast) AS origin_x,
            ST_UpperLeftY(rast) AS origin_y,
            ST_Width(rast) AS width,
            ST_Height(rast) AS height,

            ARRAY(
                SELECT COALESCE(value::real, 'NaN'::real)
                FROM unnest(
                    ST_DumpValues(rast, 1, TRUE)
                ) AS pixels(value)
            ) AS dsm_values,

            ARRAY(
                SELECT COALESCE(value::real, 'NaN'::real)
                FROM unnest(
                    ST_DumpValues(rast, 4, TRUE)
                ) AS pixels(value)
            ) AS dsm_p95_values

        FROM terrain.gem15_v11_dsm_antalya

        WHERE ST_Intersects(
            rast,
            ST_GeomFromWKB(@bufferGeometry, 32636)
        )
        """;

        await using var command =
            new NpgsqlCommand(sql, connection);

        var writer = new WKBWriter();

        byte[] geometryBytes =
            writer.Write(bufferGeometry);

        command.Parameters.Add(
            "bufferGeometry",
            NpgsqlDbType.Bytea
        ).Value = geometryBytes;

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var tile = new DsmRasterTileDto
            {
                Rid = reader.GetInt32(0),

                OriginX = reader.GetDouble(1),
                OriginY = reader.GetDouble(2),

                Width = reader.GetInt32(3),
                Height = reader.GetInt32(4),

                DsmValues =
                    reader.GetFieldValue<float[]>(5),

                DsmP95Values =
                    reader.GetFieldValue<float[]>(6)
            };

            tiles.Add(tile);
        }

        return tiles;
    }

    public async Task<List<DtmRasterTileDto>>
    GetDtmRasterTilesInBufferAsync(Geometry bufferGeometry)
    {
        var tiles = new List<DtmRasterTileDto>();

        await using var connection =
            await _databaseConnection.OpenAsync();

        const string sql = """
        SELECT
            rid,
            ST_UpperLeftX(rast) AS origin_x,
            ST_UpperLeftY(rast) AS origin_y,
            ST_Width(rast) AS width,
            ST_Height(rast) AS height,

            ARRAY(
                SELECT COALESCE(value::real, 'NaN'::real)
                FROM unnest(
                    ST_DumpValues(rast, 1, TRUE)
                ) AS pixels(value)
            ) AS dtm_values

        FROM terrain.gem15_v11_dtm_antalya

        WHERE ST_Intersects(
            rast,
            ST_GeomFromWKB(@bufferGeometry, 32636)
        )
        """;

        await using var command =
            new NpgsqlCommand(sql, connection);

        var writer = new WKBWriter();

        byte[] geometryBytes =
            writer.Write(bufferGeometry);

        command.Parameters.Add(
            "bufferGeometry",
            NpgsqlDbType.Bytea
        ).Value = geometryBytes;

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var tile = new DtmRasterTileDto
            {
                Rid = reader.GetInt32(0),

                OriginX = reader.GetDouble(1),
                OriginY = reader.GetDouble(2),

                Width = reader.GetInt32(3),
                Height = reader.GetInt32(4),

                DtmValues =
                    reader.GetFieldValue<float[]>(5)
            };

            tiles.Add(tile);
        }

        return tiles;
    }
}