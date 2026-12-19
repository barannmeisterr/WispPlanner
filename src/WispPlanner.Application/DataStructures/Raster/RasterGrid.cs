namespace WispPlanner.Application.DataStructures.Raster;
/// <summary>
/// Represents a shared in-memory raster grid containing
/// aligned DSM, DSM P95, and DTM elevation layers.
///
/// Provides constant-time spatial indexing and direct
/// elevation access for geographical analysis algorithms.
/// </summary>
/// <remarks>
/// <para>
/// IN-MEMORY DATA STRUCTURE
/// </para>
/// Stores three elevation layers in separate contiguous,
/// one-dimensional floating-point arrays using row-major
/// ordering.
///
/// All layers share the same spatial reference system,
/// origin coordinates, cell size, width, and height.
///
/// Uses 32-bit floating-point values to reduce memory
/// consumption compared to double-precision storage.
///
/// Each raster cell requires 12 bytes across the three
/// elevation arrays, excluding runtime object overhead.
///
/// <para>
/// SHARED MEMORY ARCHITECTURE
/// </para>
/// Acts as the underlying elevation data pool shared
/// by POP candidates and parallel LOS workers.
///
/// Retains references to the supplied raster arrays
/// without creating additional copies.
///
/// Exposes elevation layers through ReadOnlySpan to
/// provide read-only access without additional allocations.
///
/// Concurrent read operations are supported provided
/// that the underlying arrays are not externally modified.
///
/// <para>
/// DIRECT SPATIAL INDEXING
/// </para>
/// Converts projected geographical coordinates into
/// raster row and column indices using the upper-left
/// grid origin and uniform cell size.
///
/// Column = floor((X - OriginX) / CellSize).
/// Row = floor((OriginY - Y) / CellSize).
///
/// LinearIndex = Row * Width + Column.
///
/// This approach provides direct array access without
/// spatial tree traversal, raster tile searches,
/// database queries, or coordinate interpolation.
///
/// <para>
/// BOUNDARY AND NODATA HANDLING
/// </para>
/// Uses half-open spatial boundaries to prevent
/// coordinates from being mapped outside the grid.
///
/// Returns -1 for invalid or out-of-bounds indices.
///
/// Returns float.NaN for elevation requests outside
/// the raster extent.
///
/// Existing NaN values in the elevation arrays represent
/// unavailable raster measurements.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Let P represent the total number of raster cells.
///
/// Coordinate containment: O(1).
/// Coordinate-to-index conversion: O(1).
/// Elevation retrieval: O(1).
/// Constructor initialization: O(1).
/// Raster storage complexity: O(P).
///
/// Total elevation array storage: 12 * P bytes.
///
/// <para>
/// DESIGN OBJECTIVE
/// </para>
/// Eliminates repeated database access during intensive
/// geographical calculations by providing a centralized,
/// memory-efficient elevation data structure.
///
/// Designed to support repeated and parallel LOS
/// calculations through predictable constant-time
/// raster access.
/// </remarks>
public sealed class RasterGrid
{
    public int Srid { get; }

    public double OriginX { get; }

    public double OriginY { get; }

    public double CellSize { get; }

    public int Width { get; }

    public int Height { get; }

    public int PixelCount => Width * Height;

    private readonly float[] _dsm;

    private readonly float[] _dsmP95;

    private readonly float[] _dtm;

    public ReadOnlySpan<float> Dsm => _dsm;

    public ReadOnlySpan<float> DsmP95 => _dsmP95;

    public ReadOnlySpan<float> Dtm => _dtm;

    public RasterGrid(
        int srid,
        double originX,
        double originY,
        double cellSize,
        int width,
        int height,
        float[] dsm,
        float[] dsmP95,
        float[] dtm)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException(
                "Geçersiz raster boyutu.");
        }

        if (!double.IsFinite(cellSize) ||
            cellSize <= 0)
        {
            throw new ArgumentException(
                "Geçersiz hücre boyutu.");
        }

        if (!double.IsFinite(originX) ||
            !double.IsFinite(originY))
        {
            throw new ArgumentException(
                "Geçersiz origin koordinatları.");
        }

        int pixelCount = checked(width * height);

        if (dsm.Length != pixelCount ||
            dsmP95.Length != pixelCount ||
            dtm.Length != pixelCount)
        {
            throw new ArgumentException(
                "Raster dizi boyutları eşleşmiyor.");
        }

        Srid = srid;

        OriginX = originX;
        OriginY = originY;

        CellSize = cellSize;

        Width = width;
        Height = height;

        _dsm = dsm;
        _dsmP95 = dsmP95;
        _dtm = dtm;
    }

    public bool Contains(double x, double y)
    {
        return double.IsFinite(x) &&
               double.IsFinite(y) &&
               x >= OriginX &&
               x < OriginX + Width * CellSize &&
               y <= OriginY &&
               y > OriginY - Height * CellSize;
    }

    public int GetIndex(double x, double y)
    {
        if (!Contains(x, y))
        {
            return -1;
        }

        int column = (int)Math.Floor(
            (x - OriginX) / CellSize);

        int row = (int)Math.Floor(
            (OriginY - y) / CellSize);

        if (column < 0 || column >= Width ||
            row < 0 || row >= Height)
        {
            return -1;
        }

        return row * Width + column;
    }

    public float GetDsm(double x, double y)
    {
        int index = GetIndex(x, y);

        return index >= 0
            ? _dsm[index]
            : float.NaN;
    }

    public float GetDsmP95(double x, double y)
    {
        int index = GetIndex(x, y);

        return index >= 0
            ? _dsmP95[index]
            : float.NaN;
    }

    public float GetDtm(double x, double y)
    {
        int index = GetIndex(x, y);

        return index >= 0
            ? _dtm[index]
            : float.NaN;
    }
}