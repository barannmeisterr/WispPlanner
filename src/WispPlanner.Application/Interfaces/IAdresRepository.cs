
using WispPlanner.Application.DTOs.Adres;

namespace WispPlanner.Application.Interfaces;
/// <summary>
/// Defines the repository contract for retrieving
/// hierarchical geographical address information.
/// </summary>
/// <remarks>
/// Provides asynchronous access to provinces, districts,
/// neighborhoods, roads, and building records.
///
/// Supports hierarchical address filtering through
/// administrative identifiers.
///
/// Supports paginated building retrieval to limit
/// data transfer and memory consumption.
///
/// Abstracts address persistence operations from the
/// application layer, allowing data retrieval mechanisms
/// to evolve independently of application logic.
/// </remarks>
public interface IAdresRepository
{
    // gets all cities
    Task<List<IlDto>> GetIllerAsync();

    // gets all districts of selected city
    Task<List<IlceDto>> GetIlcelerAsync(Guid ilId);

    // gets all neighbooors of selected district
    Task<List<MahalleDto>> GetMahallelerAsync(Guid ilceId);

    // gets all roads of selected neighboor
    Task<List<YolDto>> GetYollarAsync(Guid mahalleId);

    // gets all buildings of selected road
    Task<List<BinaDto>> GetBinalarAsync(
        Guid mahalleId,
        Guid yolId,
        int page,
        int pageSize);
}
