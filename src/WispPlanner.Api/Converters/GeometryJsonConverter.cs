
using System.Text.Json;
using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;

namespace WispPlanner.Api.Converters;
/// <summary>
/// Provides bidirectional JSON conversion between
/// NetTopologySuite geometry objects and GeoJSON
/// representations using System.Text.Json.
/// </summary>
/// <remarks>
/// <para>
/// DESERIALIZATION
/// </para>
/// Converts incoming GeoJSON payloads into NetTopologySuite
/// Geometry instances using GeoJsonReader.
///
/// <para>
/// SERIALIZATION
/// </para>
/// Converts spatial geometry objects into GeoJSON using
/// GeoJsonWriter and writes the resulting JSON structure
/// directly into the HTTP serialization output.
///
/// Prevents GeoJSON objects from being serialized as
/// escaped JSON strings.
///
/// <para>
/// MEMORY MANAGEMENT
/// </para>
/// Uses temporary JsonDocument instances during
/// serialization and deserialization.
///
/// Ensures deterministic disposal of temporary JSON
/// documents through using declarations.
///
/// Reuses GeoJsonReader and GeoJsonWriter instances
/// throughout the converter's lifetime.
///
/// <para>
/// ARCHITECTURAL RESPONSIBILITY
/// </para>
/// Bridges the application's spatial data model and
/// the API's JSON serialization infrastructure.
///
/// Supports geographical data exchange between the
/// backend and GeoJSON-compatible mapping clients.
///
/// Does not perform coordinate transformations,
/// explicit SRID validation, or spatial analysis.
///
/// <para>
/// COMPUTATIONAL COMPLEXITY
/// </para>
/// Let N represent the size of the GeoJSON payload.
///
/// Time complexity: O(N).
/// Auxiliary space complexity: O(N).
///
/// Uses intermediate JSON strings and document instances;
/// therefore, conversion is not a zero-copy operation.
/// </remarks>
public class GeometryJsonConverter : JsonConverter<Geometry>
{
    private readonly GeoJsonWriter _writer = new();
    private readonly GeoJsonReader _reader = new();

    public override Geometry? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);

        string json = document.RootElement.GetRawText();

        return _reader.Read<Geometry>(json);
    }

    public override void Write(
        Utf8JsonWriter writer,
        Geometry value,
        JsonSerializerOptions options)
    {
        string geoJson = _writer.Write(value);

        using var document = JsonDocument.Parse(geoJson);

        document.RootElement.WriteTo(writer);
    }
}
