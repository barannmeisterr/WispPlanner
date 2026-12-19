namespace WispPlanner.Application.DataStructures.Raster
{
    /// <summary>
    /// Provides a lightweight, zero-copy spatial view over
    /// a shared RasterGrid for candidate-specific geographical
    /// analysis within a configurable search radius.
    /// </summary>
    /// <remarks>
    /// <para>
    /// ZERO-COPY MEMORY ARCHITECTURE
    /// </para>
    /// Retains a reference to the underlying RasterGrid
    /// without allocating or copying elevation arrays.
    ///
    /// Multiple POP candidates can maintain independent
    /// spatial views while accessing the same shared
    /// elevation data pool in application memory.
    ///
    /// Stores only candidate-specific coordinates, radius,
    /// and raster boundary indices.
    ///
    /// This approach avoids duplicating raster data for
    /// individual POP candidates or parallel LOS workers.
    ///
    /// <para>
    /// CANDIDATE-SPECIFIC SPATIAL WINDOW
    /// </para>
    /// Calculates a rectangular raster window surrounding
    /// the supplied center coordinates and analysis radius.
    ///
    /// Uses a default analysis radius of 3000 meters.
    ///
    /// Converts the geographical window boundaries into
    /// minimum and maximum raster row and column indices.
    ///
    /// Clamps calculated indices to the underlying grid
    /// boundaries to prevent out-of-range raster access.
    ///
    /// <para>
    /// RECTANGULAR AND CIRCULAR CONTAINMENT
    /// </para>
    /// Distinguishes between rectangular raster containment
    /// and circular geographical radius containment.
    ///
    /// Contains checks whether a coordinate belongs to
    /// the cell-aligned rectangular raster window.
    ///
    /// IsWithinRadius evaluates circular containment using
    /// squared Euclidean distance:
    ///
    /// dx * dx + dy * dy &lt;= Radius * Radius.
    ///
    /// Avoids unnecessary square-root calculations during
    /// radius validation.
    ///
    /// Rectangular containment does not automatically
    /// enforce circular radius containment.
    ///
    /// <para>
    /// GLOBAL RASTER INDEXING
    /// </para>
    /// Converts coordinates within the spatial view into
    /// global indices of the underlying RasterGrid.
    ///
    /// Retrieves DSM, DSM P95, and DTM values directly
    /// from the shared elevation arrays.
    ///
    /// Does not construct local raster arrays or maintain
    /// duplicate elevation measurements.
    ///
    /// Returns float.NaN for elevation requests outside
    /// the spatial view.
    ///
    /// <para>
    /// PARALLEL EXECUTION SUPPORT
    /// </para>
    /// Allows independent LOS workers to reuse the same
    /// candidate-specific raster view.
    ///
    /// Supports concurrent read operations without explicit
    /// locking, provided the underlying raster arrays
    /// remain unchanged during analysis.
    ///
    /// Does not independently implement thread scheduling
    /// or parallel execution.
    ///
    /// <para>
    /// COMPUTATIONAL COMPLEXITY
    /// </para>
    /// View construction: O(1).
    /// Rectangular containment: O(1).
    /// Circular radius containment: O(1).
    /// Global raster index retrieval: O(1).
    /// Elevation retrieval: O(1).
    /// Additional space complexity per view: O(1).
    ///
    /// The memory required by a view is independent of
    /// its geographical extent and raster pixel count.
    ///
    /// <para>
    /// DESIGN OBJECTIVE
    /// </para>
    /// Provides candidate-specific raster access while
    /// preserving a centralized shared-memory architecture.
    ///
    /// Reduces memory consumption and initialization
    /// overhead during multi-candidate LOS analysis
    /// by eliminating unnecessary raster duplication.
    /// </remarks>
    public sealed class RasterGridView
    {
        private readonly RasterGrid _grid;

        public double CenterX { get; }

        public double CenterY { get; }

        public double Radius { get; }

        public int MinCol { get; }

        public int MaxCol { get; }

        public int MinRow { get; }

        public int MaxRow { get; }

        public int Width => MaxCol - MinCol + 1;

        public int Height => MaxRow - MinRow + 1;

        public int PixelCount => Width * Height;

        public int Srid => _grid.Srid;

        public double CellSize => _grid.CellSize;

        public double OriginX =>
            _grid.OriginX + MinCol * CellSize;

        public double OriginY =>
            _grid.OriginY - MinRow * CellSize;

        public RasterGridView(
            RasterGrid grid,
            double centerX,
            double centerY,
            double radius = 3000.0)
        {
            ArgumentNullException.ThrowIfNull(grid);

            if (!double.IsFinite(centerX) ||
                !double.IsFinite(centerY))
            {
                throw new ArgumentException(
                    "Invalid center coordinates.");
            }

            if (!double.IsFinite(radius) || radius <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(radius));
            }

            if (!grid.Contains(centerX, centerY))
            {
                throw new ArgumentException(
                    "Center is outside the raster grid.");
            }

            _grid = grid;

            CenterX = centerX;
            CenterY = centerY;
            Radius = radius;

            MinCol = (int)Math.Clamp(
                Math.Floor(
                    (centerX - radius - grid.OriginX)
                    / grid.CellSize),
                0,
                grid.Width - 1);

            MaxCol = (int)Math.Clamp(
                Math.Floor(
                    (centerX + radius - grid.OriginX)
                    / grid.CellSize),
                0,
                grid.Width - 1);

            MinRow = (int)Math.Clamp(
                Math.Floor(
                    (grid.OriginY - (centerY + radius))
                    / grid.CellSize),
                0,
                grid.Height - 1);

            MaxRow = (int)Math.Clamp(
                Math.Floor(
                    (grid.OriginY - (centerY - radius))
                    / grid.CellSize),
                0,
                grid.Height - 1);
        }

        public bool Contains(double x, double y)
        {
            if (!double.IsFinite(x) ||
                !double.IsFinite(y))
            {
                return false;
            }

            return x >= OriginX &&
                   x < OriginX + Width * CellSize &&
                   y <= OriginY &&
                   y > OriginY - Height * CellSize;
        }

        public bool IsWithinRadius(double x, double y)
        {
            double dx = x - CenterX;
            double dy = y - CenterY;

            return dx * dx + dy * dy <= Radius * Radius;
        }

        public int GetGlobalIndex(double x, double y)
        {
            if (!Contains(x, y))
            {
                return -1;
            }

            return _grid.GetIndex(x, y);
        }

        public float GetDsm(double x, double y)
        {
            int index = GetGlobalIndex(x, y);

            return index >= 0
                ? _grid.Dsm[index]
                : float.NaN;
        }

        public float GetDsmP95(double x, double y)
        {
            int index = GetGlobalIndex(x, y);

            return index >= 0
                ? _grid.DsmP95[index]
                : float.NaN;
        }

        public float GetDtm(double x, double y)
        {
            int index = GetGlobalIndex(x, y);

            return index >= 0
                ? _grid.Dtm[index]
                : float.NaN;
        }
    }
}