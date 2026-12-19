using NetTopologySuite.Geometries;
using NetTopologySuite.Index.Strtree;
using WispPlanner.Application.DTOs.PopDiscovery;

namespace WispPlanner.Application.DataStructures.Spatial;

/// <summary>
/// Provides an in-memory spatial index for efficient
/// radius-based building searches using an STRtree
/// (Sort-Tile-Recursive R-tree).
/// </summary>
/// <remarks>
/// <para>
/// SPATIAL INDEX CONSTRUCTION
/// </para>
/// Uses the NetTopologySuite STRtree implementation
/// to organize building locations into a hierarchical
/// spatial indexing structure.
///
/// Indexes valid point geometries in EPSG:32636
/// (UTM Zone 36N), enabling distance calculations
/// in meters.
///
/// Excludes null, empty, non-point, incorrectly projected,
/// and non-finite building geometries.
///
/// Explicitly builds the spatial tree after insertion
/// to prepare it for subsequent spatial queries.
///
/// <para>
/// SHARED MEMORY ARCHITECTURE
/// </para>
/// Retains a reference to the original building collection
/// without duplicating building records.
///
/// Stores integer building indices within the STRtree
/// instead of complete building DTOs.
///
/// Allows multiple POP candidates to reuse the same
/// spatial index and building collection in application
/// memory (RAM).
///
/// <para>
/// TWO-STAGE SPATIAL FILTERING
/// </para>
/// Performs radius searches using two filtering stages.
///
/// The first stage uses an axis-aligned bounding box
/// to retrieve potential candidates from the STRtree.
///
/// The second stage applies an exact circular distance
/// filter to eliminate candidates outside the radius.
///
/// This approach avoids scanning the entire building
/// collection for every POP candidate under typical
/// spatial distributions.
///
/// <para>
/// SQUARED EUCLIDEAN DISTANCE
/// </para>
/// Determines circular containment using squared
/// Euclidean distance in projected coordinates.
///
/// dx = BuildingX - CenterX.
/// dy = BuildingY - CenterY.
///
/// DistanceSquared = dx * dx + dy * dy.
///
/// A building is included when:
///
/// DistanceSquared &lt;= Radius * Radius.
///
/// Avoids unnecessary square-root calculations while
/// preserving equivalent radius containment results.
///
/// Uses a default search radius of 3000 meters.
///
/// <para>
/// DIRECT BUILDING ACCESS
/// </para>
/// Returns integer indices referencing the original
/// building collection.
///
/// Provides O(1) building retrieval through GetBuilding,
/// avoiding additional searches or database queries.
///
/// <para>
/// PARALLEL READ ACCESS
/// </para>
/// Supports concurrent spatial queries after the
/// STRtree has been fully constructed.
///
/// The underlying building collection and indexed
/// geometries must remain unchanged during analysis.
///
/// Does not independently implement parallel execution
/// or thread scheduling.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Let N represent the number of input building records,
/// M the number of indexed buildings, and K the number
/// of bounding box query candidates.
///
/// Input validation and insertion: O(N).
/// STRtree construction: typically O(M log M).
/// Spatial query: typically O(log M + K).
/// Circular distance filtering: O(K).
/// Direct building retrieval: O(1).
///
/// Worst-case spatial query complexity: O(M).
/// Additional spatial index storage: O(M).
/// Temporary query storage: O(K).
///
/// Query performance depends on spatial distribution,
/// tree structure, search radius, and node overlap.
///
/// <para>
/// DESIGN OBJECTIVE
/// </para>
/// Reduces the number of building records examined
/// during multi-candidate POP discovery.
///
/// Combines hierarchical spatial indexing, bounding
/// box filtering, squared distance calculations,
/// and shared in-memory data access to improve
/// the efficiency of repeated LOS analysis.
///
/// Performs spatial queries without additional
/// database communication.
/// </remarks>

public sealed class BuildingSpatialIndex
{
    private readonly List<BinaDto> _buildings;

    private readonly STRtree<int> _tree;

    public int Count => _tree.Count;

    public BuildingSpatialIndex(List<BinaDto> buildings)
    {
        _buildings = buildings;

        _tree = new STRtree<int>();

        for (int i = 0; i < buildings.Count; i++)
        {
            var geometry = buildings[i].geometry_utm;

            if (geometry is null ||
                geometry.IsEmpty ||
                geometry.SRID != 32636 ||
                geometry is not Point point)
            {
                continue;
            }

            double x = point.X;
            double y = point.Y;

            if (!double.IsFinite(x) ||
                !double.IsFinite(y))
            {
                continue;
            }

            var envelope = new Envelope(
                x, x,
                y, y);

            _tree.Insert(envelope, i);
        }

        _tree.Build();
    }

    public List<int> QueryRadius(
        double x,
        double y,
        double radius = 3000)
    {
        if (!double.IsFinite(x) ||
            !double.IsFinite(y) ||
            !double.IsFinite(radius) ||
            radius <= 0)
        {
            throw new ArgumentException(
                "Geçersiz sorgu parametreleri.");
        }

        var searchEnvelope = new Envelope(
            x - radius,
            x + radius,
            y - radius,
            y + radius);

        var candidates = _tree.Query(searchEnvelope);

        double radiusSquared = radius * radius;

        var result = new List<int>(
            candidates.Count);

        foreach (int index in candidates)
        {
            var coordinate =
                _buildings[index]
                    .geometry_utm!.Coordinate;

            double dx = coordinate.X - x;

            double dy = coordinate.Y - y;

            double distanceSquared =
                dx * dx + dy * dy;

            if (distanceSquared <= radiusSquared)
            {
                result.Add(index);
            }
        }

        return result;
    }

    public BinaDto GetBuilding(int index)
    {
        return _buildings[index];
    }
}
