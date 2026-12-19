using WispPlanner.Application.DTOs.PopDiscovery;

namespace WispPlanner.Application.DataStructures.Raster;
/// <summary>
/// Constructs a unified in-memory raster grid by merging
/// spatially aligned GEM-15 DSM, DSM P95, and DTM tiles
/// into contiguous elevation arrays.
/// </summary>
/// <remarks>
/// <para>
/// RASTER CONFIGURATION
/// </para>
/// Uses a fixed raster configuration consisting of:
///
/// - Coordinate reference system: EPSG:32636 (UTM Zone 36N).
/// - Spatial resolution: 15 meters per cell.
/// - Raster tile dimensions: 64 x 64 cells.
/// - Tile geographical extent: 960 x 960 meters.
/// - Elevation representation: 32-bit floating-point values.
///
/// <para>
/// COMMON GRID CONSTRUCTION
/// </para>
/// Calculates the combined spatial extent of all supplied
/// DSM and DTM tiles.
///
/// Determines the dimensions of a common rectangular
/// raster grid using the calculated extent and cell size.
///
/// Allocates three one-dimensional elevation arrays
/// representing DSM, DSM P95, and DTM measurements.
///
/// Initializes all raster cells with float.NaN to preserve
/// NoData values in regions without corresponding tiles.
///
/// <para>
/// TILE ALIGNMENT AND VALIDATION
/// </para>
/// Converts tile origin coordinates into integer row
/// and column offsets within the destination grid.
///
/// Validates tile dimensions, coordinate finiteness,
/// array lengths, grid alignment, and destination bounds.
///
/// Uses checked arithmetic when calculating the total
/// raster pixel count to detect integer overflow.
///
/// Rejects tiles that do not align with the expected
/// raster cell and tile boundaries.
///
/// <para>
/// HASHSET-BASED TILE VALIDATION
/// </para>
/// Uses separate HashSet collections containing row
/// and column coordinate tuples to track DSM and DTM
/// tile positions.
///
/// Detects duplicate tile locations through hash-based
/// membership operations with expected O(1) complexity.
///
/// Uses set equality to verify that DSM and DTM layers
/// contain identical spatial tile positions.
///
/// Ensures that the resulting elevation layers share
/// a consistent spatial tile arrangement.
///
/// <para>
/// ROW-MAJOR ARRAY COPYING
/// </para>
/// Copies raster tile values into the corresponding
/// positions of the destination elevation arrays.
///
/// Uses Array.Copy to transfer complete raster rows
/// instead of individually assigning every cell.
///
/// Preserves the original spatial ordering and alignment
/// of the supplied elevation measurements.
///
/// Does not perform raster resampling, interpolation,
/// coordinate transformation, or elevation modification.
///
/// <para>
/// SHARED MEMORY INITIALIZATION
/// </para>
/// Consolidates the supplied raster tiles into a single
/// shared elevation data pool in application memory (RAM).
///
/// Transfers the resulting array references to RasterGrid
/// without performing another complete array copy.
///
/// The resulting grid can be reused by multiple POP
/// candidates and parallel LOS workers.
///
/// Raster construction requires copying source tile data
/// into the destination arrays once per grid build.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Let T represent the total number of supplied tiles,
/// P the number of destination raster cells, and
/// S the total number of source elevation values.
///
/// Spatial extent calculation: O(T).
/// Destination array initialization: O(P).
/// Tile position validation: expected O(T).
/// Raster value copying: O(S).
///
/// Overall expected time complexity: O(T + P + S).
/// Additional space complexity: O(P + T).
///
/// Peak memory consumption also includes the original
/// source tile arrays while grid construction is active.
///
/// <para>
/// DESIGN OBJECTIVE
/// </para>
/// Converts tiled raster data into a unified,
/// directly indexable in-memory representation.
///
/// Performs raster preparation before computationally
/// intensive LOS analysis to eliminate repeated tile
/// searches, database queries, and raster reconstruction
/// during candidate evaluation.
/// </remarks>
public sealed class RasterGridBuilder
{
    private const int Srid = 32636;

    private const double CellSize = 15.0;

    private const int TileSize = 64;

