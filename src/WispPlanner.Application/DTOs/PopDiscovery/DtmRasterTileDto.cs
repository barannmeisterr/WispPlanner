using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WispPlanner.Application.DTOs.PopDiscovery
{
    /// <summary>
    /// Represents a raster tile containing Digital Terrain Model
    /// (DTM) elevation measurements.
    /// </summary>
    /// <remarks>
    /// Contains the raster tile identifier, spatial origin,
    /// dimensions, and terrain elevation values.
    ///
    /// Stores elevation measurements in a one-dimensional
    /// single-precision floating-point array.
    ///
    /// Represents GEM-15 terrain data with a spatial resolution
    /// of 15 meters and dimensions of 64 x 64 cells.
    ///
    /// Used by RasterGridBuilder to integrate terrain elevations
    /// into the shared in-memory raster grid.
    ///
    /// DTM measurements represent estimated bare-earth elevations
    /// rather than building or vegetation surface heights.
    /// </remarks>
    public class DtmRasterTileDto
    {
        public int Rid { get; set; }

        public double OriginX { get; set; }

        public double OriginY { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public float[] DtmValues { get; set; }
            = Array.Empty<float>();
    }
}
