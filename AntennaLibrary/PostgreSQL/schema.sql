-- WispPlanner Antenna Library — isolated schema; no existing tables modified.
CREATE SCHEMA IF NOT EXISTS antenna_library;
CREATE TABLE IF NOT EXISTS antenna_library.patterns (
  pattern_sha256 char(64) NOT NULL,
  manufacturer text NOT NULL,
  model_name text NOT NULL,
  antenna_category text NOT NULL,
  polarization text NOT NULL,
  source_archive text NOT NULL,
  source_member text NOT NULL,
  source_format text NOT NULL,
  sample_count integer NOT NULL CHECK(sample_count > 0),
  quality_status text NOT NULL,
  angle_mapping text NOT NULL,
  value_semantics text NOT NULL,
  technical_specs jsonb NOT NULL DEFAULT '{}'::jsonb,
  samples jsonb NOT NULL,
  imported_at timestamptz NOT NULL DEFAULT now(),
  PRIMARY KEY (pattern_sha256, manufacturer, model_name, polarization, source_member)
);
CREATE INDEX IF NOT EXISTS idx_antenna_patterns_model ON antenna_library.patterns(manufacturer,model_name);
-- Samples are stored as original arrays or explicit angle objects in JSONB;
-- no unsupported assumptions about 719/720 layout or absolute gain are made.
