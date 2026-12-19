# WispPlanner Antenna Library — import package

This package was generated from **16 user-uploaded ZIP archives**, not from downloaded or inferred datasets.

## Inventory
- Archives: 16
- Extracted source files: 55
- Parsed pattern records: 47
- Pattern formats: {'.ant': 20, '.csv': 27}
- Manufacturer counts: {'RFElements': 39, 'Ubiquiti': 8}
- Validation warnings: {'unexpected_sample_count': 2}

## Structure
- `Original/`: untouched original ZIP archives, grouped by manufacturer and family.
- `Extracted/`: archive contents, each archive in its own directory.
- `Normalized/Patterns/`: one JSON file per parsed pattern, retaining every original numeric value.
- `Normalized/AntennaModels.json`: searchable metadata catalog without duplicating large arrays.
- `Reports/AntennaInventory.csv`: inventory of parsed patterns.
- `Reports/SourceFiles.json`: all extracted file names and hashes.
- `Reports/ValidationWarnings.json`: warnings requiring review.
- `PostgreSQL/schema.sql`: isolated antenna_library schema.
- `PostgreSQL/import.sql`: insert data, idempotent by composite model/source/hash key.

## PostgreSQL 18
Use pgAdmin Query Tool or psql to execute `schema.sql` and then `import.sql` in the `wisp_planner` database.
Example in Windows PowerShell with PostgreSQL bin directory in PATH:
```
psql -h localhost -U postgres -d wisp_planner -v ON_ERROR_STOP=1 -f PostgreSQL/schema.sql
psql -h localhost -U postgres -d wisp_planner -v ON_ERROR_STOP=1 -f PostgreSQL/import.sql
```
Review before executing; no SQL has been run on your database by ChatGPT.

## CRITICAL limitations
- Some `.ant` files contain 719 rather than 720 samples. They are preserved and flagged; missing samples are NOT invented.
- `.ant` raw 720-sample ordering is not asserted to be horizontal + vertical without vendor confirmation.
- `.msi` text files include metadata and angle tables, but their numeric sign convention is NOT assumed to equal `.ant` sign convention.
- CSV files include explicit angle columns and manufacturer-provided nominal gain, beamwidth and frequency metadata.
- CSV `Azimuth Gain (dBi)` and `Elevation Gain (dBi)` labels are preserved, but their reference convention is NOT independently verified.
- `model_name` reflects archive filename/model naming and may not be the exact manufacturer SKU in all cases.
- Some CSV models have no matching standalone ZIP; they remain separate legitimate catalog entries.
- These patterns are not ready for validated RF link-budget computation until angular conventions, gains, polarization, device models and legal EIRP are confirmed.
- This package contains only the uploaded files; Horn-5 PDFs and previous-turn `.ant` files are not included.
