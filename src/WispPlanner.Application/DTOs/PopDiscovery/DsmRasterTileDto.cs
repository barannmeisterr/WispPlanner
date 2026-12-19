using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WispPlanner.Application.DTOs.PopDiscovery
{
    /// <summary>
    /// Represents a raster tile containing Digital Surface Model
    /// (DSM) and DSM P95 elevation measurements.
    /// </summary>
    /// <remarks>
    /// Contains the raster tile identifier, spatial origin,
    /// dimensions, and elevation arrays.
    ///
    /// Stores elevation values as single-precision floating-point
    /// arrays using row-major ordering.
    ///
    /// Represents GEM-15 raster tiles with a spatial resolution
    /// of 15 meters and dimensions of 64 x 64 cells.
    ///
    /// Used by RasterGridBuilder to construct the shared
    /// in-memory elevation grid required for LOS analysis.
    ///
    /// DSM P95 values provide the surface elevation estimates
    /// used during geometric visibility calculations.
    /// </remarks>
    public class DsmRasterTileDto
    {
        public int Rid { get; set; }

        public double OriginX { get; set; }

        public double OriginY { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public float[] DsmValues { get; set; }
            = Array.Empty<float>();

        public float[] DsmP95Values { get; set; }
            = Array.Empty<float>();
    }
}
