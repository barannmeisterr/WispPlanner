namespace WispPlanner.Application.Algorithms.Los
{
    /// <summary>
    /// Defines the possible geometric visibility classifications
    /// produced by a line-of-sight evaluation.
    /// </summary>
    /// <remarks>
    /// <para>
    /// UNKNOWN
    /// </para>
    /// Indicates that a definitive visibility determination
    /// cannot be established using the available spatial
    /// and elevation information.
    ///
    /// May result from missing raster measurements, invalid
    /// coordinates, unavailable endpoint elevations,
    /// insufficient intermediate sampling information,
    /// or unsupported spatial configurations.
    ///
    /// Unknown visibility must not be interpreted as
    /// confirmed visibility or confirmed obstruction.
    ///
    /// <para>
    /// VISIBLE
    /// </para>
    /// Indicates that the evaluated intermediate surface
    /// samples do not obstruct the theoretical line
    /// connecting the source and target positions.
    ///
    /// Requires sufficient valid spatial and elevation
    /// information to support the visibility determination.
    ///
    /// Represents geometric visibility under the assumptions
    /// of the implemented LOS model.
    ///
    /// <para>
    /// BLOCKED
    /// </para>
    /// Indicates that at least one valid intermediate
    /// surface elevation intersects or exceeds the
    /// theoretical line of sight.
    ///
    /// A confirmed obstruction takes precedence over
    /// previously encountered missing intermediate
    /// elevation measurements.
    ///
    /// <para>
    /// REPRESENTATION
    /// </para>
    /// Uses a byte-based enumeration to represent
    /// visibility states through compact numerical values.
    ///
    /// The default numerical value corresponds to Unknown,
    /// preventing an uninitialized status value from being
    /// interpreted as confirmed visibility.
    ///
    /// Provides a consistent classification model across
    /// sequential LOS analysis, parallel LOS analysis,
    /// statistical aggregation, and POP optimization.
    ///
    /// <para>
    /// MODELING LIMITATIONS
    /// </para>
    /// These classifications describe geometric visibility
    /// rather than complete radio frequency link feasibility.
    ///
    /// A visible classification does not guarantee Fresnel
    /// zone clearance, sufficient received signal strength,
    /// antenna compatibility, or reliable wireless service.
    /// </remarks>
    public enum LosStatus : byte
    {
        Unknown = 0,

        Visible = 1,

        Blocked = 2
    }
}