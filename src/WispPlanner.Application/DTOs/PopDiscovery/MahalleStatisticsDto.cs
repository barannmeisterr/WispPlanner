using System.ComponentModel.DataAnnotations.Schema;

namespace WispPlanner.Application.DTOs.PopDiscovery
{
    /// <summary>
    /// Represents aggregated geographical, elevation,
    /// and building statistics for a selected neighborhood.
    /// </summary>
    /// <remarks>
    /// Contains minimum, maximum, and average DSM and DTM
    /// elevations, terrain elevation range, and terrain
    /// elevation standard deviation.
    ///
    /// Includes neighborhood surface area, total building count,
    /// and average, maximum, and median estimated building heights.
    ///
    /// Provides descriptive statistics for evaluating terrain
    /// characteristics, building distribution, and potential
    /// POP deployment suitability.
    ///
    /// Transfers aggregated analytical results without
    /// independently performing spatial or statistical calculations.
    /// </remarks>
    public sealed class MahalleStatisticsDto
    {
        [Column("ortalama_dsm_kotu")]
        public double? OrtalamaDsmKotu { get; set; }

        [Column("ortalama_dtm_kotu")]
        public double? OrtalamaDtmKotu { get; set; }

        [Column("ortalama_bina_yuksekligi")]
        public double? OrtalamaBinaYuksekligi { get; set; }

        [Column("arazi_kot_farki")]
        public double? AraziKotFarki { get; set; }

        [Column("minimum_dsm_kotu")]
        public double? MinimumDsmKotu { get; set; }

        [Column("maksimum_dsm_kotu")]
        public double? MaksimumDsmKotu { get; set; }

        [Column("minimum_dtm_kotu")]
        public double? MinimumDtmKotu { get; set; }

        [Column("maksimum_dtm_kotu")]
        public double? MaksimumDtmKotu { get; set; }

        [Column("mahalle_yuzolcumu_km2")]
        public double? MahalleYuzolcumuKm2 { get; set; }

        [Column("toplam_bina_sayisi")]
        public long ToplamBinaSayisi { get; set; }

        [Column("maksimum_bina_yuksekligi")]
        public double? MaksimumBinaYuksekligi { get; set; }

        [Column("ortanca_bina_yuksekligi")]
        public double? OrtancaBinaYuksekligi { get; set; }

        [Column("dtm_standart_sapmasi")]
        public double? DtmStandartSapmasi { get; set; }
    }
}