
namespace WispPlanner.Domain.Enums;
/// <summary>
/// Defines the property owner permission status of a POP candidate.
/// </summary>
/// <remarks>
/// Represents the progression of property access negotiations,
/// from initial contact to verbal or written permission,
/// including pending decisions and rejected requests.
///
/// Supports field survey management, property access tracking,
/// and administrative feasibility assessments before wireless
/// infrastructure installation.
///
/// Verbal and written permissions are represented separately
/// to distinguish different levels of authorization.
/// </remarks>
public enum MulkIzniDurumu
{
    Gorusulmedi = 0,
    GorusulduKararYok = 1,
    SozluIzinAlindi = 2,
    YaziliIzinAlindi = 3,

    Reddedildi = 4
}