    public RasterGrid Build(
        List<DsmRasterTileDto> dsmTiles,
        List<DtmRasterTileDto> dtmTiles)
    {
        if (dsmTiles.Count == 0 ||
            dtmTiles.Count == 0)
        {
            throw new ArgumentException(
                "Raster tile listeleri boş olamaz.");
        }

        // 1. Ortak grid sınırlarını hesapla.

        double minX = double.PositiveInfinity;
        double minY = double.PositiveInfinity;

        double maxX = double.NegativeInfinity;
        double maxY = double.NegativeInfinity;

        foreach (var tile in dsmTiles)
        {
            UpdateBounds(
                tile.OriginX,
                tile.OriginY,
                tile.Width,
                tile.Height,
                ref minX,
                ref minY,
                ref maxX,
                ref maxY);
        }

        foreach (var tile in dtmTiles)
        {
            UpdateBounds(
                tile.OriginX,
                tile.OriginY,
                tile.Width,
                tile.Height,
                ref minX,
                ref minY,
                ref maxX,
                ref maxY);
        }

        // 2. Grid boyutlarını hesapla.

        int width = ToGridOffset(
            (maxX - minX) / CellSize);

        int height = ToGridOffset(
            (maxY - minY) / CellSize);

        int pixelCount = checked(width * height);

        // 3. Üç raster dizisini oluştur.

        float[] dsm = new float[pixelCount];

        float[] dsmP95 = new float[pixelCount];

        float[] dtm = new float[pixelCount];

        // 4. Başlangıçta bütün hücreler NoData.

        Array.Fill(dsm, float.NaN);

        Array.Fill(dsmP95, float.NaN);

        Array.Fill(dtm, float.NaN);

        // 5. DSM ve DSM P95 tile'larını yerleştir.

        var dsmPositions =
            new HashSet<(int Row, int Column)>();

        foreach (var tile in dsmTiles)
        {
            int startColumn = ToGridOffset(
                (tile.OriginX - minX) / CellSize);

            int startRow = ToGridOffset(
                (maxY - tile.OriginY) / CellSize);

            if (!dsmPositions.Add(
                (startRow, startColumn)))
            {
                throw new InvalidOperationException(
                    "Tekrarlanan DSM tile konumu.");
            }

            CopyTile(
                tile.DsmValues,
                dsm,
                tile.Width,
                tile.Height,
                width,
                height,
                startRow,
                startColumn);

            CopyTile(
                tile.DsmP95Values,
                dsmP95,
                tile.Width,
                tile.Height,
                width,
                height,
                startRow,
                startColumn);
        }

        // 6. DTM tile'larını yerleştir.

        var dtmPositions =
            new HashSet<(int Row, int Column)>();

        foreach (var tile in dtmTiles)
        {
            int startColumn = ToGridOffset(
                (tile.OriginX - minX) / CellSize);

            int startRow = ToGridOffset(
                (maxY - tile.OriginY) / CellSize);

            if (!dtmPositions.Add(
                (startRow, startColumn)))
            {
                throw new InvalidOperationException(
                    "Tekrarlanan DTM tile konumu.");
            }

            CopyTile(
                tile.DtmValues,
                dtm,
                tile.Width,
                tile.Height,
                width,
                height,
                startRow,
                startColumn);
        }

        // 7. DSM ve DTM tile konumlarını doğrula.

        if (!dsmPositions.SetEquals(dtmPositions))
        {
            throw new InvalidOperationException(
                "DSM ve DTM tile konumları eşleşmiyor.");
        }

        // 8. RasterGrid nesnesini oluştur.

        return new RasterGrid(
            Srid,
            minX,
            maxY,
            CellSize,
            width,
            height,
            dsm,
            dsmP95,
            dtm);
    }

    private static void UpdateBounds(
        double originX,
        double originY,
        int width,
        int height,
        ref double minX,
        ref double minY,
        ref double maxX,
        ref double maxY)
    {
        if (!double.IsFinite(originX) ||
            !double.IsFinite(originY))
        {
            throw new ArgumentException(
                "Geçersiz tile koordinatları.");
        }

        if (width != TileSize ||
            height != TileSize)
        {
            throw new ArgumentException(
                "Geçersiz tile boyutu.");
        }

        minX = Math.Min(minX, originX);

        minY = Math.Min(
            minY,
            originY - height * CellSize);

        maxX = Math.Max(
            maxX,
            originX + width * CellSize);

        maxY = Math.Max(maxY, originY);
    }

    private static int ToGridOffset(double value)
    {
        double rounded = Math.Round(value);

        if (!double.IsFinite(value) ||
            Math.Abs(value - rounded) > 0.000001 ||
            rounded < 0 ||
            rounded > int.MaxValue)
        {
            throw new InvalidOperationException(
                "Raster grid hizalama hatası.");
        }

        return (int)rounded;
    }

    private static void CopyTile(
        float[] source,
        float[] destination,
        int tileWidth,
        int tileHeight,
        int gridWidth,
        int gridHeight,
        int startRow,
        int startColumn)
    {
        if (source.Length != tileWidth * tileHeight)
        {
            throw new ArgumentException(
                "Tile dizi boyutu hatalı.");
        }

        if (startRow < 0 ||
            startColumn < 0 ||
            startRow > gridHeight - tileHeight ||
            startColumn > gridWidth - tileWidth)
        {
            throw new ArgumentException(
                "Tile grid sınırları dışında.");
        }

        if (startRow % TileSize != 0 ||
            startColumn % TileSize != 0)
        {
            throw new InvalidOperationException(
                "Tile grid ile hizalanmamış.");
        }

        for (int row = 0; row < tileHeight; row++)
        {
            int sourceIndex = row * tileWidth;

            int destinationIndex =
                (startRow + row) * gridWidth
                + startColumn;

            Array.Copy(
                source,
                sourceIndex,
                destination,
                destinationIndex,
                tileWidth);
        }
    }
}