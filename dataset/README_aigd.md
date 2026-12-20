# Antalya Integrated Geospatial Database (AIGD)

**A province-scale PostgreSQL/PostGIS geospatial database integrating administrative boundaries, road networks, building address points, digital elevation models, derived terrain statistics, internet performance data, antenna patterns, and wireless infrastructure planning records for Antalya, Türkiye.**

| Dataset metadata | Value |
| --- | --- |
| Dataset name | Antalya Integrated Geospatial Database (AIGD) |
| Proposed release version | 1.0 |
| Author and database integrator | Arda Baran |
| Geographic scope | Antalya Province, Türkiye |
| Source database | `wisp_planner` |
| Database inspection timestamp | 2026-12-20 14:44:41.356612+03 (Türkiye time) |
| PostgreSQL | 18.6 |
| PostGIS / PostGIS Raster | 3.6.2 / 3.6.2 |
| Database encoding | UTF-8 |
| Database disk usage | 8,553,502,399 bytes (8.55 GB / 7.97 GiB) |
| Distribution format | PostgreSQL custom-format logical backup (`.backup`) |
| Building address records | 1,120,175 |
| Main elevation dataset | GEM-15 v1.1, 15 m |
| Geographic CRS | EPSG:4326 |
| Projected analysis CRS | EPSG:32636 |
| Related software | [WispPlanner](https://github.com/barannmeisterr/WispPlanner) |
| Dataset DOI | [10.5281/zenodo.25448449](https://doi.org/10.5281/zenodo.25448449) |

> **Scope:** AIGD documents the complete source database, not a reduced vector-data export. It retains the raster and vector datasets, relational definitions, auxiliary acquisition records, antenna library, internet performance data, and the original wireless-planning schema. The single POP candidate in the inspected database is a test record, not a production deployment.

## Table of Contents

- [1. Introduction](#1-introduction)
- [2. Dataset Objectives](#2-dataset-objectives)
- [3. Key Features](#3-key-features)
- [4. Geographical Coverage](#4-geographical-coverage)
- [5. Dataset Statistics](#5-dataset-statistics)
- [6. Data Sources and Provenance](#6-data-sources-and-provenance)
- [7. Data Acquisition Methodology](#7-data-acquisition-methodology)
- [8. Data Processing Pipeline](#8-data-processing-pipeline)
- [9. Database Architecture](#9-database-architecture)
- [10. Relational Database Schema](#10-relational-database-schema)
- [11. Vector Data Architecture](#11-vector-data-architecture)
- [12. Raster Data Architecture](#12-raster-data-architecture)
- [13. GEM-15 Elevation Data Integration](#13-gem-15-elevation-data-integration)
- [14. Building Elevation Precomputation](#14-building-elevation-precomputation)
- [15. Coordinate Reference Systems](#15-coordinate-reference-systems)
- [16. Internet Performance, Antenna and POP Data](#16-internet-performance-antenna-and-pop-data)
- [17. Spatial Indexing and Integrity Strategy](#17-spatial-indexing-and-integrity-strategy)
- [18. Database Storage Analysis](#18-database-storage-analysis)
- [19. Data Dictionary](#19-data-dictionary)
- [20. Data Quality and Validation](#20-data-quality-and-validation)
- [21. Dataset Distribution](#21-dataset-distribution)
- [22. Installation and Database Restoration](#22-installation-and-database-restoration)
- [23. Example SQL Queries](#23-example-sql-queries)
- [24. Potential Applications](#24-potential-applications)
- [25. Relationship to WispPlanner](#25-relationship-to-wispplanner)
- [26. Known Limitations](#26-known-limitations)
- [27. Version History](#27-version-history)
- [28. Citation](#28-citation)
- [29. Acknowledgments](#29-acknowledgments)
- [30. Author](#30-author)
- [31. License and Reuse](#31-license-and-reuse)
- [Appendix A. Complete Column Inventory](#appendix-a-complete-column-inventory)
- [Appendix B. Complete Constraint Inventory](#appendix-b-complete-constraint-inventory)
- [Appendix C. Complete Index Inventory](#appendix-c-complete-index-inventory)

## 1. Introduction

Antalya Integrated Geospatial Database (AIGD) is an independently integrated regional geospatial database developed to support large-scale spatial analysis, engineering applications, and reproducible data-driven research.

The database brings together administrative geography, street-level address relationships, building address coordinates, 15-meter elevation datasets, derived topographic indicators, spatially aggregated internet performance measurements, and wireless network planning data in a single relational spatial architecture.

AIGD was originally developed as the data foundation of WispPlanner, a C#/.NET-based geospatial wireless network planning and optimization system. The database was designed to support the identification of promising Point of Presence (POP) sites and the evaluation of Point-to-Multipoint (PTMP) network deployments. Its geospatial data infrastructure is also useful independently of that software.

Rather than distributing millions of disconnected coordinates or separate imagery files, AIGD integrates data using PostgreSQL, PostGIS and PostGIS Raster. It preserves administrative relationships, source attributes, coordinate reference systems, spatial indexes, elevation-derived building attributes and database-level integrity rules.

The term *integrated* refers to the combination of relational address data, vector geometries, raster tiles, derived data, and operational metadata. It does not imply that every real-world building, road, internet service or elevation cell has been independently surveyed or verified.

## 2. Dataset Objectives

- Provide a unified, queryable geospatial database for Antalya.
- Preserve province, district, neighborhood, road and building address relationships.
- Integrate spatial vector data with digital surface and terrain elevation models.
- Enable metric spatial calculations, neighborhood statistics and proximity queries.
- Make precomputed building elevation proxies available without repeating raster extraction for every application request.
- Retain acquisition-state information to document the data collection workflow.
- Support terrain-aware infrastructure research, visibility calculations, geospatial visualization and spatial database benchmarking.
- Preserve the database structure required by the original WispPlanner application.
- Facilitate reproducible analysis through a restorable PostgreSQL backup.

## 3. Key Features

- 1 province, 19 districts and 917 neighborhood records.
- 42,007 road records and 1,120,175 building address point records.
- Administrative Polygon and MultiPolygon geometries, road LineString and MultiLineString geometries, and building Point geometries.
- Hierarchical UUID identifiers and composite relational keys.
- Raw geometry and source metadata preserved in JSONB fields where available.
- 14 GEM-15 raster tables and 2 legacy elevation raster tables.
- 15 m GEM-15 projected cell spacing with 64 × 64 pixel tiles.
- Five DSM raster bands and separate DTM, nDSM and derived terrain raster layers.
- Precomputed GEM-15 elevation attributes for 1,117,916 building records.
- 4,193 internet performance records and a 917-row neighborhood materialized view.
- 51 imported antenna-pattern records.
- 42,924 completed acquisition tasks across the road and building workflows.
- 102 spatial and conventional indexes, all reported valid in the inspected index inventory.
- 292 recorded database constraints.
- Full column, constraint and index catalogs in the appendices.

## 4. Geographical Coverage

| Property | Value |
| --- | --- |
| Country | Türkiye |
| Province | Antalya |
| District records | 19 |
| Neighborhood records | 917 |
| Western boundary longitude | 29.26728° E |
| Eastern boundary longitude | 32.62739° E |
| Southern boundary latitude | 36.09284° N |
| Northern boundary latitude | 37.45755° N |
| Calculated area of stored province geometry | 20,586.715214 km² |

The extent and area are derived from the stored Antalya province geometry. The area is a database-derived geodesic measurement of the available administrative geometry, not an official statistical area and not a measurement of valid raster coverage.

The bounding box encloses the province geometry, including its irregular boundary. It should not be interpreted as the exact boundary itself.

## 5. Dataset Statistics

| Metric | Count |
| --- | ---: |
| Logical schemas in the inventory | 4 |
| Ordinary tables | 28 |
| Ordinary views | 4 |
| Materialized views | 1 |
| Sequences | 18 |
| Columns in table and materialized-view inventory | 237 |
| Constraints | 292 |
| Indexes | 102 |
| B-tree indexes | 74 |
| GiST indexes | 28 |
| Core administrative, road and building records | 1,163,119 |
| GEM-15 raster tiles | 322,796 |
| Legacy raster tiles | 1,668 |
| All raster tiles | 324,464 |
| GEM-15 raster bands across layer definitions | 18 |
| All raster bands across layer definitions | 20 |
| Cumulative raster band-cell positions | 1,805,064,466 |
| Building records with reported GEM-15 attribute coverage | 1,117,916 |

Counts are based on the supplied PostgreSQL inspection results. Database catalogs outside the four listed schemas are not part of these application-level object totals. Column counts exclude the four ordinary views. Raster band counts refer to the number of bands in the respective layer definitions, not the number of bands multiplied by tile count.

### 5.1 Complete Table and Materialized-View Inventory

| Relation | Kind | Rows | Columns | Constraints | Indexes | Role |
| --- | --- | --- | --- | --- | --- | --- |
| `public.iller` | Table | 1 | 5 | 3 | 2 | Province boundaries and metadata |
| `public.ilceler` | Table | 19 | 6 | 5 | 3 | District boundaries and province references |
| `public.mahalleler` | Table | 917 | 6 | 5 | 3 | Neighborhood boundaries and district references |
| `public.yollar` | Table | 42,007 | 6 | 5 | 4 | Road geometries and neighborhood references |
| `public.binalar` | Table | 1,120,175 | 30 | 8 | 28 | Building address points and elevation attributes |
| `public.bina_scraper_state` | Table | 42,007 | 8 | 9 | 2 | Building acquisition status by road |
| `public.yol_scraper_state` | Table | 917 | 7 | 8 | 2 | Road acquisition status by neighborhood |
| `public.internet_performans_analizi` | Table | 4,193 | 13 | 2 | 2 | Spatial internet performance records |
| `public.mahalle_internet_performansi` | Materialized view | 917 | 9 | 0 | 3 | Neighborhood performance materialized view |
| `public.spatial_ref_sys` | Table | 8,500 | 5 | 3 | 1 | Coordinate reference definitions |
| `public.pop_adaylari` | Table | 1 | 75 | 15 | 17 | Test POP candidate and analysis fields |
| `antenna_library.patterns` | Table | 51 | 15 | 17 | 2 | Antenna patterns and metadata |
| `ogr_system_tables.metadata` | Table | 0 | 4 | 4 | 1 | OGR auxiliary metadata |
| `terrain.dsm_antalya` | Table | 960 | 3 | 13 | 2 | Legacy surface elevation raster |
| `terrain.dtm_antalya` | Table | 708 | 3 | 13 | 2 | Legacy terrain elevation raster |
| `terrain.gem15_v11_dsm_antalya` | Table | 23,061 | 3 | 13 | 2 | Surface elevation (5 bands) |
| `terrain.gem15_v11_dtm_antalya` | Table | 23,061 | 3 | 13 | 2 | Bare-earth terrain elevation |
| `terrain.gem15_v11_aspect_antalya` | Table | 23,029 | 3 | 13 | 2 | Terrain aspect |
| `terrain.gem15_v11_slope_antalya` | Table | 23,029 | 3 | 13 | 2 | Terrain slope |
| `terrain.gem15_v11_ndsm_p95_antalya` | Table | 23,061 | 3 | 13 | 2 | Normalized P95 surface height |
| `terrain.gem15_v11_percentile_spread_antalya` | Table | 23,061 | 3 | 13 | 2 | Surface percentile spread |
| `terrain.gem15_v11_upper_deviation_antalya` | Table | 23,061 | 3 | 13 | 2 | Upper surface deviation |
| `terrain.gem15_v11_ndsm_antalya` | Table | 23,061 | 3 | 13 | 2 | Normalized surface height |
| `terrain.gem15_v11_ndsm_p50_antalya` | Table | 23,061 | 3 | 13 | 2 | Normalized P50 surface height |
| `terrain.gem15_v11_lower_deviation_antalya` | Table | 23,061 | 3 | 13 | 2 | Lower surface deviation |
| `terrain.gem15_v11_ndsm_p05_antalya` | Table | 23,061 | 3 | 13 | 2 | Normalized P05 surface height |
| `terrain.gem15_v11_hillshade_antalya` | Table | 23,029 | 3 | 13 | 2 | Relief visualization |
| `terrain.gem15_v11_anomaly_mask_antalya` | Table | 23,061 | 3 | 13 | 2 | Anomaly mask |
| `terrain.gem15_v11_nodata_mask_antalya` | Table | 23,099 | 3 | 13 | 2 | NoData mask |

## 6. Data Sources and Provenance

AIGD integrates datasets from several origins. The author is the database designer, integrator and processing-workflow developer; original data providers retain their respective attribution and rights.

| Data component | Source or provenance | Role |
| --- | --- | --- |
| Administrative boundaries and address hierarchy | TKGM MEGSIS Web API v3.1 | Province, district, neighborhood, road and address point records |
| GEM-15 v1.1 | Google Research, Earth Engine Climate and Sustainability publisher catalog | Main DSM, DTM and within-cell elevation statistics |
| Derived GEM-15 layers | Processing performed for AIGD/WispPlanner | nDSM, terrain derivatives, masks and deviation indicators |
| Legacy DSM | Earlier Copernicus GLO-30-based workflow | Retained historical surface elevation data |
| Legacy DTM | Earlier terrain-elevation workflow; exact product metadata not established by the inspection | Retained historical terrain elevation data |
| Internet performance | Imported spatial performance records; original provider, observation period and license require confirmation | Neighborhood-level performance analysis |
| Antenna radiation patterns | Imported manufacturer/source archives identified in pattern metadata | RF analysis and antenna optimization |
| POP candidate data | WispPlanner | Test candidate and persisted analysis schema |
| Spatial reference definitions | PostGIS installation | Coordinate system registration |
| Acquisition metadata | Custom acquisition workflow | Progress, status and error tracking |

### 6.1 Administrative and Address Data

The administrative hierarchy was acquired using the TKGM MEGSIS Web API, operated by Türkiye's General Directorate of Land Registry and Cadastre (Tapu ve Kadastro Genel Müdürlüğü).

The collection follows hierarchical identifiers provided by the source: province → district → neighborhood → road → building address record. Where supplied, geometries and source properties are retained alongside normalized relational identifiers.

The source website is [TKGM](https://www.tkgm.gov.tr/). The API origin used in the project is `cbsapi.tkgm.gov.tr`, under `/megsiswebapi.v3.1/api/`. Source accessibility does not by itself establish redistribution permission.

### 6.2 GEM-15 v1.1

The primary elevation dataset is Google's experimental GEM-15 v1.1 near-global surface and terrain elevation product. It provides gridded surface and terrain elevations with 15 m spacing, including sub-grid surface statistics.

- Catalog: [GEM-15 v1.1 on Google Earth Engine](https://developers.google.com/earth-engine/datasets/catalog/projects_climate-and-sustainability_assets_gem-15_v1_1)
- Collection ID: `projects/climate-and-sustainability/assets/gem-15_v1_1`
- Source elevation datum: EGM2008 (orthometric elevations in meters).
- AIGD horizontal projection: WGS 84 / UTM Zone 36N, EPSG:32636.
- Source license: CC BY 4.0 according to the provider's catalog.
- Required attribution: **This dataset is produced by Google**.
- Modifications in AIGD: regional extraction, database tiling and integration, derived height/terrain layers, and precomputed building-level sampling attributes.
- Reference: Batchu et al. (2026), [GEM-15 preprint, DOI: 10.31223/X55N75](https://doi.org/10.31223/X55N75).

GEM-15 is not an individual-building survey. Its elevations and derived heights are model estimates, and the accuracy varies with terrain, imagery, vegetation, and other source conditions.

### 6.3 Legacy Elevation Data

The `terrain.dsm_antalya` and `terrain.dtm_antalya` tables and corresponding older elevation fields remain in the full database for historical compatibility. These tables use a geographic grid at approximately one arc-second spacing. They are not the same raster product or resolution as GEM-15. The legacy DTM's exact product version and vertical datum should be verified before combining legacy and GEM-15 heights.

### 6.4 Internet Performance and Antenna Sources

The internet dataset includes download speed, upload speed, latency, number of tests, device counts and tile identifiers. The original provider, time window, exact meaning of auxiliary latency columns, and redistribution terms are not established by the database inventory.

The antenna library preserves manufacturer, model, polarization, input format, source archive, source member, angle mapping, sample semantics, technical specifications and radiation pattern samples. Pattern records are not necessarily unique antenna models.

These source-specific datasets must not be assumed to share the GEM-15 license.

## 7. Data Acquisition Methodology

Data acquisition was organized into hierarchical collection stages:

1. Acquire the Antalya province record and associated boundary.
2. Retrieve all district records associated with Antalya.
3. Retrieve neighborhood records for each district.
4. Retrieve roads for each neighborhood.
5. Retrieve building address points for each road.
6. Normalize identifiers, names and relational references.
7. Preserve original geometry/source metadata where present.
8. Store records and acquisition states in PostgreSQL.
9. Import elevation rasters into PostGIS Raster.
10. Derive elevation and terrain indicators and enrich building records.
11. Integrate internet performance and antenna data.
12. Add application-specific analysis tables, constraints and indexes.

Road collection is tracked in `public.yol_scraper_state`; building collection is tracked in `public.bina_scraper_state`. These tables preserve completion status, attempts, result counts, optional error details and timestamps, allowing interrupted workflows to be resumed without restarting every task.

| Acquisition workflow | Completed tasks | Recorded attempts | Result records |
| --- | ---: | ---: | ---: |
| Neighborhood-to-road acquisition | 917 | 917 | 42,007 |
| Road-to-building acquisition | 42,007 | 42,008 | 1,120,175 |
| Combined | 42,924 | 42,925 | 1,162,182 |

Completion describes the status of the recorded acquisition jobs. It is not proof of exhaustive real-world coverage or currentness.

## 8. Data Processing Pipeline

```mermaid
flowchart TD
    A["Administrative and building address data"] --> B["Hierarchical acquisition and normalization"]
    B --> C["Vector data and acquisition-state tables"]
    D["GEM-15 DSM / DTM"] --> E["Regional raster extraction and metric grid integration"]
    E --> F["PostGIS Raster tiles"]
    F --> G["Derived terrain and normalized elevation layers"]
    C --> H["Building elevation precomputation"]
    G --> H
    I["Internet performance records"] --> J["Neighborhood performance aggregation"]
    K["Antenna pattern sources"] --> L["Antenna pattern library"]
    C --> M[("AIGD PostgreSQL / PostGIS")]
    F --> M
    G --> M
    H --> M
    J --> M
    L --> M
    M --> N["Geospatial queries and applications"]
    M --> O["WispPlanner analysis and POP candidate persistence"]
    M --> P["Full logical database backup"]
```

The pipeline separates original address geometries from raster-derived sample locations. This preserves source positions while allowing spatial analysis to use a representative nearby elevation sample.

Derived data are stored in the database so that applications can reuse results rather than recalculate the original preprocessing for every request.

## 9. Database Architecture

### 9.1 Environment and Extensions

| Component | Inspected version | Schema |
| --- | --- | --- |
| PostgreSQL | 18.6 | Database engine |
| PL/pgSQL (`plpgsql`) | 1.0 | `pg_catalog` |
| PL/Python (`plpython3u`) | 1.0 | `pg_catalog` |
| PostGIS (`postgis`) | 3.6.2 | `public` |
| PostGIS Raster (`postgis_raster`) | 3.6.2 | `public` |

### 9.2 Schema Organization

| Schema | Ordinary tables | Views | Materialized views | Indexes | Sequences |
| --- | ---: | ---: | ---: | ---: | ---: |
| `public` | 10 | 4 | 1 | 67 | 1 |
| `terrain` | 16 | 0 | 0 | 32 | 16 |
| `antenna_library` | 1 | 0 | 0 | 2 | 0 |
| `ogr_system_tables` | 1 | 0 | 0 | 1 | 1 |
| **Total** | **28** | **4** | **1** | **102** | **18** |

- **public**: Core address hierarchy, building attributes, internet performance, acquisition status, POP candidates and spatial reference definitions.
- **terrain**: Raster datasets and terrain-related database analysis routines.
- **antenna_library**: Antenna radiation patterns and associated metadata.
- **ogr_system_tables**: Auxiliary OGR metadata relation.

The supplied object counts establish four ordinary views but do not include their individual definitions. Inspection queries in this README allow these definitions, the function inventory and other programmatic database objects to be recovered from the restored database.

### 9.3 Logical Archive Scope

The requested distribution is a full logical backup of the source database, including application-owned relations, rows, schema definitions, indexes, constraints, sequences and database routines represented in the archive. Extension-provided objects are reconstructed using installed extensions during restoration.

A logical backup is not a physical clone of the PostgreSQL server or a backup of the entire PostgreSQL cluster. It does not bundle database-server software, extension binaries, operating-system libraries, Python packages or external files referenced by database functions.

## 10. Relational Database Schema

```mermaid
erDiagram
    ILLER ||--o{ ILCELER : contains
    ILCELER ||--o{ MAHALLELER : contains
    MAHALLELER ||--o{ YOLLAR : contains
    YOLLAR ||--o{ BINALAR : contains
    MAHALLELER ||--o| YOL_SCRAPER_STATE : tracks
    YOLLAR ||--o| BINA_SCRAPER_STATE : tracks
    MAHALLELER o|--o{ POP_ADAYLARI : relates
    YOLLAR o|--o{ POP_ADAYLARI : relates

    ILLER {
        uuid id PK
        string name
    }
    ILCELER {
        uuid id PK
        uuid il_id FK
        string name
    }
    MAHALLELER {
        uuid id PK
        uuid ilce_id FK
        string name
    }
    YOLLAR {
        uuid id PK
        uuid mahalle_id PK,FK
        string name
    }
    BINALAR {
        uuid id PK
        uuid yol_id PK,FK
        uuid mahalle_id PK,FK
        string name
    }
    YOL_SCRAPER_STATE {
        uuid mahalle_id PK,FK
        string status
    }
    BINA_SCRAPER_STATE {
        uuid yol_id PK,FK
        uuid mahalle_id PK,FK
        string status
    }
    POP_ADAYLARI {
        uuid id PK
        uuid yol_id FK
        uuid mahalle_id FK
        string name
    }
```

The diagram presents the address-related relations and does not represent every column or every independent database object. Composite references use both road and neighborhood identifiers, not road ID alone.

### 10.1 Primary and Foreign Keys

| Relation | Primary key or unique identifier |
| --- | --- |
| `public.iller` | `id` |
| `public.ilceler` | `id` |
| `public.mahalleler` | `id` |
| `public.yollar` | `(id, mahalle_id)` |
| `public.binalar` | `(id, yol_id, mahalle_id)` |
| `public.yol_scraper_state` | `mahalle_id` |
| `public.bina_scraper_state` | `(yol_id, mahalle_id)` |
| `public.pop_adaylari` | `id` |
| `public.internet_performans_analizi` | `id` |
| `public.spatial_ref_sys` | `srid` |
| `antenna_library.patterns` | `(pattern_sha256, manufacturer, model_name, polarization, source_member)` |
| Each of the 16 raster relations | `rid` |
| `ogr_system_tables.metadata` | Unique `(schema_name, table_name)`; no primary key in inventory |

| Referencing relation | Columns | Referenced relation | Referenced columns |
| --- | --- | --- | --- |
| `ilceler` | `il_id` | `iller` | `id` |
| `mahalleler` | `ilce_id` | `ilceler` | `id` |
| `yollar` | `mahalle_id` | `mahalleler` | `id` |
| `binalar` | `yol_id, mahalle_id` | `yollar` | `id, mahalle_id` |
| `bina_scraper_state` | `yol_id, mahalle_id` | `yollar` | `id, mahalle_id` |
| `yol_scraper_state` | `mahalle_id` | `mahalleler` | `id` |
| `pop_adaylari` | `mahalle_id` | `mahalleler` | `id` |
| `pop_adaylari` | `yol_id, mahalle_id` | `yollar` | `id, mahalle_id` |

The exact constraint definitions, including update/delete actions, appear in Appendix B.

## 11. Vector Data Architecture

### 11.1 Administrative and Road Geometry Types

| Relation | Actual geometry type | SRID | Record count |
| --- | --- | ---: | ---: |
| `iller` | MultiPolygon | 4326 | 1 |
| `ilceler` | Polygon | 4326 | 15 |
| `ilceler` | MultiPolygon | 4326 | 4 |
| `mahalleler` | Polygon | 4326 | 870 |
| `mahalleler` | MultiPolygon | 4326 | 46 |
| `mahalleler` | NULL | — | 1 |
| `yollar` | MultiLineString | 4326 | 36,936 |
| `yollar` | LineString | 4326 | 5,071 |
| `binalar` | Point | 4326 | 1,120,175 |

Core vector geometries are two-dimensional. Administrative and road relations use generic geometry column types where necessary to retain multiple geometry types.

### 11.2 Registered Geometry Columns

| Schema.Relation | Column | Declared type | SRID |
| --- | --- | --- | ---: |
| `public.binalar` | `geometry` | Point | 4326 |
| `public.binalar` | `gem15_sample_geometry` | Point | 4326 |
| `public.ilceler` | `geometry` | Geometry | 4326 |
| `public.iller` | `geometry` | Geometry | 4326 |
| `public.internet_performans_analizi` | `geom` | MultiPolygon | 4326 |
| `public.mahalle_internet_performansi` | `geometry` | Geometry | 4326 |
| `public.mahalleler` | `geometry` | Geometry | 4326 |
| `public.pop_adaylari` | `geometry` | Point | 4326 |
| `public.pop_adaylari` | `gem15_sample_geometry` | Point | 4326 |
| `public.pop_adaylari` | `geometry_utm` | Point | 32636 |
| `public.yollar` | `geometry` | Geometry | 4326 |

### 11.3 Building Address Points Versus Building Footprints

The building table stores address points rather than building footprint polygons or three-dimensional meshes. A single physical structure can be associated with multiple address records, or an address point can be offset from its rooftop.

Therefore:

- 1,120,175 is a record count, not a verified number of unique physical buildings.
- Building footprint area, roof dimensions, floor count and structural capacity cannot be derived directly from the stored Point geometry.
- Administrative membership based on a road/neighborhood key and membership based on polygon containment are distinct concepts.
- Spatial joins must select an appropriate predicate, such as `ST_Covers` for inclusive containment or `ST_Intersects` for intersection.

## 12. Raster Data Architecture

### 12.1 GEM-15 Grid

| Parameter | Value |
| --- | --- |
| Horizontal CRS | EPSG:32636 |
| Pixel spacing | 15 m × 15 m |
| X scale | +15 |
| Y scale | -15 |
| Standard tile dimensions | 64 columns × 64 rows |
| Cells per tile per band | 4,096 |
| Nominal tile width and height | 960 m × 960 m |
| Nominal tile footprint | 0.9216 km² |
| Float pixel type | `32BF` |
| Unsigned byte pixel type | `8BUI` |
| Storage | In-database for all recorded bands |
| Spatial index | GiST index on raster convex hull |
| Alignment flag | True within each registered raster relation |
| Regular blocking flag | False |

The negative Y scale indicates rows progress toward decreasing northing. Tiles share a registered per-table alignment; the supplied metadata does not independently demonstrate cross-table alignment for every pixel position.

### 12.2 Complete Raster Inventory

All table names in this inventory belong to the `terrain` schema. Cell counts are stored cell positions, including missing data.

| Table | Tiles | Bands | Pixel type | NoData | Cells per band | Band-cell positions | Meaning |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_dsm_antalya` | 23,061 | 5 | 32BF | `NaN` | 94,457,856 | 472,289,280 | Surface elevation (5 bands) |
| `gem15_v11_dtm_antalya` | 23,061 | 1 | 32BF | `NaN` | 94,457,856 | 94,457,856 | Bare-earth terrain elevation |
| `gem15_v11_aspect_antalya` | 23,029 | 1 | 32BF | `-9999` | 94,326,784 | 94,326,784 | Terrain aspect |
| `gem15_v11_slope_antalya` | 23,029 | 1 | 32BF | `-9999` | 94,326,784 | 94,326,784 | Terrain slope |
| `gem15_v11_ndsm_p95_antalya` | 23,061 | 1 | 32BF | `NaN` | 94,457,856 | 94,457,856 | Normalized P95 surface height |
| `gem15_v11_percentile_spread_antalya` | 23,061 | 1 | 32BF | `NaN` | 94,457,856 | 94,457,856 | Surface percentile spread |
| `gem15_v11_upper_deviation_antalya` | 23,061 | 1 | 32BF | `NaN` | 94,457,856 | 94,457,856 | Upper surface deviation |
| `gem15_v11_ndsm_antalya` | 23,061 | 1 | 32BF | `NaN` | 94,457,856 | 94,457,856 | Normalized surface height |
| `gem15_v11_ndsm_p50_antalya` | 23,061 | 1 | 32BF | `NaN` | 94,457,856 | 94,457,856 | Normalized P50 surface height |
| `gem15_v11_lower_deviation_antalya` | 23,061 | 1 | 32BF | `NaN` | 94,457,856 | 94,457,856 | Lower surface deviation |
| `gem15_v11_ndsm_p05_antalya` | 23,061 | 1 | 32BF | `NaN` | 94,457,856 | 94,457,856 | Normalized P05 surface height |
| `gem15_v11_hillshade_antalya` | 23,029 | 1 | 8BUI | `0` | 94,326,784 | 94,326,784 | Relief visualization |
| `gem15_v11_anomaly_mask_antalya` | 23,061 | 1 | 8BUI | `255` | 94,457,856 | 94,457,856 | Anomaly mask |
| `gem15_v11_nodata_mask_antalya` | 23,099 | 1 | 8BUI | `255` | 94,613,504 | 94,613,504 | NoData mask |
| `dsm_antalya` | 960 | 1 | 32BF | Undefined | 59,444,658 | 59,444,658 | Legacy DSM |
| `dtm_antalya` | 708 | 1 | 32BF | `3.40282346638529e+38` | 45,615,968 | 45,615,968 | Legacy DTM |

All 16 raster tables are registered with spatial indexes. The recorded raster-band NoData values are model- and layer-specific; they are not interchangeable. Numerical processing must distinguish missing values from valid zero or negative elevation.

### 12.3 DSM Band Layout

The five bands in the project's GEM-15 DSM raster represent:

| Band | Meaning | Units |
| --- | --- | --- |
| 1 | Mean digital surface elevation | m |
| 2 | DSM 5th percentile (P05) | m |
| 3 | DSM 50th percentile (P50) | m |
| 4 | DSM 95th percentile (P95) | m |
| 5 | DSM standard deviation | m |

The GEM-15 DTM raster stores bare-earth elevation in band 1. The percentile values describe variability inside a grid cell and are not statistical confidence bounds on a specific building's true height.

### 12.4 Legacy Raster Specifications

| Table | CRS | Scale (X, Y) | Nominal tile size | Bands | Pixel type | NoData |
| --- | --- | --- | --- | ---: | --- | --- |
| `terrain.dsm_antalya` | EPSG:4326 | +0.0002777778°, -0.0002777778° | 256 × 256 | 1 | 32BF | Not defined in metadata |
| `terrain.dtm_antalya` | EPSG:4326 | +0.0002777778°, -0.0002777778° | 256 × 256 | 1 | 32BF | 3.40282346638529e+38 |

Legacy edge tiles can have smaller actual dimensions. Cell spacing in degrees is not a constant distance in meters.

### 12.5 Raster Volume Interpretation

The 324,464 tile records represent 1,805,064,466 cumulative band-cell positions when the inspected tile dimensions and band counts are combined.

This number includes all raster layers, repeated coverage across layers, NoData positions, and possible padding. It is not a unique count of measured locations, valid elevations or land-covered pixels.

## 13. GEM-15 Elevation Data Integration

### 13.1 Surface, Terrain and Normalized Surface Height

- **DSM**: Models surface elevation, including terrain, buildings, vegetation and other objects.
- **DTM**: Models estimated bare-earth terrain elevation.
- **nDSM**: Represents the estimated difference between surface and ground elevations.

```text
nDSM = DSM - DTM
nDSM_P05 = DSM_P05 - DTM
nDSM_P50 = DSM_P50 - DTM
nDSM_P95 = DSM_P95 - DTM
```

The commonly used building height proxy in WispPlanner is `gem15_ndsm_p95`, while `gem15_dsm_p95` is a surface-elevation proxy.

### 13.2 Derived Terrain Layers

| Layer | Interpretation |
| --- | --- |
| `gem15_v11_ndsm_antalya` | Normalized mean surface height |
| `gem15_v11_ndsm_p05_antalya` | Normalized lower-percentile surface height |
| `gem15_v11_ndsm_p50_antalya` | Normalized median surface height |
| `gem15_v11_ndsm_p95_antalya` | Normalized upper-percentile surface height |
| `gem15_v11_percentile_spread_antalya` | Surface percentile spread, conceptually P95 − P05 |
| `gem15_v11_upper_deviation_antalya` | Upper surface deviation indicator, conceptually P95 − P50 |
| `gem15_v11_lower_deviation_antalya` | Lower surface deviation indicator, conceptually P50 − P05 |
| `gem15_v11_slope_antalya` | Terrain slope |
| `gem15_v11_aspect_antalya` | Terrain orientation |
| `gem15_v11_hillshade_antalya` | Relief shading for visualization |
| `gem15_v11_anomaly_mask_antalya` | Raster anomaly indicator mask |
| `gem15_v11_nodata_mask_antalya` | Missing-data indicator mask |

The formulas express the intended elevation relationships, not a verified reconstruction of all preprocessing decisions. Exact mask codes, anomaly thresholds, slope units and hillshade illumination parameters were not supplied in the catalog inspection; users should inspect the preprocessing code and raster values before relying on those semantics.

## 14. Building Elevation Precomputation

Building-level attributes were precomputed to avoid repeatedly sampling the elevation rasters during visibility analysis.

The workflow uses the original geographic building address point, evaluates nearby raster cells in a 3 × 3 neighborhood, and retains a representative sample selected using valid normalized P95 height estimates. The local selection is intended to reduce errors caused by address points located at entrances or away from roof centers.

```text
Illustrative 3 × 3 nDSM P95 neighborhood (m)

12.5   16.4   27.8*     * Selected height sample
11.2    8.1o  22.4      o Original center cell
 5.2    9.3   19.5

Cell spacing = 15 m
```

The original address location remains in `geometry`. The chosen elevation sampling location is stored in `gem15_sample_geometry`. Sampling offsets, original-center height and height gain are retained in the associated columns.

```text
Estimated height above ground = selected DSM P95 - selected DTM
Sampling height gain = selected nDSM P95 - center-cell nDSM P95
```

The source geometry and representative sample geometry must not be confused. The sample can correspond to another nearby structure or vegetation, especially in densely built areas or forests. Heights must be validated before physical installation or engineering decisions.

### 14.1 Precomputed Building Attributes

The database stores legacy DSM, DTM and estimated height fields and separate GEM-15 surface, terrain, percentile, deviation and sampling fields. Appendix A lists all 30 columns of the building table and all corresponding fields of the 75-column POP candidate table.

The building table does **not** contain a persisted `geometry_utm` column in the inspected inventory. Application queries can transform the selected geometry to EPSG:32636. The POP candidate table contains a separate nullable `geometry_utm` column.

## 15. Coordinate Reference Systems

| CRS | Coordinate units | Role |
| --- | --- | --- |
| EPSG:4326 — WGS 84 | Degrees | Administrative, road, address and source location geometry; legacy raster grid |
| EPSG:32636 — WGS 84 / UTM Zone 36N | Meters | GEM-15 rasters, projected sampling, spatial buffers and metric analysis |
| EPSG:3855 — EGM2008 height | Meters | Vertical datum described by the GEM-15 source |

The horizontal SRID stored in PostGIS does not itself encode the vertical reference for numeric raster elevations.

A longitude/latitude point should be constructed with longitude as X and latitude as Y:

```sql
SELECT ST_SetSRID(ST_MakePoint(30.70, 36.90), 4326);
```

For metric calculations, transform the geometry rather than assigning a different SRID:

```sql
SELECT ST_Transform(
    ST_SetSRID(ST_MakePoint(30.70, 36.90), 4326),
    32636
);
```

## 16. Internet Performance, Antenna and POP Data

### 16.1 Internet Performance

`public.internet_performans_analizi` contains 4,193 spatial performance records. The stored measures include average download/upload throughput in kilobits per second, latency in milliseconds, test/device counts and tile identifiers.

`public.mahalle_internet_performansi` is a materialized view with 917 neighborhood records containing aggregated download and upload rates in Mbps, latency, cell counts, and an estimated test-weight measure. The materialized view definition is preserved by the full logical archive. Retrieve it with `pg_get_viewdef` to inspect the exact calculation and weighting behavior.

A row in the materialized view does not imply that internet observations exist for the neighborhood. Missing measurements may remain NULL. Performance measurements do not directly identify fiber availability, individual subscriptions or infrastructure deficiencies.

### 16.2 Antenna Library

`antenna_library.patterns` contains 51 stored antenna-pattern records. Metadata describes the model, manufacturer, category, polarization, source archive, source member, format, sample count, quality, angle mapping and value semantics. Technical details and radiation pattern samples are stored in JSONB.

Pattern interpretation must respect the source's angular convention and whether values represent gain, loss, attenuation or another measure. The number of pattern records is not a count of independently verified or distinct antenna models.

### 16.3 POP Candidate Records

`public.pop_adaylari` contains one test record in the inspected snapshot. The table has 75 columns supporting:

- Candidate identity, type and structure classification.
- Address relationships and original/projected coordinates.
- Legacy and GEM-15 elevation fields.
- Measured structure height and antenna installation height.
- Electricity, property permission, backhaul and field-observation metadata.
- GDAL viewshed statistics.
- C# line-of-sight (LOS) statistics.
- Optimization ranks, performance measurements and sample counts.
- Analysis parameters, identifiers, run timestamps and execution mode.
- A scalar non-negative target-building count, rather than a persisted target-detail collection.

The test record is not evidence of a deployed or approved wireless infrastructure site. The dataset maintainer reports that it contains no personal information.

### 16.4 POP Enumeration Values

| Column | Application code mapping |
| --- | --- |
| `aday_turu` | 1 = POP site; 2 = central station; 3 = relay/intermediate site |
| `yapi_turu` | 1 = rooftop; 2 = pole; 3 = telecom tower; 4 = hill; 5 = mountain summit; 6 = industrial facility; 7 = water tank; 99 = other |
| `elektrik_durumu` | 0 = unknown; 1 = available/ready; 2 = available/new line required; 3 = unavailable but extendable; 4 = unavailable and not extendable |
| `mulk_izni_durumu` | 0 = not discussed; 1 = discussed/undecided; 2 = verbal permission; 3 = written permission; 4 = rejected |

These mappings originate from the WispPlanner application enums. They are not a claim that separate database CHECK constraints enforce every enum code.

## 17. Spatial Indexing and Integrity Strategy

### 17.1 Index Distribution

| Index access method | Count |
| --- | ---: |
| B-tree | 74 |
| GiST | 28 |
| Total | 102 |
| Reported valid | 102 |
| Total index storage | 1,259,479,040 bytes (approximately 1.17 GiB) |

The statistics come from the supplied index inventory. A valid index flag indicates PostgreSQL considers the index usable; it is not a substitute for a physical consistency check.

B-tree indexes support identifier lookups, relational joins, sorting and elevation-based filtering. GiST indexes support spatial searches and expression-based geography operations. Partial indexes restrict selected index entries to relevant valid or non-null records.

The building relation contains 28 indexes, including indexes for administrative identifiers, geometry and elevation-related filtering. The POP candidate relation contains 17 indexes. Each raster relation contains a primary-key B-tree index and a raster convex-hull GiST index.

Spatial queries should use index-compatible predicates and avoid transforming every indexed building geometry during initial filtering when an equivalent indexed predicate is available.

### 17.2 Constraints

| Constraint type | Count |
| --- | ---: |
| CHECK | 183 |
| NOT NULL | 73 |
| PRIMARY KEY | 27 |
| FOREIGN KEY | 8 |
| UNIQUE | 1 |
| Total | 292 |

The constraint inventory includes PostgreSQL 18 named NOT NULL constraints. The raster checks cover SRIDs, pixel scales, dimensional limits, band counts, pixel types, NoData definitions, in-database storage, alignment and maximum extent conditions.

Some raster extent constraints are represented as NOT VALID in the supplied definitions. Such constraints do not establish that all historical rows were validated. All definitions are reproduced in Appendix B without silently removing this distinction.

The complete index inventory, including names, access methods, uniqueness, validity, storage and index definitions, is reproduced in Appendix C.

## 18. Database Storage Analysis

Database disk usage was measured using PostgreSQL's database-size function:

```text
8,553,502,399 bytes
= 8.5535 decimal GB
= approximately 7.97 GiB
= 8157 MB in PostgreSQL pretty-size output
```

The figures include database storage overhead. The compressed logical backup size can differ substantially. No archive byte size, archive compression ratio or archive checksum was supplied.

### 18.1 Relation Storage

| Relation | Table bytes | Index bytes | Total bytes | PostgreSQL total |
| --- | --- | --- | --- | --- |
| `public.binalar` | 1,040,244,736 | 1,228,939,264 | 2,269,184,000 | 2164 MB |
| `terrain.gem15_v11_dsm_antalya` | 1,947,992,064 | 1,474,560 | 1,949,466,624 | 1859 MB |
| `terrain.gem15_v11_dtm_antalya` | 418,922,496 | 1,474,560 | 420,397,056 | 401 MB |
| `terrain.gem15_v11_aspect_antalya` | 418,258,944 | 1,458,176 | 419,717,120 | 400 MB |
| `terrain.gem15_v11_slope_antalya` | 418,250,752 | 1,458,176 | 419,708,928 | 400 MB |
| `terrain.gem15_v11_ndsm_p95_antalya` | 416,923,648 | 1,474,560 | 418,398,208 | 399 MB |
| `terrain.gem15_v11_percentile_spread_antalya` | 415,965,184 | 1,474,560 | 417,439,744 | 398 MB |
| `terrain.gem15_v11_upper_deviation_antalya` | 414,777,344 | 1,474,560 | 416,251,904 | 397 MB |
| `terrain.gem15_v11_ndsm_antalya` | 374,898,688 | 1,474,560 | 376,373,248 | 359 MB |
| `terrain.gem15_v11_ndsm_p50_antalya` | 370,573,312 | 1,474,560 | 372,047,872 | 355 MB |
| `terrain.gem15_v11_lower_deviation_antalya` | 368,656,384 | 1,474,560 | 370,130,944 | 353 MB |
| `terrain.gem15_v11_ndsm_p05_antalya` | 192,651,264 | 1,474,560 | 194,125,824 | 185 MB |
| `terrain.dtm_antalya` | 149,307,392 | 73,728 | 149,381,120 | 142 MB |
| `terrain.dsm_antalya` | 117,153,792 | 98,304 | 117,252,096 | 112 MB |
| `terrain.gem15_v11_hillshade_antalya` | 114,270,208 | 1,458,176 | 115,728,384 | 110 MB |
| `public.yollar` | 77,422,592 | 6,512,640 | 83,935,232 | 80 MB |
| `public.spatial_ref_sys` | 7,102,464 | 212,992 | 7,315,456 | 7144 kB |
| `public.bina_scraper_state` | 4,292,608 | 2,375,680 | 6,668,288 | 6512 kB |
| `terrain.gem15_v11_anomaly_mask_antalya` | 4,472,832 | 1,474,560 | 5,947,392 | 5808 kB |
| `terrain.gem15_v11_nodata_mask_antalya` | 4,292,608 | 1,466,368 | 5,758,976 | 5624 kB |
| `public.mahalleler` | 1,417,216 | 139,264 | 1,556,480 | 1520 kB |
| `public.internet_performans_analizi` | 1,187,840 | 303,104 | 1,490,944 | 1456 kB |
| `public.mahalle_internet_performansi` | 1,064,960 | 155,648 | 1,220,608 | 1192 kB |
| `antenna_library.patterns` | 425,984 | 32,768 | 458,752 | 448 kB |
| `public.pop_adaylari` | 16,384 | 253,952 | 270,336 | 264 kB |
| `public.ilceler` | 172,032 | 40,960 | 212,992 | 208 kB |
| `public.yol_scraper_state` | 114,688 | 73,728 | 188,416 | 184 kB |
| `public.iller` | 73,728 | 24,576 | 98,304 | 96 kB |
| `ogr_system_tables.metadata` | 16,384 | 16,384 | 32,768 | 32 kB |

Relation totals include each table's reported storage plus its indexes. Database disk size may also include catalog relations, auxiliary forks, and objects not represented in this table.

The largest vector table is `public.binalar`, with approximately 992 MB of relation storage and 1,172 MB of index storage (2,164 MB total in PostgreSQL output). The largest raster table is the five-band GEM-15 DSM dataset.

## 19. Data Dictionary

The full dictionary is provided in Appendix A. It reproduces all 237 inspected columns, including exact names, catalog-reported PostgreSQL types, nullability, defaults and a human-readable semantic description. The original catalog exports had no column comments; the descriptive explanations are documentation added for this README, not existing database comments.

Naming conventions use Turkish names for established address and planning concepts and English or mixed names for technical elevation fields:

| Turkish term | English meaning |
| --- | --- |
| `il` | Province |
| `ilce` | District |
| `mahalle` | Neighborhood |
| `yol` | Road/street |
| `bina` | Building/address record |
| `yukseklik` | Height/elevation |
| `aday` | Candidate |
| `performans` | Performance |

## 20. Data Quality and Validation

### 20.1 Vector Geometry Validation

| Relation | Total | NULL | Empty | Valid | Invalid |
| --- | ---: | ---: | ---: | ---: | ---: |
| `public.iller` | 1 | 0 | 0 | 1 | 0 |
| `public.ilceler` | 19 | 0 | 0 | 19 | 0 |
| `public.mahalleler` | 917 | 1 | 0 | 916 | 0 |
| `public.yollar` | 42,007 | 0 | 0 | 39,703 | 2,304 |
| `public.binalar` | 1,120,175 | 0 | 0 | 1,120,175 | 0 |
| **Total** | **1,163,119** | **1** | **0** | **1,160,814** | **2,304** |

Overall reported valid geometry coverage is approximately 99.8018% when all five core relation rows, including the one NULL record, are used as denominator. Road validity is approximately 94.5152%.

The invalid road records are retained in the complete snapshot. Geometry validity is not positional accuracy, address correctness, network connectivity, or proof of consistency with current conditions.

Spatial analysis should validate relevant input geometries and use `ST_MakeValid` on appropriate working copies when required. Do not overwrite the source geometry indiscriminately.

### 20.2 Acquisition Completeness

The inspected acquisition tables report all 917 road-acquisition tasks and 42,007 building-acquisition tasks as completed. The recorded attempt totals and row counts are shown in Section 7. A completed status refers to the recorded workflow, not an independent completeness audit.

### 20.3 Building Elevation Coverage

| Metric | Value |
| --- | ---: |
| Building address records | 1,120,175 |
| Reported populated `gem15_dsm` | 1,117,916 |
| Reported populated `gem15_dtm` | 1,117,916 |
| Reported populated `gem15_dsm_p95` | 1,117,916 |
| Reported populated `gem15_ndsm_p95` | 1,117,916 |
| Reported populated `gem15_sample_geometry` | 1,117,916 |
| Records lacking reported GEM-15 coverage | 2,259 |
| Negative P95 normalized heights reported | 0 |
| Zero P95 normalized heights reported | 1,016 |
| Positive P95 normalized heights reported | 1,116,900 |
| Reported attribute coverage | 99.7983% |

These counts reflect the database inspection, not measured building-height accuracy or an independent check of the complete intersection of all populated columns. A non-null elevation is not necessarily correct. Positive normalized elevation can include vegetation and mixed-cell effects.

### 20.4 Raster Validation

The raster metadata shows consistent registered SRIDs, expected band counts, declared pixel types, NoData markers and per-table alignment flags. Raster constraints and indexes remain in the snapshot.

Unique valid-pixel coverage, independent raster accuracy, overlap statistics, exact cross-layer alignment, all mask thresholds and a full local elevation-error assessment were not established by the supplied catalog results.

## 21. Dataset Distribution

The intended dataset distribution is a PostgreSQL custom-format backup. Use the archive filename published with the actual release; the example filename used below is `AIGD_v1.0.backup`.

| Distribution component | Purpose |
| --- | --- |
| PostgreSQL custom archive | Complete logical database snapshot |
| This README | Dataset description, schema, reproducibility and limitations |
| Release DOI | Persistent citation after repository publication |
| SHA-256 checksum | Integrity verification of the published archive, once calculated |

The archive filename is a proposed distribution convention. No download URL, DOI, compressed size or checksum is fabricated here. Once a release exists, identify its actual files and record their archive size and SHA-256 hash.

The original WispPlanner software is a related project, not a requirement for querying the database using SQL or GIS tools.

## 22. Installation and Database Restoration

### 22.1 Prerequisites

- PostgreSQL 18 (the source snapshot was inspected on version 18.6).
- Compatible PostGIS 3.6.2 and PostGIS Raster installation.
- PL/Python 3 support compatible with the installed PostgreSQL server.
- GDAL and NumPy in the Python runtime used by PL/Python for functions that depend on them.
- Sufficient free storage for data, index reconstruction, temporary files and write-ahead logs; the live database alone occupies approximately 8.55 GB.
- A database role authorized to create the database and required extensions.
- Optional: pgAdmin, QGIS and the WispPlanner application.

Extension installers and Python dependencies must be installed separately. Some functions may also depend on paths, external raster files or configuration from the source machine.

### 22.2 Inspect the Archive Before Restoring

Use a trusted archive and inspect its contents before executing database routines. A PostgreSQL restore can execute code embedded in a dump. Use an isolated database or test server for the first restoration.

From the PostgreSQL command-line tools (on Windows, open a terminal with the PostgreSQL `bin` directory on PATH):

```bash
pg_restore --list AIGD_v1.0.backup > archive_contents.txt
pg_restore --schema-only --file=schema_review.sql AIGD_v1.0.backup
```

Examine extension requirements, ownership references, schemas, function bodies and external dependencies. The supplied inspection is not a full function-body or backup-content audit.

### 22.3 Verify File Integrity

Compare the calculated hash with the checksum from the trusted release metadata.

Windows PowerShell:

```powershell
Get-FileHash -Algorithm SHA256 .\AIGD_v1.0.backup
```

Linux or Git Bash:

```bash
sha256sum AIGD_v1.0.backup
```

### 22.4 Create a Separate Database

```bash
createdb -h localhost -p 5432 -U postgres -T template0 -E UTF8 antalya_geospatial
```

Using a fresh database avoids mixing restored objects with existing application tables. Do not restore into an active WispPlanner database without a separate migration plan.

The full archive should create the archived extension registrations using the binaries already installed on the destination server. Check the archive's list before manually creating extension objects.

### 22.5 Restore the Archive

```bash
pg_restore -h localhost -p 5432 -U postgres -d antalya_geospatial --no-owner --no-privileges --no-tablespaces --exit-on-error --verbose AIGD_v1.0.backup
```

This example restores into a new database, uses the destination role for ownership instead of the original roles, omits archived ACL restoration and uses destination tablespaces. It does not restore cluster-level roles or passwords.

On a suitable machine, a custom-format archive can also be restored with `--jobs=4`. Parallel index construction and data loading require additional resources; benchmark the setting rather than assuming it is always faster.

### 22.6 pgAdmin Alternative

1. Create an empty database named `antalya_geospatial`.
2. Right-click the new database and choose **Restore**.
3. Select the PostgreSQL custom/archive format and the downloaded backup.
4. Restore all sections rather than selecting only schema or only data.
5. Review owner, privilege and tablespace options for the destination environment.
6. Start the restoration and review its complete process log.
7. Verify the restored object and row counts before using the dataset.

A materialized view can be repopulated from its source tables during archive restoration. Exact refreshed results depend on the preserved definition and restored source data.

### 22.7 Analyze and Validate

After successful restoration, refresh query-planner statistics:

```sql
ANALYZE VERBOSE;
```

Check server and extension versions:

```sql
SELECT current_database(), current_setting('server_version');

SELECT extname, extversion, extnamespace::regnamespace AS schema_name
FROM pg_extension
ORDER BY extname;
```

Compare row counts, geometry metadata, raster bands, constraints, index counts and representative query results with the published snapshot. Review any differences, warnings or failed routines.

For PostgreSQL restoration details, consult the official [pg_dump](https://www.postgresql.org/docs/18/app-pgdump.html), [pg_restore](https://www.postgresql.org/docs/18/app-pgrestore.html) and [PL/Python](https://www.postgresql.org/docs/18/plpython.html) documentation.

### 22.8 Recreating a Full Database Archive

If maintaining the source database, create a fresh full logical archive without schema/table exclusion filters:

```bash
pg_dump -h localhost -p 5432 -U postgres -Fc --verbose --file=AIGD_v1.0.backup wisp_planner
```

Custom format preserves the data and logical definitions needed for restoration without requiring INSERT statements for every record. It typically uses efficient bulk-data representations.

A separate globals backup is required for recreating cluster-level roles and tablespaces; such a file is not needed for the portable restoration example and should not be publicly distributed with account credentials or password hashes.

## 23. Example SQL Queries

The following examples illustrate how to inspect and query the database. They use the original schema and column names and have not been executed against a freshly restored distribution archive.

### 23.1 Core Dataset Counts

```sql
SELECT 'provinces' AS category, COUNT(*) AS records FROM public.iller
UNION ALL SELECT 'districts', COUNT(*) FROM public.ilceler
UNION ALL SELECT 'neighborhoods', COUNT(*) FROM public.mahalleler
UNION ALL SELECT 'roads', COUNT(*) FROM public.yollar
UNION ALL SELECT 'building addresses', COUNT(*) FROM public.binalar
ORDER BY category;
```

### 23.2 Administrative Hierarchy and Building Addresses

```sql
SELECT
    p.name AS province,
    d.name AS district,
    n.name AS neighborhood,
    r.name AS road,
    b.name AS building_address,
    ST_X(b.geometry) AS longitude,
    ST_Y(b.geometry) AS latitude
FROM public.binalar b
JOIN public.yollar r
    ON r.id = b.yol_id AND r.mahalle_id = b.mahalle_id
JOIN public.mahalleler n ON n.id = r.mahalle_id
JOIN public.ilceler d ON d.id = n.ilce_id
JOIN public.iller p ON p.id = d.il_id
LIMIT 100;
```

### 23.3 Building Counts and Height Statistics by Neighborhood

```sql
SELECT
    d.name AS district,
    n.name AS neighborhood,
    COUNT(b.id) AS building_address_count,
    AVG(b.gem15_ndsm_p95) FILTER (
        WHERE b.gem15_ndsm_p95 > 0
          AND b.gem15_ndsm_p95 < 'Infinity'::double precision
    ) AS mean_positive_estimated_height_m
FROM public.mahalleler n
JOIN public.ilceler d ON d.id = n.ilce_id
LEFT JOIN public.binalar b ON b.mahalle_id = n.id
GROUP BY d.id, d.name, n.id, n.name
ORDER BY building_address_count DESC;
```

This query uses relational membership based on `mahalle_id`, not geometric containment.

### 23.4 Spatial Membership Based on a Neighborhood Polygon

```sql
WITH neighborhood AS (
    SELECT ST_CollectionExtract(ST_MakeValid(geometry), 3) AS geom
    FROM public.mahalleler
    WHERE id = 'b9ce9d8a-5c19-46d5-ac62-50a5d2c0e89d'
      AND geometry IS NOT NULL
)
SELECT COUNT(*) AS covered_address_points
FROM public.binalar b
JOIN neighborhood n ON ST_Covers(n.geom, b.geometry);
```

Replace the neighborhood ID with the desired record. This query includes address points on the polygon boundary.

### 23.5 Nearby Building Addresses Within 3 km

```sql
WITH origin AS (
    SELECT ST_SetSRID(ST_MakePoint(30.70, 36.90), 4326) AS geom
)
SELECT
    b.id, b.name,
    ST_Distance(b.geometry::geography, o.geom::geography) AS distance_m,
    b.gem15_ndsm_p95 AS estimated_height_m
FROM public.binalar b
CROSS JOIN origin o
WHERE ST_DWithin(b.geometry::geography, o.geom::geography, 3000)
ORDER BY distance_m;
```

### 23.6 Tallest Eligible Address Records in a Neighborhood

```sql
SELECT id, yol_id, mahalle_id, name,
       gem15_ndsm_p95 AS estimated_height_m,
       gem15_dsm_p95 AS surface_elevation_m
FROM public.binalar
WHERE mahalle_id = 'b9ce9d8a-5c19-46d5-ac62-50a5d2c0e89d'
  AND gem15_ndsm_p95 >= 10
  AND gem15_ndsm_p95 < 'Infinity'::double precision
ORDER BY gem15_ndsm_p95 DESC, id, yol_id, mahalle_id
LIMIT 100;
```

Height-only selection is not the full WispPlanner POP discovery algorithm and does not establish actual wireless coverage.

### 23.7 Raster Metadata

```sql
SELECT
    r_table_schema, r_table_name, r_raster_column,
    srid, scale_x, scale_y, blocksize_x, blocksize_y,
    num_bands, pixel_types, nodata_values,
    same_alignment, regular_blocking, spatial_index, out_db
FROM public.raster_columns
WHERE r_table_schema = 'terrain'
ORDER BY r_table_name;
```

### 23.8 Sample GEM-15 DSM and DTM at a Point

```sql
WITH p AS (
    SELECT ST_Transform(
        ST_SetSRID(ST_MakePoint(30.70, 36.90), 4326), 32636
    ) AS geom
)
SELECT
    dsm.rid AS dsm_tile,
    dtm.rid AS dtm_tile,
    ST_Value(dsm.rast, 1, p.geom, true) AS dsm_m,
    ST_Value(dsm.rast, 4, p.geom, true) AS dsm_p95_m,
    ST_Value(dtm.rast, 1, p.geom, true) AS dtm_m,
    ST_Value(dsm.rast, 4, p.geom, true)
      - ST_Value(dtm.rast, 1, p.geom, true) AS ndsm_p95_m
FROM p
JOIN terrain.gem15_v11_dsm_antalya dsm
  ON ST_Intersects(ST_ConvexHull(dsm.rast), p.geom)
JOIN terrain.gem15_v11_dtm_antalya dtm
  ON ST_Intersects(ST_ConvexHull(dtm.rast), p.geom);
```

A point on a tile boundary may yield more than one candidate tile. Filter NULL/NaN samples and apply deterministic cell-selection rules in production code.

### 23.9 Neighborhood Polygon Elevation Statistics

```sql
WITH n AS MATERIALIZED (
    SELECT ST_Transform(
        ST_CollectionExtract(ST_MakeValid(geometry), 3),
        32636
    ) AS geom
    FROM public.mahalleler
    WHERE id = 'b9ce9d8a-5c19-46d5-ac62-50a5d2c0e89d'
      AND geometry IS NOT NULL
),
dsm AS (
    SELECT ST_SummaryStatsAgg(
        ST_Clip(r.rast, 1, n.geom, true), 1, true, 1.0
    ) AS stats
    FROM terrain.gem15_v11_dsm_antalya r
    CROSS JOIN n
    WHERE ST_Intersects(ST_ConvexHull(r.rast), n.geom)
),
dtm AS (
    SELECT ST_SummaryStatsAgg(
        ST_Clip(r.rast, 1, n.geom, true), 1, true, 1.0
    ) AS stats
    FROM terrain.gem15_v11_dtm_antalya r
    CROSS JOIN n
    WHERE ST_Intersects(ST_ConvexHull(r.rast), n.geom)
)
SELECT
    (dsm.stats).mean AS mean_dsm_m,
    (dsm.stats).min AS min_dsm_m,
    (dsm.stats).max AS max_dsm_m,
    (dtm.stats).mean AS mean_dtm_m,
    (dtm.stats).min AS min_dtm_m,
    (dtm.stats).max AS max_dtm_m,
    (dtm.stats).stddev AS dtm_std_m,
    (dtm.stats).max - (dtm.stats).min AS terrain_relief_m,
    ST_Area(n.geom) / 1000000.0 AS area_km2
FROM n CROSS JOIN dsm CROSS JOIN dtm;
```

Raster statistics are computed for clipped raster cells, not as averages of building-address elevation attributes. Respect each raster's NoData convention and verify finite statistics before use.

### 23.10 Internet Performance Ranking

```sql
SELECT mahalle_adi, ilce_id, download_mbps, upload_mbps,
       latency_ms, hucre_sayisi, tahmini_test_agirligi
FROM public.mahalle_internet_performansi
WHERE download_mbps IS NOT NULL
ORDER BY download_mbps ASC
LIMIT 20;
```

### 23.11 Antenna Pattern Metadata

```sql
SELECT manufacturer, model_name, polarization,
       antenna_category, source_format, sample_count,
       quality_status, angle_mapping, value_semantics
FROM antenna_library.patterns
ORDER BY manufacturer, model_name;
```

### 23.12 Geometry Validity and Missing Values

```sql
SELECT
    COUNT(*) AS total_records,
    COUNT(*) FILTER (WHERE geometry IS NULL) AS null_geometries,
    COUNT(*) FILTER (WHERE ST_IsEmpty(geometry)) AS empty_geometries,
    COUNT(*) FILTER (WHERE ST_IsValid(geometry)) AS valid_geometries,
    COUNT(*) FILTER (WHERE NOT ST_IsValid(geometry)) AS invalid_geometries
FROM public.yollar;
```

### 23.13 Inspect View Definitions and Function Inventory

```sql
SELECT schemaname, viewname, definition
FROM pg_views
WHERE schemaname IN ('public', 'terrain', 'antenna_library', 'ogr_system_tables')
ORDER BY schemaname, viewname;

SELECT schemaname, matviewname, definition
FROM pg_matviews
WHERE schemaname = 'public';

SELECT n.nspname AS schema_name, p.proname AS routine_name,
       pg_get_function_identity_arguments(p.oid) AS arguments,
       l.lanname AS language
FROM pg_proc p
JOIN pg_namespace n ON n.oid = p.pronamespace
JOIN pg_language l ON l.oid = p.prolang
WHERE n.nspname IN ('public', 'terrain', 'antenna_library', 'ogr_system_tables')
  AND p.prokind = 'f'
ORDER BY n.nspname, p.proname, arguments;
```

This inventory can include extension-supplied routines. Inspect `pg_get_functiondef(p.oid)` for an individual function when its exact definition is needed.

### 23.14 Inspect Database Size and Invalid Indexes

```sql
SELECT pg_database_size(current_database()) AS bytes,
       pg_size_pretty(pg_database_size(current_database())) AS displayed_size;

SELECT n.nspname AS schema_name, c.relname AS index_name
FROM pg_index i
JOIN pg_class c ON c.oid = i.indexrelid
JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE n.nspname IN ('public', 'terrain', 'antenna_library', 'ogr_system_tables')
  AND NOT i.indisvalid;
```

The second query is expected to return no rows if the inspected valid-index state is reproduced.

## 24. Potential Applications

- Geospatial database research and spatial query benchmarking.
- Administrative boundary visualization and address-hierarchy analysis.
- Spatial proximity, neighborhood containment and density studies.
- Terrain and elevation mapping.
- Estimated normalized surface-height analysis.
- Regional infrastructure feasibility assessment.
- Wireless POP site discovery, line-of-sight, viewshed and PTMP planning.
- Geometric sector orientation optimization and pattern-based RF modeling when used with the associated application.
- Neighborhood internet performance visualization.
- GIS education, spatial SQL exercises, and raster-vector analytical workflows.

These are potential applications of the integrated data, not guarantees of engineering or surveying suitability.

## 25. Relationship to WispPlanner

AIGD is the underlying data foundation of [WispPlanner](https://github.com/barannmeisterr/WispPlanner).

WispPlanner uses the administrative hierarchy, GEM-15 building attributes and raster tiles to select promising candidate buildings, evaluate terrain visibility and rank potential POP sites. Candidate discovery first reduces the search space using height and spacing criteria, then combines GDAL viewshed analysis with C# line-of-sight computations.

The application prepares a request-specific shared in-memory analysis context containing candidate records, target-building records, a raster grid and an STRtree spatial index. Zero-copy raster views allow candidates to reference the shared elevation arrays rather than duplicate the entire raster for every analysis. CPU-based parallel execution evaluates target visibility.

The database supports these algorithms through precomputed data, spatial indexes and database routines; the C# memory structures and runtime algorithms are part of WispPlanner, not persisted RAM objects inside the database backup.

The software also supports geometric sector configurations, RF antenna-pattern evaluation and field candidate management. Geometric visibility or modeled signal strength alone cannot guarantee real-world service reachability, throughput, permission, electrical access, or operational feasibility.

## 26. Known Limitations

1. Address points are not a verified inventory of distinct physical structures.
2. Original source coverage, collection dates and update cadence may differ across datasets.
3. One neighborhood has no stored geometry.
4. 2,304 road geometries were reported invalid.
5. 2,259 building records lack the reported GEM-15 attribute coverage.
6. A 15 m raster cell can include mixed terrain, roof and vegetation features.
7. Neighboring-cell sampling may select a different nearby rooftop or elevated object.
8. DSM/DTM estimates and percentile proxies are not physical height measurements.
9. Legacy raster product metadata and vertical reference require further verification.
10. NoData values and mask codes must be interpreted per raster layer.
11. The reported raster cell totals include repeated layers and potentially missing/padded cells.
12. Full cross-layer grid alignment and independently validated raster coverage were not established.
13. Internet performance records may be spatially or temporally biased; low performance does not automatically imply lack of infrastructure.
14. Antenna pattern records require correct interpretation of source sample conventions.
15. The POP table contains a test record, not a confirmed deployed POP network.
16. The full database contains operational schemas and auxiliary records that are not required for every standalone GIS use.
17. A backup may contain platform-specific function settings or references to external files; these dependencies are not included simply because the database was dumped.
18. The inventory documents the live source database at the stated inspection timestamp. Exact archive contents, compressed size, DOI and restoration success must be verified against the published file.
19. The authoritative source-provider licenses govern reuse and redistribution of their respective components.

## 27. Version History

| Version | Description |
| --- | --- |
| 1.0 (proposed initial release) | Full database snapshot including the administrative hierarchy, building address points, legacy and GEM-15 rasters, derived elevation attributes, internet performance, antenna library, acquisition metadata and POP candidate schema. |

Future release records should identify the archive checksum, date, source changes, schema modifications and known quality improvements. The inspection timestamp is not necessarily the release publication timestamp.

## 28. Citation

If using AIGD in research or engineering work, cite both the integrated database and the original data sources applicable to the analysis.

Suggested citation (update with the actual version-specific DOI after publication):

> Baran, A. (2026). *Antalya Integrated Geospatial Database (AIGD)* (Version 1.0) [Data set]. DOI to be assigned.

Suggested BibTeX template:

```bibtex
@dataset{baran2026aigd,
  author    = {Baran, Arda},
  title     = {Antalya Integrated Geospatial Database (AIGD)},
  year      = {2026},
  version   = {1.0},
  publisher = {Zenodo}
}
```

This is a citation template for the intended Zenodo publication, not evidence that Zenodo has already accepted the dataset. Add the real DOI, release URL and publication details when available.

For elevation-based work, additionally cite the GEM-15 source and its authors as described in Section 6.

## 29. Acknowledgments

- The original administrative/address data providers and TKGM MEGSIS infrastructure.
- Google Research and the GEM-15 elevation data contributors. **This dataset is produced by Google** applies to the GEM-15 source.
- The original internet performance and antenna-pattern data providers.
- PostgreSQL, PostGIS, GDAL, NumPy, QGIS and other open-source geospatial software communities.

## 30. Author

**Arda Baran — Computer Engineer**

Database design, data integration, acquisition workflows, elevation preprocessing, spatial analysis and wireless network planning development.

GitHub: [barannmeisterr](https://github.com/barannmeisterr)

Related project: [WispPlanner](https://github.com/barannmeisterr/WispPlanner)

## 31. License and Reuse

The integrated database combines original database engineering work and information derived from third-party sources.

The GEM-15 source is licensed under [Creative Commons Attribution 4.0 International](https://creativecommons.org/licenses/by/4.0/) according to its [official catalog](https://developers.google.com/earth-engine/datasets/catalog/projects_climate-and-sustainability_assets_gem-15_v1_1). Its required attribution is **This dataset is produced by Google**. AIGD's regional processing and derived layers should be identified as modifications.

The licensing and redistribution terms of the administrative/address source, legacy elevation sources, internet performance dataset and antenna-pattern archives must be established separately. This README does not grant permission to redistribute material for which the maintainer does not hold the necessary rights. A software license on the related WispPlanner repository is not automatically a license for every database record.

The license for the integrated release should be finalized after the source-specific permissions are confirmed. Until then, this documentation does not declare a blanket open-data license for the full database.

The maintainer reports that the single POP candidate is a test record and contains no personal information. Before publishing a complete archive, inspect remaining JSONB metadata, acquisition error logs, code definitions, file paths, and any other information that may be unsuitable for public distribution.

---

## Appendix A. Complete Column Inventory

The following tables reproduce every column in the supplied table/materialized-view catalog. Types retain their PostgreSQL spelling and spatial typmods. A dash indicates no recorded default; nullable refers to the catalog flag, not whether a particular row actually contains NULL.

Descriptions are provided for interpretation; unknown source-dependent semantics are explicitly qualified.

**Jump to a relation:** [`antenna_library.patterns`](#antenna_librarypatterns) · [`ogr_system_tables.metadata`](#ogr_system_tablesmetadata) · [`public.bina_scraper_state`](#publicbina_scraper_state) · [`public.binalar`](#publicbinalar) · [`public.ilceler`](#publicilceler) · [`public.iller`](#publiciller) · [`public.internet_performans_analizi`](#publicinternet_performans_analizi) · [`public.mahalle_internet_performansi`](#publicmahalle_internet_performansi) · [`public.mahalleler`](#publicmahalleler) · [`public.pop_adaylari`](#publicpop_adaylari) · [`public.spatial_ref_sys`](#publicspatial_ref_sys) · [`public.yol_scraper_state`](#publicyol_scraper_state) · [`public.yollar`](#publicyollar) · [`terrain.dsm_antalya`](#terraindsm_antalya) · [`terrain.dtm_antalya`](#terraindtm_antalya) · [`terrain.gem15_v11_anomaly_mask_antalya`](#terraingem15_v11_anomaly_mask_antalya) · [`terrain.gem15_v11_aspect_antalya`](#terraingem15_v11_aspect_antalya) · [`terrain.gem15_v11_dsm_antalya`](#terraingem15_v11_dsm_antalya) · [`terrain.gem15_v11_dtm_antalya`](#terraingem15_v11_dtm_antalya) · [`terrain.gem15_v11_hillshade_antalya`](#terraingem15_v11_hillshade_antalya) · [`terrain.gem15_v11_lower_deviation_antalya`](#terraingem15_v11_lower_deviation_antalya) · [`terrain.gem15_v11_ndsm_antalya`](#terraingem15_v11_ndsm_antalya) · [`terrain.gem15_v11_ndsm_p05_antalya`](#terraingem15_v11_ndsm_p05_antalya) · [`terrain.gem15_v11_ndsm_p50_antalya`](#terraingem15_v11_ndsm_p50_antalya) · [`terrain.gem15_v11_ndsm_p95_antalya`](#terraingem15_v11_ndsm_p95_antalya) · [`terrain.gem15_v11_nodata_mask_antalya`](#terraingem15_v11_nodata_mask_antalya) · [`terrain.gem15_v11_percentile_spread_antalya`](#terraingem15_v11_percentile_spread_antalya) · [`terrain.gem15_v11_slope_antalya`](#terraingem15_v11_slope_antalya) · [`terrain.gem15_v11_upper_deviation_antalya`](#terraingem15_v11_upper_deviation_antalya)

### antenna_library.patterns

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `pattern_sha256` | `character(64)` | No | — | Stored SHA-256 pattern identifier (64 characters). |
| 2 | `manufacturer` | `text` | No | — | Antenna manufacturer. |
| 3 | `model_name` | `text` | No | — | Antenna model name. |
| 4 | `antenna_category` | `text` | No | — | Antenna category. |
| 5 | `polarization` | `text` | No | — | Antenna polarization label. |
| 6 | `source_archive` | `text` | No | — | Original source archive identifier. |
| 7 | `source_member` | `text` | No | — | Source archive member/file name. |
| 8 | `source_format` | `text` | No | — | Imported pattern file format. |
| 9 | `sample_count` | `integer` | No | — | Number of pattern samples. |
| 10 | `quality_status` | `text` | No | — | Pattern quality/validation status. |
| 11 | `angle_mapping` | `text` | No | — | Angular mapping convention. |
| 12 | `value_semantics` | `text` | No | — | Interpretation of stored pattern sample values. |
| 13 | `technical_specs` | `jsonb` | No | `'{}'::jsonb` | Antenna technical specification JSONB object. |
| 14 | `samples` | `jsonb` | No | — | Radiation-pattern sample data in JSONB. |
| 15 | `imported_at` | `timestamp with time zone` | No | `now()` | Pattern import timestamp. |

### ogr_system_tables.metadata

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `id` | `integer` | No | `nextval('ogr_system_tables.metadata_id_seq'::regclass)` | Record identifier (key semantics depend on the relation). |
| 2 | `schema_name` | `text` | No | — | Schema associated with the metadata record. |
| 3 | `table_name` | `text` | No | — | Table associated with the metadata record. |
| 4 | `metadata` | `text` | Yes | — | Auxiliary OGR metadata text. |

### public.bina_scraper_state

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `yol_id` | `uuid` | No | — | Road UUID; used with neighborhood UUID in composite references. |
| 2 | `mahalle_id` | `uuid` | No | — | Neighborhood UUID. |
| 3 | `status` | `character varying(20)` | No | `'pending'::character varying` | Acquisition task state (pending, completed or failed). |
| 4 | `attempt_count` | `integer` | No | `0` | Number of recorded acquisition attempts. |
| 5 | `building_count` | `integer` | No | `0` | Number of building address records acquired for the task. |
| 6 | `last_error` | `text` | Yes | — | Most recent recorded acquisition error, if present. |
| 7 | `completed_at` | `timestamp with time zone` | Yes | — | Task completion timestamp, if present. |
| 8 | `updated_at` | `timestamp with time zone` | No | `now()` | Last record update timestamp. |

### public.binalar

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `id` | `uuid` | No | — | Record identifier (key semantics depend on the relation). |
| 2 | `yol_id` | `uuid` | No | — | Road UUID; used with neighborhood UUID in composite references. |
| 3 | `mahalle_id` | `uuid` | No | — | Neighborhood UUID. |
| 4 | `name` | `character varying(300)` | No | — | Original building address / door-number label. |
| 5 | `geometry` | `geometry(Point,4326)` | Yes | — | Original building address point in WGS 84. |
| 6 | `properties` | `jsonb` | Yes | — | Source or application metadata in JSONB. |
| 7 | `raw_geometry` | `jsonb` | Yes | — | Original geometry representation or source geometry metadata in JSONB. |
| 8 | `created_at` | `timestamp with time zone` | No | `now()` | Record creation timestamp. |
| 9 | `updated_at` | `timestamp with time zone` | No | `now()` | Last record update timestamp. |
| 10 | `dsm_yukseklik` | `double precision` | Yes | — | Legacy digital surface elevation (m). |
| 11 | `dtm_yukseklik` | `double precision` | Yes | — | Legacy bare-earth terrain elevation (m). |
| 12 | `tahmini_bina_yuksekligi` | `double precision` | Yes | — | Legacy or application-provided estimated structure height (m). |
| 17 | `gem15_dsm` | `double precision` | Yes | — | GEM-15 mean surface elevation (m). |
| 18 | `gem15_dtm` | `double precision` | Yes | — | GEM-15 ground elevation (m). |
| 19 | `gem15_dsm_p05` | `double precision` | Yes | — | GEM-15 surface elevation P05 (m). |
| 20 | `gem15_dsm_p50` | `double precision` | Yes | — | GEM-15 surface elevation P50 (m). |
| 21 | `gem15_dsm_p95` | `double precision` | Yes | — | GEM-15 surface elevation P95 (m). |
| 22 | `gem15_dsm_std` | `double precision` | Yes | — | GEM-15 within-cell surface elevation standard deviation (m). |
| 23 | `gem15_ndsm` | `double precision` | Yes | — | Normalized mean surface height (m). |
| 24 | `gem15_ndsm_p05` | `double precision` | Yes | — | Normalized P05 surface height (m). |
| 25 | `gem15_ndsm_p50` | `double precision` | Yes | — | Normalized P50 surface height (m). |
| 26 | `gem15_ndsm_p95` | `double precision` | Yes | — | Normalized P95 surface height / estimated height proxy (m). |
| 27 | `gem15_percentile_spread` | `double precision` | Yes | — | Derived upper-to-lower surface percentile spread (m). |
| 28 | `gem15_upper_deviation` | `double precision` | Yes | — | Derived upper surface deviation indicator (m). |
| 29 | `gem15_lower_deviation` | `double precision` | Yes | — | Derived lower surface deviation indicator (m). |
| 30 | `gem15_offset_x` | `smallint` | Yes | — | Horizontal sampling-cell offset on the X axis. |
| 31 | `gem15_offset_y` | `smallint` | Yes | — | Sampling-cell offset on the Y axis. |
| 32 | `gem15_sample_geometry` | `geometry(Point,4326)` | Yes | — | Selected elevation sample point in WGS 84; may differ from original address point. |
| 33 | `gem15_center_ndsm_p95` | `double precision` | Yes | — | Original center-cell P95 normalized height (m). |
| 34 | `gem15_height_gain` | `double precision` | Yes | — | Height difference associated with selecting the representative sample (m). |

### public.ilceler

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `id` | `uuid` | No | — | Record identifier (key semantics depend on the relation). |
| 2 | `name` | `character varying(150)` | No | — | District name. |
| 3 | `il_id` | `uuid` | No | — | Parent province UUID. |
| 4 | `geometry` | `geometry(Geometry,4326)` | Yes | — | Stored spatial geometry; consult declared type and SRID. |
| 5 | `properties` | `jsonb` | Yes | — | Source or application metadata in JSONB. |
| 6 | `raw_geometry` | `jsonb` | Yes | — | Original geometry representation or source geometry metadata in JSONB. |

### public.iller

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `id` | `uuid` | No | — | Record identifier (key semantics depend on the relation). |
| 2 | `name` | `character varying(150)` | No | — | Province name. |
| 3 | `geometry` | `geometry(Geometry,4326)` | Yes | — | Stored spatial geometry; consult declared type and SRID. |
| 4 | `properties` | `jsonb` | Yes | — | Source or application metadata in JSONB. |
| 5 | `raw_geometry` | `jsonb` | Yes | — | Original geometry representation or source geometry metadata in JSONB. |

### public.internet_performans_analizi

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `id` | `integer` | No | `nextval('internet_performans_analizi_id_seq'::regclass)` | Record identifier (key semantics depend on the relation). |
| 2 | `geom` | `geometry(MultiPolygon,4326)` | Yes | — | Spatial internet performance cell geometry in WGS 84. |
| 3 | `fid` | `bigint` | Yes | — | Imported source feature identifier. |
| 4 | `quadkey` | `character varying(80)` | Yes | — | Source map-tile identifier. |
| 5 | `tile_x` | `double precision` | Yes | — | Source tile X coordinate/index. |
| 6 | `tile_y` | `double precision` | Yes | — | Source tile Y coordinate/index. |
| 7 | `avg_d_kbps` | `bigint` | Yes | — | Average download throughput (kbps). |
| 8 | `avg_u_kbps` | `bigint` | Yes | — | Average upload throughput (kbps). |
| 9 | `avg_lat_ms` | `bigint` | Yes | — | Average latency (ms). |
| 10 | `avg_lat_do` | `double precision` | Yes | — | Source downstream latency-related measurement; exact definition requires provider documentation. |
| 11 | `avg_lat_up` | `double precision` | Yes | — | Source upstream latency-related measurement; exact definition requires provider documentation. |
| 12 | `tests` | `bigint` | Yes | — | Number of recorded tests. |
| 13 | `devices` | `bigint` | Yes | — | Number of recorded devices. |

### public.mahalle_internet_performansi

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `mahalle_id` | `uuid` | Yes | — | Neighborhood UUID. |
| 2 | `mahalle_adi` | `character varying(200)` | Yes | — | Neighborhood name. |
| 3 | `ilce_id` | `uuid` | Yes | — | District UUID for the neighborhood aggregate. |
| 4 | `geometry` | `geometry(Geometry,4326)` | Yes | — | Stored spatial geometry; consult declared type and SRID. |
| 5 | `download_mbps` | `numeric` | Yes | — | Aggregated download throughput (Mbps). |
| 6 | `upload_mbps` | `numeric` | Yes | — | Aggregated upload throughput (Mbps). |
| 7 | `latency_ms` | `numeric` | Yes | — | Aggregated latency (ms). |
| 8 | `hucre_sayisi` | `bigint` | Yes | — | Number of contributing spatial cells. |
| 9 | `tahmini_test_agirligi` | `numeric` | Yes | — | Estimated test-weight measure used by the view. |

### public.mahalleler

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `id` | `uuid` | No | — | Record identifier (key semantics depend on the relation). |
| 2 | `name` | `character varying(200)` | No | — | Neighborhood name. |
| 3 | `ilce_id` | `uuid` | No | — | Parent district UUID. |
| 4 | `geometry` | `geometry(Geometry,4326)` | Yes | — | Stored spatial geometry; consult declared type and SRID. |
| 5 | `properties` | `jsonb` | Yes | — | Source or application metadata in JSONB. |
| 6 | `raw_geometry` | `jsonb` | Yes | — | Original geometry representation or source geometry metadata in JSONB. |

### public.pop_adaylari

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `id` | `uuid` | No | — | Record identifier (key semantics depend on the relation). |
| 2 | `name` | `character varying(150)` | No | — | Candidate display name. |
| 3 | `konum_tarifi` | `character varying(1000)` | Yes | — | Textual candidate location description. |
| 4 | `aday_turu` | `integer` | No | `1` | Application candidate classification code. |
| 5 | `yapi_turu` | `integer` | No | `1` | Application structure type code. |
| 6 | `elektrik_durumu` | `integer` | No | `0` | Application electricity availability code. |
| 7 | `mulk_izni_durumu` | `integer` | No | `0` | Application property permission status code. |
| 8 | `yol_id` | `uuid` | Yes | — | Road UUID; used with neighborhood UUID in composite references. |
| 9 | `mahalle_id` | `uuid` | Yes | — | Neighborhood UUID. |
| 10 | `geometry` | `geometry(Point,4326)` | No | — | Required POP candidate location point (WGS 84). |
| 11 | `dtm_yukseklik` | `double precision` | Yes | — | Legacy bare-earth terrain elevation (m). |
| 12 | `dsm_yukseklik` | `double precision` | Yes | — | Legacy digital surface elevation (m). |
| 13 | `tahmini_bina_yuksekligi` | `double precision` | Yes | — | Legacy or application-provided estimated structure height (m). |
| 14 | `olculen_yapi_yuksekligi` | `double precision` | Yes | — | Measured structure height above ground (m). |
| 15 | `anten_yuksekligi` | `double precision` | Yes | — | Antenna installation height (m); used with measured structure height by the optimization service. |
| 16 | `tahmini_hane_sayisi` | `integer` | Yes | — | Estimated household count. |
| 17 | `mulk_sahibi_gorusme_notu` | `character varying(2000)` | Yes | — | Optional field note for property owner discussions. |
| 18 | `backhaul_aciklamasi` | `character varying(2000)` | Yes | — | Optional backhaul connection description. |
| 19 | `properties` | `jsonb` | Yes | — | Source or application metadata in JSONB. |
| 20 | `raw_geometry` | `jsonb` | Yes | — | Original geometry representation or source geometry metadata in JSONB. |
| 21 | `created_at` | `timestamp with time zone` | No | `now()` | Record creation timestamp. |
| 22 | `updated_at` | `timestamp with time zone` | No | `now()` | Last record update timestamp. |
| 23 | `saha_gozlem_notu` | `character varying(5000)` | Yes | — | Optional field-observation notes. |
| 24 | `rakip_pazar_notu` | `character varying(5000)` | Yes | — | Optional competitor/market notes. |
| 25 | `ilce_adi` | `character varying(150)` | Yes | — | Persisted district name. |
| 26 | `mahalle_adi` | `character varying(300)` | Yes | — | Neighborhood name. |
| 27 | `yol_adi` | `character varying(300)` | Yes | — | Persisted road name. |
| 28 | `gem15_dsm` | `double precision` | Yes | — | GEM-15 mean surface elevation (m). |
| 29 | `gem15_dtm` | `double precision` | Yes | — | GEM-15 ground elevation (m). |
| 30 | `gem15_dsm_p05` | `double precision` | Yes | — | GEM-15 surface elevation P05 (m). |
| 31 | `gem15_dsm_p50` | `double precision` | Yes | — | GEM-15 surface elevation P50 (m). |
| 32 | `gem15_dsm_p95` | `double precision` | Yes | — | GEM-15 surface elevation P95 (m). |
| 33 | `gem15_dsm_std` | `double precision` | Yes | — | GEM-15 within-cell surface elevation standard deviation (m). |
| 34 | `gem15_ndsm` | `double precision` | Yes | — | Normalized mean surface height (m). |
| 35 | `gem15_ndsm_p05` | `double precision` | Yes | — | Normalized P05 surface height (m). |
| 36 | `gem15_ndsm_p50` | `double precision` | Yes | — | Normalized P50 surface height (m). |
| 37 | `gem15_ndsm_p95` | `double precision` | Yes | — | Normalized P95 surface height / estimated height proxy (m). |
| 38 | `gem15_percentile_spread` | `double precision` | Yes | — | Derived upper-to-lower surface percentile spread (m). |
| 39 | `gem15_upper_deviation` | `double precision` | Yes | — | Derived upper surface deviation indicator (m). |
| 40 | `gem15_lower_deviation` | `double precision` | Yes | — | Derived lower surface deviation indicator (m). |
| 41 | `gem15_offset_x` | `smallint` | Yes | — | Horizontal sampling-cell offset on the X axis. |
| 42 | `gem15_offset_y` | `smallint` | Yes | — | Sampling-cell offset on the Y axis. |
| 43 | `gem15_sample_geometry` | `geometry(Point,4326)` | Yes | — | Selected elevation sample point in WGS 84; may differ from original address point. |
| 44 | `gem15_center_ndsm_p95` | `double precision` | Yes | — | Original center-cell P95 normalized height (m). |
| 45 | `gem15_height_gain` | `double precision` | Yes | — | Height difference associated with selecting the representative sample (m). |
| 46 | `geometry_utm` | `geometry(Point,32636)` | Yes | — | Projected analysis point in EPSG:32636. |
| 47 | `pop_rank` | `integer` | Yes | — | Initial POP discovery result rank. |
| 48 | `gdal_total_buildings` | `integer` | Yes | — | Total buildings considered by GDAL viewshed stage. |
| 49 | `gdal_visible_buildings` | `integer` | Yes | — | Visible buildings reported by GDAL. |
| 50 | `gdal_invisible_buildings` | `integer` | Yes | — | Invisible buildings reported by GDAL. |
| 51 | `gdal_unknown_buildings` | `integer` | Yes | — | Buildings with unknown GDAL visibility. |
| 52 | `gdal_visibility_ratio` | `double precision` | Yes | — | GDAL visibility ratio (verify scale in application/SQL). |
| 53 | `gdal_visible_area_km2` | `double precision` | Yes | — | Estimated visible area in square kilometers. |
| 54 | `los_analyzed_buildings` | `integer` | Yes | — | Target buildings analyzed by C# line-of-sight calculation. |
| 55 | `los_visible_buildings` | `integer` | Yes | — | Targets classified visible by LOS. |
| 56 | `los_blocked_buildings` | `integer` | Yes | — | Targets classified blocked by LOS. |
| 57 | `los_unknown_buildings` | `integer` | Yes | — | Targets with unknown LOS outcome. |
| 58 | `los_visibility_ratio` | `double precision` | Yes | — | LOS visibility ratio (verify scale in application). |
| 59 | `los_analysis_time_ms` | `double precision` | Yes | — | LOS execution duration (ms). |
| 60 | `optimization_rank` | `integer` | Yes | — | Final optimization/discovery rank. |
| 61 | `los_total_samples_checked` | `bigint` | Yes | — | Total raster samples evaluated by LOS. |
| 62 | `spatial_query_ms` | `double precision` | Yes | — | Spatial query duration (ms). |
| 63 | `raster_view_creation_ms` | `double precision` | Yes | — | Raster view construction duration (ms). |
| 64 | `total_analysis_time_ms` | `double precision` | Yes | — | Recorded total candidate analysis duration (ms). |
| 65 | `los_count_validation` | `boolean` | Yes | — | LOS count consistency flag. |
| 66 | `analysis_radius` | `double precision` | Yes | — | Analysis radius (m). |
| 67 | `sampling_step` | `double precision` | Yes | — | LOS sampling interval (m). |
| 68 | `max_degree_of_parallelism` | `integer` | Yes | — | Maximum requested number of parallel workers. |
| 69 | `execution_mode` | `character varying(30)` | Yes | — | Analysis execution strategy label. |
| 70 | `candidate_limit` | `integer` | Yes | — | Requested candidate count limit. |
| 71 | `minimum_spacing` | `double precision` | Yes | — | Minimum candidate separation (m). |
| 72 | `minimum_height` | `double precision` | Yes | — | Minimum candidate height threshold (m). |
| 73 | `analysis_run_id` | `uuid` | Yes | — | Analysis run UUID. |
| 74 | `analyzed_at` | `timestamp with time zone` | Yes | — | Analysis timestamp. |
| 75 | `target_buildings` | `integer` | Yes | — | Scalar target-building count; not a JSON/list collection. |

### public.spatial_ref_sys

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `srid` | `integer` | No | — | Spatial reference system identifier. |
| 2 | `auth_name` | `character varying(256)` | Yes | — | Authority name. |
| 3 | `auth_srid` | `integer` | Yes | — | Authority-assigned spatial reference identifier. |
| 4 | `srtext` | `character varying(2048)` | Yes | — | Spatial reference description (WKT). |
| 5 | `proj4text` | `character varying(2048)` | Yes | — | PROJ-style coordinate system definition. |

### public.yol_scraper_state

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `mahalle_id` | `uuid` | No | — | Neighborhood UUID. |
| 2 | `status` | `character varying(20)` | No | `'pending'::character varying` | Acquisition task state (pending, completed or failed). |
| 3 | `attempt_count` | `integer` | No | `0` | Number of recorded acquisition attempts. |
| 4 | `road_count` | `integer` | No | `0` | Number of road records acquired for the task. |
| 5 | `last_error` | `text` | Yes | — | Most recent recorded acquisition error, if present. |
| 6 | `completed_at` | `timestamp with time zone` | Yes | — | Task completion timestamp, if present. |
| 7 | `updated_at` | `timestamp with time zone` | No | `now()` | Last record update timestamp. |

### public.yollar

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `id` | `uuid` | No | — | Record identifier (key semantics depend on the relation). |
| 2 | `mahalle_id` | `uuid` | No | — | Neighborhood UUID. |
| 3 | `name` | `character varying(250)` | No | — | Road/street name. |
| 4 | `geometry` | `geometry(Geometry,4326)` | Yes | — | Stored spatial geometry; consult declared type and SRID. |
| 5 | `properties` | `jsonb` | Yes | — | Source or application metadata in JSONB. |
| 6 | `raw_geometry` | `jsonb` | Yes | — | Original geometry representation or source geometry metadata in JSONB. |

### terrain.dsm_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.dsm_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.dtm_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.dtm_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_anomaly_mask_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_anomaly_mask_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_aspect_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_aspect_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_dsm_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_dsm_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_dtm_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_dtm_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_hillshade_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_hillshade_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_lower_deviation_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_lower_deviation_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_ndsm_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_ndsm_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_ndsm_p05_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_ndsm_p05_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_ndsm_p50_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_ndsm_p50_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_ndsm_p95_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_ndsm_p95_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_nodata_mask_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_nodata_mask_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_percentile_spread_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_percentile_spread_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_slope_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_slope_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

### terrain.gem15_v11_upper_deviation_antalya

| # | Column | PostgreSQL type | Nullable | Default | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `rid` | `integer` | No | `nextval('terrain.gem15_v11_upper_deviation_antalya_rid_seq'::regclass)` | Raster tile primary key. |
| 2 | `rast` | `raster` | Yes | — | PostGIS raster tile containing one or more bands. |
| 3 | `filename` | `text` | Yes | — | Imported raster source filename, if present. |

## Appendix B. Complete Constraint Inventory

The following catalog reproduces all 292 constraints, including stored expressions and any NOT VALID markers. Long raster alignment and extent expressions are retained exactly, since they encode database-specific spatial metadata.

**Jump to a relation:** [`antenna_library.patterns`](#antenna_librarypatterns-1) · [`ogr_system_tables.metadata`](#ogr_system_tablesmetadata-1) · [`public.bina_scraper_state`](#publicbina_scraper_state-1) · [`public.binalar`](#publicbinalar-1) · [`public.ilceler`](#publicilceler-1) · [`public.iller`](#publiciller-1) · [`public.internet_performans_analizi`](#publicinternet_performans_analizi-1) · [`public.mahalleler`](#publicmahalleler-1) · [`public.pop_adaylari`](#publicpop_adaylari-1) · [`public.spatial_ref_sys`](#publicspatial_ref_sys-1) · [`public.yol_scraper_state`](#publicyol_scraper_state-1) · [`public.yollar`](#publicyollar-1) · [`terrain.dsm_antalya`](#terraindsm_antalya-1) · [`terrain.dtm_antalya`](#terraindtm_antalya-1) · [`terrain.gem15_v11_anomaly_mask_antalya`](#terraingem15_v11_anomaly_mask_antalya-1) · [`terrain.gem15_v11_aspect_antalya`](#terraingem15_v11_aspect_antalya-1) · [`terrain.gem15_v11_dsm_antalya`](#terraingem15_v11_dsm_antalya-1) · [`terrain.gem15_v11_dtm_antalya`](#terraingem15_v11_dtm_antalya-1) · [`terrain.gem15_v11_hillshade_antalya`](#terraingem15_v11_hillshade_antalya-1) · [`terrain.gem15_v11_lower_deviation_antalya`](#terraingem15_v11_lower_deviation_antalya-1) · [`terrain.gem15_v11_ndsm_antalya`](#terraingem15_v11_ndsm_antalya-1) · [`terrain.gem15_v11_ndsm_p05_antalya`](#terraingem15_v11_ndsm_p05_antalya-1) · [`terrain.gem15_v11_ndsm_p50_antalya`](#terraingem15_v11_ndsm_p50_antalya-1) · [`terrain.gem15_v11_ndsm_p95_antalya`](#terraingem15_v11_ndsm_p95_antalya-1) · [`terrain.gem15_v11_nodata_mask_antalya`](#terraingem15_v11_nodata_mask_antalya-1) · [`terrain.gem15_v11_percentile_spread_antalya`](#terraingem15_v11_percentile_spread_antalya-1) · [`terrain.gem15_v11_slope_antalya`](#terraingem15_v11_slope_antalya-1) · [`terrain.gem15_v11_upper_deviation_antalya`](#terraingem15_v11_upper_deviation_antalya-1)

### antenna_library.patterns

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `patterns_sample_count_check` | CHECK | `CHECK ((sample_count > 0))` |
| `patterns_angle_mapping_not_null` | NOT NULL | `NOT NULL angle_mapping` |
| `patterns_antenna_category_not_null` | NOT NULL | `NOT NULL antenna_category` |
| `patterns_imported_at_not_null` | NOT NULL | `NOT NULL imported_at` |
| `patterns_manufacturer_not_null` | NOT NULL | `NOT NULL manufacturer` |
| `patterns_model_name_not_null` | NOT NULL | `NOT NULL model_name` |
| `patterns_pattern_sha256_not_null` | NOT NULL | `NOT NULL pattern_sha256` |
| `patterns_polarization_not_null` | NOT NULL | `NOT NULL polarization` |
| `patterns_quality_status_not_null` | NOT NULL | `NOT NULL quality_status` |
| `patterns_sample_count_not_null` | NOT NULL | `NOT NULL sample_count` |
| `patterns_samples_not_null` | NOT NULL | `NOT NULL samples` |
| `patterns_source_archive_not_null` | NOT NULL | `NOT NULL source_archive` |
| `patterns_source_format_not_null` | NOT NULL | `NOT NULL source_format` |
| `patterns_source_member_not_null` | NOT NULL | `NOT NULL source_member` |
| `patterns_technical_specs_not_null` | NOT NULL | `NOT NULL technical_specs` |
| `patterns_value_semantics_not_null` | NOT NULL | `NOT NULL value_semantics` |
| `patterns_pkey` | PRIMARY KEY | `PRIMARY KEY (pattern_sha256, manufacturer, model_name, polarization, source_member)` |

### ogr_system_tables.metadata

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `metadata_id_not_null` | NOT NULL | `NOT NULL id` |
| `metadata_schema_name_not_null` | NOT NULL | `NOT NULL schema_name` |
| `metadata_table_name_not_null` | NOT NULL | `NOT NULL table_name` |
| `metadata_schema_name_table_name_key` | UNIQUE | `UNIQUE (schema_name, table_name)` |

### public.bina_scraper_state

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `bina_scraper_state_status_check` | CHECK | `CHECK (((status)::text = ANY ((ARRAY['pending'::character varying, 'completed'::character varying, 'failed'::character varying])::text[])))` |
| `fk_bina_scraper_yol` | FOREIGN KEY | `FOREIGN KEY (yol_id, mahalle_id) REFERENCES yollar(id, mahalle_id)` |
| `bina_scraper_state_attempt_count_not_null` | NOT NULL | `NOT NULL attempt_count` |
| `bina_scraper_state_building_count_not_null` | NOT NULL | `NOT NULL building_count` |
| `bina_scraper_state_mahalle_id_not_null` | NOT NULL | `NOT NULL mahalle_id` |
| `bina_scraper_state_status_not_null` | NOT NULL | `NOT NULL status` |
| `bina_scraper_state_updated_at_not_null` | NOT NULL | `NOT NULL updated_at` |
| `bina_scraper_state_yol_id_not_null` | NOT NULL | `NOT NULL yol_id` |
| `bina_scraper_state_pkey` | PRIMARY KEY | `PRIMARY KEY (yol_id, mahalle_id)` |

### public.binalar

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `fk_binalar_yollar` | FOREIGN KEY | `FOREIGN KEY (yol_id, mahalle_id) REFERENCES yollar(id, mahalle_id)` |
| `binalar_created_at_not_null` | NOT NULL | `NOT NULL created_at` |
| `binalar_id_not_null` | NOT NULL | `NOT NULL id` |
| `binalar_mahalle_id_not_null` | NOT NULL | `NOT NULL mahalle_id` |
| `binalar_name_not_null` | NOT NULL | `NOT NULL name` |
| `binalar_updated_at_not_null` | NOT NULL | `NOT NULL updated_at` |
| `binalar_yol_id_not_null` | NOT NULL | `NOT NULL yol_id` |
| `binalar_pkey` | PRIMARY KEY | `PRIMARY KEY (id, yol_id, mahalle_id)` |

### public.ilceler

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `fk_ilceler_iller` | FOREIGN KEY | `FOREIGN KEY (il_id) REFERENCES iller(id) ON UPDATE CASCADE ON DELETE RESTRICT` |
| `ilceler_id_not_null` | NOT NULL | `NOT NULL id` |
| `ilceler_il_id_not_null` | NOT NULL | `NOT NULL il_id` |
| `ilceler_name_not_null` | NOT NULL | `NOT NULL name` |
| `ilceler_pkey` | PRIMARY KEY | `PRIMARY KEY (id)` |

### public.iller

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `iller_id_not_null` | NOT NULL | `NOT NULL id` |
| `iller_name_not_null` | NOT NULL | `NOT NULL name` |
| `iller_pkey` | PRIMARY KEY | `PRIMARY KEY (id)` |

### public.internet_performans_analizi

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `internet_performans_analizi_id_not_null` | NOT NULL | `NOT NULL id` |
| `internet_performans_analizi_pkey` | PRIMARY KEY | `PRIMARY KEY (id)` |

### public.mahalleler

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `fk_mahalleler_ilceler` | FOREIGN KEY | `FOREIGN KEY (ilce_id) REFERENCES ilceler(id) ON UPDATE CASCADE ON DELETE RESTRICT` |
| `mahalleler_id_not_null` | NOT NULL | `NOT NULL id` |
| `mahalleler_ilce_id_not_null` | NOT NULL | `NOT NULL ilce_id` |
| `mahalleler_name_not_null` | NOT NULL | `NOT NULL name` |
| `mahalleler_pkey` | PRIMARY KEY | `PRIMARY KEY (id)` |

### public.pop_adaylari

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `chk_pop_adaylari_hane` | CHECK | `CHECK (((tahmini_hane_sayisi IS NULL) OR (tahmini_hane_sayisi >= 0)))` |
| `chk_pop_adaylari_target_buildings` | CHECK | `CHECK ((target_buildings >= 0))` |
| `chk_pop_adaylari_yol_mahalle` | CHECK | `CHECK (((yol_id IS NULL) OR (mahalle_id IS NOT NULL)))` |
| `fk_pop_adaylari_mahalle` | FOREIGN KEY | `FOREIGN KEY (mahalle_id) REFERENCES mahalleler(id) ON DELETE RESTRICT` |
| `fk_pop_adaylari_yol` | FOREIGN KEY | `FOREIGN KEY (yol_id, mahalle_id) REFERENCES yollar(id, mahalle_id) ON DELETE RESTRICT` |
| `pop_adaylari_aday_turu_not_null` | NOT NULL | `NOT NULL aday_turu` |
| `pop_adaylari_created_at_not_null` | NOT NULL | `NOT NULL created_at` |
| `pop_adaylari_elektrik_durumu_not_null` | NOT NULL | `NOT NULL elektrik_durumu` |
| `pop_adaylari_geometry_not_null` | NOT NULL | `NOT NULL geometry` |
| `pop_adaylari_id_not_null` | NOT NULL | `NOT NULL id` |
| `pop_adaylari_mulk_izni_durumu_not_null` | NOT NULL | `NOT NULL mulk_izni_durumu` |
| `pop_adaylari_name_not_null` | NOT NULL | `NOT NULL name` |
| `pop_adaylari_updated_at_not_null` | NOT NULL | `NOT NULL updated_at` |
| `pop_adaylari_yapi_turu_not_null` | NOT NULL | `NOT NULL yapi_turu` |
| `pop_adaylari_pkey` | PRIMARY KEY | `PRIMARY KEY (id)` |

### public.spatial_ref_sys

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `spatial_ref_sys_srid_check` | CHECK | `CHECK (((srid > 0) AND (srid <= 998999)))` |
| `spatial_ref_sys_srid_not_null` | NOT NULL | `NOT NULL srid` |
| `spatial_ref_sys_pkey` | PRIMARY KEY | `PRIMARY KEY (srid)` |

### public.yol_scraper_state

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `chk_yol_state_status` | CHECK | `CHECK (((status)::text = ANY ((ARRAY['pending'::character varying, 'completed'::character varying, 'failed'::character varying])::text[])))` |
| `fk_yol_state_mahalle` | FOREIGN KEY | `FOREIGN KEY (mahalle_id) REFERENCES mahalleler(id) ON DELETE CASCADE` |
| `yol_scraper_state_attempt_count_not_null` | NOT NULL | `NOT NULL attempt_count` |
| `yol_scraper_state_mahalle_id_not_null` | NOT NULL | `NOT NULL mahalle_id` |
| `yol_scraper_state_road_count_not_null` | NOT NULL | `NOT NULL road_count` |
| `yol_scraper_state_status_not_null` | NOT NULL | `NOT NULL status` |
| `yol_scraper_state_updated_at_not_null` | NOT NULL | `NOT NULL updated_at` |
| `yol_scraper_state_pkey` | PRIMARY KEY | `PRIMARY KEY (mahalle_id)` |

### public.yollar

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `fk_yollar_mahalleler` | FOREIGN KEY | `FOREIGN KEY (mahalle_id) REFERENCES mahalleler(id) ON UPDATE CASCADE ON DELETE RESTRICT` |
| `yollar_id_not_null` | NOT NULL | `NOT NULL id` |
| `yollar_mahalle_id_not_null` | NOT NULL | `NOT NULL mahalle_id` |
| `yollar_name_not_null` | NOT NULL | `NOT NULL name` |
| `pk_yollar` | PRIMARY KEY | `PRIMARY KEY (id, mahalle_id)` |

### terrain.dsm_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = ANY (ARRAY[256, 50])))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '0103000020E610000001000000050000002441F0AC68443D401C276924E00B42402441F0AC68443D403BAC547698BA4240B81E85EB515040403BAC547698BA4240B81E85EB515040401C276924E00B42402441F0AC68443D401C276924E00B4240'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{NULL}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000008DE89F785634323FE6BC9A78563432BF2441F0AC68443D403BAC547698BA424000000000000000000000000000000000E610000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round(0.0002777777777961475, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- 0.00027777777777777816), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 4326))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = ANY (ARRAY[256, 65])))` |
| `dsm_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `dsm_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.dtm_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = ANY (ARRAY[256, 56])))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '0103000020E6100000010000000500000068CB2A3B4C553D404278047CF30E424068CB2A3B4C553D40C667F36AE2BD42401767951DA64A4040C667F36AE2BD42401767951DA64A40404278047CF30E424068CB2A3B4C553D404278047CF30E4240'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{340282346638529000000000000000000000000.0000000000}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '010000000062CC9A785634323F62CC9A78563432BF68CB2A3B4C553D40C667F36AE2BD424000000000000000000000000000000000E610000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round(0.00027777777777799305, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- 0.00027777777777799305), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 4326))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = ANY (ARRAY[256, 180])))` |
| `dtm_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `dtm_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_anomaly_mask_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{255.0000000000}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{8BUI}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_anomaly_mask_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_anomaly_mask_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_aspect_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{-9999.0000000000}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_aspect_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_aspect_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_dsm_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{NaN,NaN,NaN,NaN,NaN}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 5))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f,f,f,f,f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF,32BF,32BF,32BF,32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_dsm_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_dsm_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_dtm_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{NaN}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_dtm_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_dtm_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_hillshade_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{0.0000000000}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{8BUI}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_hillshade_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_hillshade_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_lower_deviation_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{NaN}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_lower_deviation_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_lower_deviation_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_ndsm_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{NaN}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_ndsm_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_ndsm_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_ndsm_p05_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{NaN}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_ndsm_p05_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_ndsm_p05_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_ndsm_p50_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{NaN}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_ndsm_p50_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_ndsm_p50_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_ndsm_p95_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{NaN}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_ndsm_p95_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_ndsm_p95_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_nodata_mask_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{255.0000000000}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{8BUI}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_nodata_mask_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_nodata_mask_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_percentile_spread_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{NaN}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_percentile_spread_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_percentile_spread_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_slope_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{-9999.0000000000}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_slope_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_slope_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

### terrain.gem15_v11_upper_deviation_antalya

| Constraint name | Type | Exact definition |
| --- | --- | --- |
| `enforce_height_rast` | CHECK | `CHECK ((st_height(rast) = 64))` |
| `enforce_max_extent_rast` | CHECK | `CHECK ((st_envelope(rast) @ '01030000207C7F0000010000000500000000000000581B04410000000068794E4100000000581B04410000000088A34F4100000000AC821C410000000088A34F4100000000AC821C410000000068794E4100000000581B04410000000068794E41'::geometry)) NOT VALID` |
| `enforce_nodata_values_rast` | CHECK | `CHECK ((_raster_constraint_nodata_values(rast) = '{NaN}'::numeric[]))` |
| `enforce_num_bands_rast` | CHECK | `CHECK ((st_numbands(rast) = 1))` |
| `enforce_out_db_rast` | CHECK | `CHECK ((_raster_constraint_out_db(rast) = '{f}'::boolean[]))` |
| `enforce_pixel_types_rast` | CHECK | `CHECK ((_raster_constraint_pixel_types(rast) = '{32BF}'::text[]))` |
| `enforce_same_alignment_rast` | CHECK | `CHECK (st_samealignment(rast, '01000000000000000000002E400000000000002EC000000000AC4D15410000000088A34F41000000000000000000000000000000007C7F000001000100'::raster))` |
| `enforce_scalex_rast` | CHECK | `CHECK ((round((st_scalex(rast))::numeric, 10) = round((15)::numeric, 10)))` |
| `enforce_scaley_rast` | CHECK | `CHECK ((round((st_scaley(rast))::numeric, 10) = round((- (15)::numeric), 10)))` |
| `enforce_srid_rast` | CHECK | `CHECK ((st_srid(rast) = 32636))` |
| `enforce_width_rast` | CHECK | `CHECK ((st_width(rast) = 64))` |
| `gem15_v11_upper_deviation_antalya_rid_not_null` | NOT NULL | `NOT NULL rid` |
| `gem15_v11_upper_deviation_antalya_pkey` | PRIMARY KEY | `PRIMARY KEY (rid)` |

## Appendix C. Complete Index Inventory

All 102 indexes are listed with type, primary/unique status, validity, byte size, and exact catalog-reported definition.

**Jump to a relation:** [`antenna_library.patterns`](#antenna_librarypatterns-2) · [`ogr_system_tables.metadata`](#ogr_system_tablesmetadata-2) · [`public.bina_scraper_state`](#publicbina_scraper_state-2) · [`public.binalar`](#publicbinalar-2) · [`public.ilceler`](#publicilceler-2) · [`public.iller`](#publiciller-2) · [`public.internet_performans_analizi`](#publicinternet_performans_analizi-2) · [`public.mahalle_internet_performansi`](#publicmahalle_internet_performansi-1) · [`public.mahalleler`](#publicmahalleler-2) · [`public.pop_adaylari`](#publicpop_adaylari-2) · [`public.spatial_ref_sys`](#publicspatial_ref_sys-2) · [`public.yol_scraper_state`](#publicyol_scraper_state-2) · [`public.yollar`](#publicyollar-2) · [`terrain.dsm_antalya`](#terraindsm_antalya-2) · [`terrain.dtm_antalya`](#terraindtm_antalya-2) · [`terrain.gem15_v11_anomaly_mask_antalya`](#terraingem15_v11_anomaly_mask_antalya-2) · [`terrain.gem15_v11_aspect_antalya`](#terraingem15_v11_aspect_antalya-2) · [`terrain.gem15_v11_dsm_antalya`](#terraingem15_v11_dsm_antalya-2) · [`terrain.gem15_v11_dtm_antalya`](#terraingem15_v11_dtm_antalya-2) · [`terrain.gem15_v11_hillshade_antalya`](#terraingem15_v11_hillshade_antalya-2) · [`terrain.gem15_v11_lower_deviation_antalya`](#terraingem15_v11_lower_deviation_antalya-2) · [`terrain.gem15_v11_ndsm_antalya`](#terraingem15_v11_ndsm_antalya-2) · [`terrain.gem15_v11_ndsm_p05_antalya`](#terraingem15_v11_ndsm_p05_antalya-2) · [`terrain.gem15_v11_ndsm_p50_antalya`](#terraingem15_v11_ndsm_p50_antalya-2) · [`terrain.gem15_v11_ndsm_p95_antalya`](#terraingem15_v11_ndsm_p95_antalya-2) · [`terrain.gem15_v11_nodata_mask_antalya`](#terraingem15_v11_nodata_mask_antalya-2) · [`terrain.gem15_v11_percentile_spread_antalya`](#terraingem15_v11_percentile_spread_antalya-2) · [`terrain.gem15_v11_slope_antalya`](#terraingem15_v11_slope_antalya-2) · [`terrain.gem15_v11_upper_deviation_antalya`](#terraingem15_v11_upper_deviation_antalya-2)

### antenna_library.patterns

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `patterns_pkey` | btree | True | True | True | 16,384 | `CREATE UNIQUE INDEX patterns_pkey ON antenna_library.patterns USING btree (pattern_sha256, manufacturer, model_name, polarization, source_member)` |
| `idx_antenna_patterns_model` | btree | False | False | True | 16,384 | `CREATE INDEX idx_antenna_patterns_model ON antenna_library.patterns USING btree (manufacturer, model_name)` |

### ogr_system_tables.metadata

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `metadata_schema_name_table_name_key` | btree | False | True | True | 16,384 | `CREATE UNIQUE INDEX metadata_schema_name_table_name_key ON ogr_system_tables.metadata USING btree (schema_name, table_name)` |

### public.bina_scraper_state

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `bina_scraper_state_pkey` | btree | True | True | True | 2,088,960 | `CREATE UNIQUE INDEX bina_scraper_state_pkey ON public.bina_scraper_state USING btree (yol_id, mahalle_id)` |
| `idx_bina_scraper_status` | btree | False | False | True | 286,720 | `CREATE INDEX idx_bina_scraper_status ON public.bina_scraper_state USING btree (status)` |

### public.binalar

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `idx_binalar_geography` | gist | False | False | True | 177,479,680 | `CREATE INDEX idx_binalar_geography ON public.binalar USING gist (((geometry)::geography))` |
| `idx_binalar_geometry` | gist | False | False | True | 151,191,552 | `CREATE INDEX idx_binalar_geometry ON public.binalar USING gist (geometry)` |
| `binalar_pkey` | btree | True | True | True | 124,870,656 | `CREATE UNIQUE INDEX binalar_pkey ON public.binalar USING btree (id, yol_id, mahalle_id)` |
| `idx_binalar_dtm_yukseklik` | btree | False | False | True | 93,274,112 | `CREATE INDEX idx_binalar_dtm_yukseklik ON public.binalar USING btree (dtm_yukseklik)` |
| `idx_binalar_tahmini_bina_yuksekligi` | btree | False | False | True | 81,199,104 | `CREATE INDEX idx_binalar_tahmini_bina_yuksekligi ON public.binalar USING btree (tahmini_bina_yuksekligi)` |
| `idx_binalar_dsm_yukseklik` | btree | False | False | True | 50,765,824 | `CREATE INDEX idx_binalar_dsm_yukseklik ON public.binalar USING btree (dsm_yukseklik DESC) WHERE (dsm_yukseklik IS NOT NULL)` |
| `idx_binalar_gem15_sample_geometry` | gist | False | False | True | 46,407,680 | `CREATE INDEX idx_binalar_gem15_sample_geometry ON public.binalar USING gist (gem15_sample_geometry) WHERE (gem15_sample_geometry IS NOT NULL)` |
| `idx_binalar_name` | btree | False | False | True | 36,413,440 | `CREATE INDEX idx_binalar_name ON public.binalar USING btree (name)` |
| `idx_binalar_mahalle_id` | btree | False | False | True | 28,917,760 | `CREATE INDEX idx_binalar_mahalle_id ON public.binalar USING btree (mahalle_id)` |
| `idx_binalar_gem15_ndsm_p05` | btree | False | False | True | 25,165,824 | `CREATE INDEX idx_binalar_gem15_ndsm_p05 ON public.binalar USING btree (gem15_ndsm_p05) WHERE (gem15_ndsm_p05 IS NOT NULL)` |
| `idx_binalar_gem15_dsm` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_dsm ON public.binalar USING btree (gem15_dsm) WHERE (gem15_dsm IS NOT NULL)` |
| `idx_binalar_gem15_lower_deviation` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_lower_deviation ON public.binalar USING btree (gem15_lower_deviation) WHERE (gem15_lower_deviation IS NOT NULL)` |
| `idx_binalar_gem15_upper_deviation` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_upper_deviation ON public.binalar USING btree (gem15_upper_deviation) WHERE (gem15_upper_deviation IS NOT NULL)` |
| `idx_binalar_gem15_percentile_spread` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_percentile_spread ON public.binalar USING btree (gem15_percentile_spread) WHERE (gem15_percentile_spread IS NOT NULL)` |
| `idx_binalar_gem15_ndsm_p95` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_ndsm_p95 ON public.binalar USING btree (gem15_ndsm_p95) WHERE (gem15_ndsm_p95 IS NOT NULL)` |
| `idx_binalar_gem15_ndsm_p50` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_ndsm_p50 ON public.binalar USING btree (gem15_ndsm_p50) WHERE (gem15_ndsm_p50 IS NOT NULL)` |
| `idx_binalar_gem15_ndsm` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_ndsm ON public.binalar USING btree (gem15_ndsm) WHERE (gem15_ndsm IS NOT NULL)` |
| `idx_binalar_gem15_dsm_std` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_dsm_std ON public.binalar USING btree (gem15_dsm_std) WHERE (gem15_dsm_std IS NOT NULL)` |
| `idx_binalar_gem15_dsm_p95` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_dsm_p95 ON public.binalar USING btree (gem15_dsm_p95) WHERE (gem15_dsm_p95 IS NOT NULL)` |
| `idx_binalar_gem15_dsm_p50` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_dsm_p50 ON public.binalar USING btree (gem15_dsm_p50) WHERE (gem15_dsm_p50 IS NOT NULL)` |
| `idx_binalar_gem15_dsm_p05` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_dsm_p05 ON public.binalar USING btree (gem15_dsm_p05) WHERE (gem15_dsm_p05 IS NOT NULL)` |
| `idx_binalar_gem15_dtm` | btree | False | False | True | 25,157,632 | `CREATE INDEX idx_binalar_gem15_dtm ON public.binalar USING btree (gem15_dtm) WHERE (gem15_dtm IS NOT NULL)` |
| `idx_binalar_gem15_height_gain` | btree | False | False | True | 25,149,440 | `CREATE INDEX idx_binalar_gem15_height_gain ON public.binalar USING btree (gem15_height_gain) WHERE (gem15_height_gain IS NOT NULL)` |
| `idx_binalar_gem15_center_ndsm_p95` | btree | False | False | True | 25,149,440 | `CREATE INDEX idx_binalar_gem15_center_ndsm_p95 ON public.binalar USING btree (gem15_center_ndsm_p95) WHERE (gem15_center_ndsm_p95 IS NOT NULL)` |
| `idx_binalar_yol_id` | btree | False | False | True | 22,814,720 | `CREATE INDEX idx_binalar_yol_id ON public.binalar USING btree (yol_id)` |
| `idx_binalar_yol_mahalle` | btree | False | False | True | 22,355,968 | `CREATE INDEX idx_binalar_yol_mahalle ON public.binalar USING btree (yol_id, mahalle_id)` |
| `idx_binalar_gem15_offset_x` | btree | False | False | True | 7,766,016 | `CREATE INDEX idx_binalar_gem15_offset_x ON public.binalar USING btree (gem15_offset_x) WHERE (gem15_offset_x IS NOT NULL)` |
| `idx_binalar_gem15_offset_y` | btree | False | False | True | 7,766,016 | `CREATE INDEX idx_binalar_gem15_offset_y ON public.binalar USING btree (gem15_offset_y) WHERE (gem15_offset_y IS NOT NULL)` |

### public.ilceler

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `ilceler_pkey` | btree | True | True | True | 16,384 | `CREATE UNIQUE INDEX ilceler_pkey ON public.ilceler USING btree (id)` |
| `idx_ilceler_il_id` | btree | False | False | True | 16,384 | `CREATE INDEX idx_ilceler_il_id ON public.ilceler USING btree (il_id)` |
| `idx_ilceler_geometry` | gist | False | False | True | 8,192 | `CREATE INDEX idx_ilceler_geometry ON public.ilceler USING gist (geometry)` |

### public.iller

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `iller_pkey` | btree | True | True | True | 16,384 | `CREATE UNIQUE INDEX iller_pkey ON public.iller USING btree (id)` |
| `idx_iller_geometry` | gist | False | False | True | 8,192 | `CREATE INDEX idx_iller_geometry ON public.iller USING gist (geometry)` |

### public.internet_performans_analizi

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `sidx_internet_performans_analizi_geom` | gist | False | False | True | 188,416 | `CREATE INDEX sidx_internet_performans_analizi_geom ON public.internet_performans_analizi USING gist (geom)` |
| `internet_performans_analizi_pkey` | btree | True | True | True | 114,688 | `CREATE UNIQUE INDEX internet_performans_analizi_pkey ON public.internet_performans_analizi USING btree (id)` |

### public.mahalle_internet_performansi

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `idx_mahalle_internet_geometry` | gist | False | False | True | 65,536 | `CREATE INDEX idx_mahalle_internet_geometry ON public.mahalle_internet_performansi USING gist (geometry)` |
| `idx_mahalle_internet_id` | btree | False | True | True | 49,152 | `CREATE UNIQUE INDEX idx_mahalle_internet_id ON public.mahalle_internet_performansi USING btree (mahalle_id)` |
| `idx_mahalle_internet_download` | btree | False | False | True | 40,960 | `CREATE INDEX idx_mahalle_internet_download ON public.mahalle_internet_performansi USING btree (download_mbps)` |

### public.mahalleler

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `idx_mahalleler_geometry` | gist | False | False | True | 65,536 | `CREATE INDEX idx_mahalleler_geometry ON public.mahalleler USING gist (geometry)` |
| `mahalleler_pkey` | btree | True | True | True | 57,344 | `CREATE UNIQUE INDEX mahalleler_pkey ON public.mahalleler USING btree (id)` |
| `idx_mahalleler_ilce_id` | btree | False | False | True | 16,384 | `CREATE INDEX idx_mahalleler_ilce_id ON public.mahalleler USING btree (ilce_id)` |

### public.pop_adaylari

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `idx_pop_adaylari_gem15_ndsm_p95` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_gem15_ndsm_p95 ON public.pop_adaylari USING btree (gem15_ndsm_p95 DESC) WHERE (gem15_ndsm_p95 IS NOT NULL)` |
| `pop_adaylari_pkey` | btree | True | True | True | 16,384 | `CREATE UNIQUE INDEX pop_adaylari_pkey ON public.pop_adaylari USING btree (id)` |
| `idx_pop_adaylari_mahalle_id` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_mahalle_id ON public.pop_adaylari USING btree (mahalle_id)` |
| `idx_pop_adaylari_aday_turu` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_aday_turu ON public.pop_adaylari USING btree (aday_turu)` |
| `idx_pop_adaylari_yol_mahalle` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_yol_mahalle ON public.pop_adaylari USING btree (yol_id, mahalle_id)` |
| `idx_pop_adaylari_gem15_dtm` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_gem15_dtm ON public.pop_adaylari USING btree (gem15_dtm DESC) WHERE (gem15_dtm IS NOT NULL)` |
| `idx_pop_adaylari_mahalle_los_visible` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_mahalle_los_visible ON public.pop_adaylari USING btree (mahalle_id, los_visible_buildings DESC) WHERE (los_visible_buildings IS NOT NULL)` |
| `idx_pop_adaylari_gem15_dsm_p95` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_gem15_dsm_p95 ON public.pop_adaylari USING btree (gem15_dsm_p95 DESC) WHERE (gem15_dsm_p95 IS NOT NULL)` |
| `idx_pop_adaylari_gdal_visibility_ratio` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_gdal_visibility_ratio ON public.pop_adaylari USING btree (gdal_visibility_ratio DESC) WHERE (gdal_visibility_ratio IS NOT NULL)` |
| `idx_pop_adaylari_los_visible_buildings` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_los_visible_buildings ON public.pop_adaylari USING btree (los_visible_buildings DESC) WHERE (los_visible_buildings IS NOT NULL)` |
| `idx_pop_adaylari_los_visibility_ratio` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_los_visibility_ratio ON public.pop_adaylari USING btree (los_visibility_ratio DESC) WHERE (los_visibility_ratio IS NOT NULL)` |
| `idx_pop_adaylari_target_buildings` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_target_buildings ON public.pop_adaylari USING btree (target_buildings DESC) WHERE (target_buildings IS NOT NULL)` |
| `idx_pop_adaylari_analysis_run_rank` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_analysis_run_rank ON public.pop_adaylari USING btree (analysis_run_id, optimization_rank) WHERE (analysis_run_id IS NOT NULL)` |
| `idx_pop_adaylari_gdal_visible_buildings` | btree | False | False | True | 16,384 | `CREATE INDEX idx_pop_adaylari_gdal_visible_buildings ON public.pop_adaylari USING btree (gdal_visible_buildings DESC) WHERE (gdal_visible_buildings IS NOT NULL)` |
| `idx_pop_adaylari_gem15_sample_geometry` | gist | False | False | True | 8,192 | `CREATE INDEX idx_pop_adaylari_gem15_sample_geometry ON public.pop_adaylari USING gist (gem15_sample_geometry) WHERE (gem15_sample_geometry IS NOT NULL)` |
| `idx_pop_adaylari_geometry_utm` | gist | False | False | True | 8,192 | `CREATE INDEX idx_pop_adaylari_geometry_utm ON public.pop_adaylari USING gist (geometry_utm) WHERE (geometry_utm IS NOT NULL)` |
| `idx_pop_adaylari_geometry` | gist | False | False | True | 8,192 | `CREATE INDEX idx_pop_adaylari_geometry ON public.pop_adaylari USING gist (geometry)` |

### public.spatial_ref_sys

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `spatial_ref_sys_pkey` | btree | True | True | True | 212,992 | `CREATE UNIQUE INDEX spatial_ref_sys_pkey ON public.spatial_ref_sys USING btree (srid)` |

### public.yol_scraper_state

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `yol_scraper_state_pkey` | btree | True | True | True | 57,344 | `CREATE UNIQUE INDEX yol_scraper_state_pkey ON public.yol_scraper_state USING btree (mahalle_id)` |
| `idx_yol_state_status` | btree | False | False | True | 16,384 | `CREATE INDEX idx_yol_state_status ON public.yol_scraper_state USING btree (status)` |

### public.yollar

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `pk_yollar` | btree | True | True | True | 2,752,512 | `CREATE UNIQUE INDEX pk_yollar ON public.yollar USING btree (id, mahalle_id)` |
| `idx_yollar_geometry` | gist | False | False | True | 1,851,392 | `CREATE INDEX idx_yollar_geometry ON public.yollar USING gist (geometry)` |
| `idx_yollar_name` | btree | False | False | True | 1,482,752 | `CREATE INDEX idx_yollar_name ON public.yollar USING btree (name)` |
| `idx_yollar_mahalle_id` | btree | False | False | True | 425,984 | `CREATE INDEX idx_yollar_mahalle_id ON public.yollar USING btree (mahalle_id)` |

### terrain.dsm_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `dsm_antalya_st_convexhull_idx` | gist | False | False | True | 57,344 | `CREATE INDEX dsm_antalya_st_convexhull_idx ON terrain.dsm_antalya USING gist (st_convexhull(rast))` |
| `dsm_antalya_pkey` | btree | True | True | True | 40,960 | `CREATE UNIQUE INDEX dsm_antalya_pkey ON terrain.dsm_antalya USING btree (rid)` |

### terrain.dtm_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `dtm_antalya_st_convexhull_idx` | gist | False | False | True | 40,960 | `CREATE INDEX dtm_antalya_st_convexhull_idx ON terrain.dtm_antalya USING gist (st_convexhull(rast))` |
| `dtm_antalya_pkey` | btree | True | True | True | 32,768 | `CREATE UNIQUE INDEX dtm_antalya_pkey ON terrain.dtm_antalya USING btree (rid)` |

### terrain.gem15_v11_anomaly_mask_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_anomaly_mask_antalya_st_convexhull_idx` | gist | False | False | True | 942,080 | `CREATE INDEX gem15_v11_anomaly_mask_antalya_st_convexhull_idx ON terrain.gem15_v11_anomaly_mask_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_anomaly_mask_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_anomaly_mask_antalya_pkey ON terrain.gem15_v11_anomaly_mask_antalya USING btree (rid)` |

### terrain.gem15_v11_aspect_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_aspect_antalya_st_convexhull_idx` | gist | False | False | True | 925,696 | `CREATE INDEX gem15_v11_aspect_antalya_st_convexhull_idx ON terrain.gem15_v11_aspect_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_aspect_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_aspect_antalya_pkey ON terrain.gem15_v11_aspect_antalya USING btree (rid)` |

### terrain.gem15_v11_dsm_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_dsm_antalya_st_convexhull_idx` | gist | False | False | True | 942,080 | `CREATE INDEX gem15_v11_dsm_antalya_st_convexhull_idx ON terrain.gem15_v11_dsm_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_dsm_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_dsm_antalya_pkey ON terrain.gem15_v11_dsm_antalya USING btree (rid)` |

### terrain.gem15_v11_dtm_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_dtm_antalya_st_convexhull_idx` | gist | False | False | True | 942,080 | `CREATE INDEX gem15_v11_dtm_antalya_st_convexhull_idx ON terrain.gem15_v11_dtm_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_dtm_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_dtm_antalya_pkey ON terrain.gem15_v11_dtm_antalya USING btree (rid)` |

### terrain.gem15_v11_hillshade_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_hillshade_antalya_st_convexhull_idx` | gist | False | False | True | 925,696 | `CREATE INDEX gem15_v11_hillshade_antalya_st_convexhull_idx ON terrain.gem15_v11_hillshade_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_hillshade_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_hillshade_antalya_pkey ON terrain.gem15_v11_hillshade_antalya USING btree (rid)` |

### terrain.gem15_v11_lower_deviation_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_lower_deviation_antalya_st_convexhull_idx` | gist | False | False | True | 942,080 | `CREATE INDEX gem15_v11_lower_deviation_antalya_st_convexhull_idx ON terrain.gem15_v11_lower_deviation_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_lower_deviation_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_lower_deviation_antalya_pkey ON terrain.gem15_v11_lower_deviation_antalya USING btree (rid)` |

### terrain.gem15_v11_ndsm_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_ndsm_antalya_st_convexhull_idx` | gist | False | False | True | 942,080 | `CREATE INDEX gem15_v11_ndsm_antalya_st_convexhull_idx ON terrain.gem15_v11_ndsm_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_ndsm_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_ndsm_antalya_pkey ON terrain.gem15_v11_ndsm_antalya USING btree (rid)` |

### terrain.gem15_v11_ndsm_p05_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_ndsm_p05_antalya_st_convexhull_idx` | gist | False | False | True | 942,080 | `CREATE INDEX gem15_v11_ndsm_p05_antalya_st_convexhull_idx ON terrain.gem15_v11_ndsm_p05_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_ndsm_p05_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_ndsm_p05_antalya_pkey ON terrain.gem15_v11_ndsm_p05_antalya USING btree (rid)` |

### terrain.gem15_v11_ndsm_p50_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_ndsm_p50_antalya_st_convexhull_idx` | gist | False | False | True | 942,080 | `CREATE INDEX gem15_v11_ndsm_p50_antalya_st_convexhull_idx ON terrain.gem15_v11_ndsm_p50_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_ndsm_p50_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_ndsm_p50_antalya_pkey ON terrain.gem15_v11_ndsm_p50_antalya USING btree (rid)` |

### terrain.gem15_v11_ndsm_p95_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_ndsm_p95_antalya_st_convexhull_idx` | gist | False | False | True | 942,080 | `CREATE INDEX gem15_v11_ndsm_p95_antalya_st_convexhull_idx ON terrain.gem15_v11_ndsm_p95_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_ndsm_p95_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_ndsm_p95_antalya_pkey ON terrain.gem15_v11_ndsm_p95_antalya USING btree (rid)` |

### terrain.gem15_v11_nodata_mask_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_nodata_mask_antalya_st_convexhull_idx` | gist | False | False | True | 933,888 | `CREATE INDEX gem15_v11_nodata_mask_antalya_st_convexhull_idx ON terrain.gem15_v11_nodata_mask_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_nodata_mask_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_nodata_mask_antalya_pkey ON terrain.gem15_v11_nodata_mask_antalya USING btree (rid)` |

### terrain.gem15_v11_percentile_spread_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_percentile_spread_antalya_st_convexhull_idx` | gist | False | False | True | 942,080 | `CREATE INDEX gem15_v11_percentile_spread_antalya_st_convexhull_idx ON terrain.gem15_v11_percentile_spread_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_percentile_spread_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_percentile_spread_antalya_pkey ON terrain.gem15_v11_percentile_spread_antalya USING btree (rid)` |

### terrain.gem15_v11_slope_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_slope_antalya_st_convexhull_idx` | gist | False | False | True | 925,696 | `CREATE INDEX gem15_v11_slope_antalya_st_convexhull_idx ON terrain.gem15_v11_slope_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_slope_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_slope_antalya_pkey ON terrain.gem15_v11_slope_antalya USING btree (rid)` |

### terrain.gem15_v11_upper_deviation_antalya

| Index | Method | Primary | Unique | Valid | Bytes | Exact definition |
| --- | --- | --- | --- | --- | --- | --- |
| `gem15_v11_upper_deviation_antalya_st_convexhull_idx` | gist | False | False | True | 942,080 | `CREATE INDEX gem15_v11_upper_deviation_antalya_st_convexhull_idx ON terrain.gem15_v11_upper_deviation_antalya USING gist (st_convexhull(rast))` |
| `gem15_v11_upper_deviation_antalya_pkey` | btree | True | True | True | 532,480 | `CREATE UNIQUE INDEX gem15_v11_upper_deviation_antalya_pkey ON terrain.gem15_v11_upper_deviation_antalya USING btree (rid)` |
