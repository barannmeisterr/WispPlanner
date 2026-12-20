
# WispPlanner

# Antalya Integrated Geospatial Database (AIGD)

[![DOI](https://zenodo.org/badge/DOI/10.5281/zenodo.25448449.svg)](https://doi.org/10.5281/zenodo.25448449)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-18.6-336791?logo=postgresql&logoColor=white)
![PostGIS](https://img.shields.io/badge/PostGIS-3.6.2-4169E1)
![Dataset Version](https://img.shields.io/badge/Dataset-v1.0.0-blue)
![Database Size](https://img.shields.io/badge/Database_Size-7.97_GiB-orange)
![Building Records](https://img.shields.io/badge/Building_Records-1.12M-green)
![Spatial Resolution](https://img.shields.io/badge/Spatial_Resolution-15m-success)

A Large-Scale Integrated PostgreSQL/PostGIS Database for
Geospatial Data Engineering, Terrain Analysis,
Telecommunications, and Spatial Computing.


WispPlanner is a Geospatial Wireless Network Planning and Optimization System designed to address complex infrastructure planning problems in the Wireless Internet Service Provider (WISP) industry through mathematical modeling, spatial data engineering, and algorithm-driven decision-making.

The project originated from real-world challenges encountered during field research and regional network expansion operations, particularly the identification of suitable Point of Presence (POP) locations for Point-to-Multipoint (PTMP) wireless network deployments.

Traditional POP discovery processes rely heavily on manual field surveys, physical building inspections, visual assessments, and human decision-making. These methods can be time-consuming, difficult to scale across large geographical areas, and insufficient for systematically evaluating thousands of potential infrastructure locations.

WispPlanner was independently developed to transform this conventional approach into a computational, data-driven network planning process.

The platform integrates approximately 1.12 million building address records across Antalya, Türkiye, hierarchical administrative address data, and 15-meter-resolution GEM-15 digital elevation models within a centralized PostgreSQL/PostGIS spatial database.

One of the core objectives of WispPlanner is to identify the most suitable Point of Presence (POP) location within a selected geographical region. The platform combines building height estimation, minimum candidate spacing constraints, terrain and surface elevation analysis, GDAL viewshed analysis, STRtree spatial indexing, and parallel Line-of-Sight (LOS) computations to systematically evaluate potential POP locations. Candidates are ranked according to the number of visible target buildings, visibility ratio, and building height, enabling the selection of the most promising central POP location for a star-topology wireless network.

To efficiently process large-scale geospatial datasets, the platform implements a memory-oriented computational architecture based on shared in-memory data structures, STRtree spatial indexing, zero-copy raster views, precomputation, and CPU-based parallel processing.

Beyond automated POP discovery, WispPlanner implements geometric sector optimization to determine suitable antenna orientations and geographical coverage configurations. The platform evaluates single 90-degree sectors, single 120-degree sectors, omnidirectional coverage, and four-sector 90-degree configurations using angular sorting, circular sliding window algorithms, and target building distribution analysis.

Additionally, the platform performs radiation pattern-based RF antenna optimization using real antenna gain patterns, azimuth search, circular interpolation, free-space path loss (FSPL), received signal power, and RF link budget calculations to identify suitable antenna models and orientations.

Developed using C#, .NET 8, ASP.NET Core, and PostgreSQL/PostGIS, the platform follows Clean Architecture principles and emphasizes modularity, computational efficiency, memory optimization, maintainability, and separation of concerns.

The primary objective of WispPlanner is to reduce dependency on manual infrastructure discovery and provide an algorithm-driven decision-support platform for identifying promising POP locations and optimizing wireless network deployments before physical field validation and infrastructure investment.

## Table of Contents

- [Problem Statement](#problem-statement)
- [Author](#author)
- [Project Objectives](#project-objectives)
  - [Primary Objectives](#primary-objectives)
  - [Technical Objectives](#technical-objectives)
- [Features](#features)
  - [Automatic Optimal POP Site Discovery](#automatic-optimal-pop-site-discovery)
  - [Automatic Geometric Sector Optimization](#automatic-geometric-sector-optimization)
  - [Automatic RF Antenna Optimization](#automatic-rf-antenna-optimization)
  - [Antenna Pattern Library](#antenna-pattern-library)
  - [Neighborhood-Level Internet Performance Analysis](#neighborhood-level-internet-performance-analysis)
  - [Neighborhood Terrain and Building Statistics](#neighborhood-terrain-and-building-statistics)
  - [POP Candidate Management](#pop-candidate-management)
  - [Hierarchical Address Management](#hierarchical-address-management)
  - [Interactive Geospatial Visualization](#interactive-geospatial-visualization)
  - [Geospatial Data Management](#geospatial-data-management)
  - [High-Performance In-Memory Computing](#high-performance-in-memory-computing)
  - [Parallel Computing](#parallel-computing)
  - [Modular Software Architecture](#modular-software-architecture)
- [Tech Stack](#tech-stack)
  - [Programming Languages](#programming-languages)
  - [Backend Technologies](#backend-technologies)
  - [Geospatial Technologies, Libraries and Data Structures](#geospatial-technologies-libraries-and-data-structures)
  - [Geospatial Technologies and Libraries](#geospatial-technologies-and-libraries)
  - [Computational Technologies](#computational-technologies)
  - [Development and Database Management Tools](#development-and-database-management-tools)
  - [Architectural and Engineering Principles](#architectural-and-engineering-principles)
- [System Architecture](#system-architecture)
  - [Architectural Overview](#architectural-overview)
  - [Presentation Layer](#presentation-layer)
  - [Application Layer](#application-layer)
  - [Domain Layer](#domain-layer)
  - [Infrastructure Layer](#infrastructure-layer)
  - [Dependency Injection](#dependency-injection)
  - [Repository Pattern](#repository-pattern)
  - [POP Discovery Execution Workflow](#pop-discovery-execution-workflow)
  - [Shared In-Memory Computational Architecture](#shared-in-memory-computational-architecture)
  - [Architectural Characteristics](#architectural-characteristics)
- [Database Architecture](#database-architecture)
  - [Database Overview](#database-overview)
  - [Database Schema Organization](#database-schema-organization)
  - [Administrative Address Data Model](#administrative-address-data-model)
  - [Building Data Model](#building-data-model)
  - [GEM-15 Building Elevation Attributes](#gem-15-building-elevation-attributes)
  - [POP Candidate Data Model](#pop-candidate-data-model)
  - [Terrain Raster Schema](#terrain-raster-schema)
  - [Raster Storage Architecture](#raster-storage-architecture)
  - [Database-Side Geospatial Processing](#database-side-geospatial-processing)
  - [Internet Performance Data Model](#internet-performance-data-model)
  - [Antenna Library Schema](#antenna-library-schema)
  - [Indexing Strategy](#indexing-strategy)
  - [Data Integrity and Persistence](#data-integrity-and-persistence)
- [Geospatial Data Sources](#geospatial-data-sources)
  - [Data Source Overview](#data-source-overview)
  - [TKGM MEGSIS Administrative and Building Data](#tkgm-megsis-administrative-and-building-data)
  - [GEM-15 Digital Elevation Models](#gem-15-digital-elevation-models)
  - [Digital Surface Model (DSM)](#digital-surface-model-dsm)
  - [Digital Terrain Model (DTM)](#digital-terrain-model-dtm)
  - [GEM-15 Elevation Bands](#gem-15-elevation-bands)
  - [Normalized Digital Surface Models](#normalized-digital-surface-models)
  - [Derived Terrain and Surface Datasets](#derived-terrain-and-surface-datasets)
  - [Spatial Coordinate Reference Systems](#spatial-coordinate-reference-systems)
  - [Raster Data Preparation Pipeline](#raster-data-preparation-pipeline)
  - [Raster Grid Characteristics](#raster-grid-characteristics)
  - [Building Elevation Precomputation](#building-elevation-precomputation)
  - [Internet Performance Data](#internet-performance-data)
  - [Antenna Radiation Pattern Data](#antenna-radiation-pattern-data)
  - [Data Quality and Engineering Limitations](#data-quality-and-engineering-limitations)
- [Algorithms and Optimization Methods](#algorithms-and-optimization-methods)
  - [Automatic Optimal POP Site Discovery](#automatic-optimal-pop-site-discovery-1)
    - [1. End-to-End Algorithm Workflow](#1-end-to-end-algorithm-workflow)
    - [2. Geospatial Data Acquisition](#2-geospatial-data-acquisition)
    - [3. Digital Elevation Model Integration](#3-digital-elevation-model-integration)
    - [4. Spatial Coordinate System Transformation](#4-spatial-coordinate-system-transformation)
    - [5. Building Height Precomputation](#5-building-height-precomputation)
      - [Neighborhood-Based Raster Sampling](#neighborhood-based-raster-sampling)
    - [6. Neighborhood Selection and Geospatial Statistics](#6-neighborhood-selection-and-geospatial-statistics)
    - [7. Height-Based Candidate Selection](#7-height-based-candidate-selection)
      - [Height-First Filtering and Ranking](#height-first-filtering-and-ranking)
      - [Minimum Spatial Separation](#minimum-spatial-separation)
    - [8. GDAL Viewshed Analysis](#8-gdal-viewshed-analysis)
      - [NoData-Aware Raster Visibility](#nodata-aware-raster-visibility)
      - [Viewshed Statistics](#viewshed-statistics)
    - [9. Shared Spatial Analysis Buffer](#9-shared-spatial-analysis-buffer)
    - [10. Shared In-Memory Computational Architecture](#10-shared-in-memory-computational-architecture)
    - [11. RasterGrid — Contiguous In-Memory Raster Storage](#11-rastergrid--contiguous-in-memory-raster-storage)
      - [Observed Raster Memory Usage](#observed-raster-memory-usage)
    - [12. RasterGridView — Zero-Copy Raster Views](#12-rastergridview--zero-copy-raster-views)
      - [Zero-Copy View Validation](#zero-copy-view-validation)
    - [13. STRtree Spatial Indexing](#13-strtree-spatial-indexing)
      - [Two-Stage Radius Query](#two-stage-radius-query)
    - [14. Building-to-Building Line-of-Sight Analysis](#14-building-to-building-line-of-sight-analysis)
      - [14.1. Geometry and Distance Validation](#141-geometry-and-distance-validation)
      - [14.2. Three-Dimensional Line Interpolation](#142-three-dimensional-line-interpolation)
      - [14.3. Fixed-Step Line Sampling](#143-fixed-step-line-sampling)
      - [14.4. Early Termination](#144-early-termination)
      - [14.5. NoData-Aware LOS Classification](#145-nodata-aware-los-classification)
    - [15. CPU-Based Parallel Computing](#15-cpu-based-parallel-computing)
    - [16. Performance Benchmarking and Validation](#16-performance-benchmarking-and-validation)
      - [Workload Characteristics](#workload-characteristics)
      - [Execution Strategy Comparison](#execution-strategy-comparison)
    - [17. Visibility-Based Candidate Ranking and Optimization](#17-visibility-based-candidate-ranking-and-optimization)
      - [Example: Yeniköy POP Discovery](#example-yeniköy-pop-discovery)
    - [18. Result Generation, API Integration, and Persistence](#18-result-generation-api-integration-and-persistence)
    - [19. Scope and Engineering Limitations](#19-scope-and-engineering-limitations)
  - [Automatic Geometric Sector Optimization](#automatic-geometric-sector-optimization-1)
    - [1. End-to-End Algorithm Workflow](#1-end-to-end-algorithm-workflow-1)
    - [2. Supported Sector Configurations](#2-supported-sector-configurations)
    - [3. Geospatial Target Acquisition](#3-geospatial-target-acquisition)
    - [4. Angular Representation and Azimuth Normalization](#4-angular-representation-and-azimuth-normalization)
    - [5. Angular Sorting](#5-angular-sorting)
    - [6. Circular Array Data Structure](#6-circular-array-data-structure)
    - [7. Sliding Window Algorithm](#7-sliding-window-algorithm)
    - [8. Two-Pointers Technique](#8-two-pointers-technique)
    - [9. Automatic 90-Degree Sector Optimization](#9-automatic-90-degree-sector-optimization)
    - [10. Automatic 120-Degree Sector Optimization](#10-automatic-120-degree-sector-optimization)
    - [11. Omnidirectional Coverage Evaluation](#11-omnidirectional-coverage-evaluation)
    - [12. Four-Sector Configuration Optimization](#12-four-sector-configuration-optimization)
    - [13. Constant-Time Sector Assignment](#13-constant-time-sector-assignment)
    - [14. Rotational Symmetry and Search Space Reduction](#14-rotational-symmetry-and-search-space-reduction)
    - [15. Minimax Sector Distribution Optimization](#15-minimax-sector-distribution-optimization)
    - [16. Sum of Squares Minimization](#16-sum-of-squares-minimization)
    - [17. Lexicographic Optimization](#17-lexicographic-optimization)
    - [18. Four-Sector Rotation Search Algorithm](#18-four-sector-rotation-search-algorithm)
    - [19. Geometrical Coverage Statistics](#19-geometrical-coverage-statistics)
    - [20. Computational Complexity Analysis](#20-computational-complexity-analysis)
      - [Sliding Window versus Naive Interval Search](#sliding-window-versus-naive-interval-search)
      - [Theoretical Operation Count Comparison](#theoretical-operation-count-comparison)
    - [21. Data Structures and Algorithmic Techniques](#21-data-structures-and-algorithmic-techniques)
    - [22. In-Memory Computational Processing](#22-in-memory-computational-processing)
    - [23. Software Architecture and API Integration](#23-software-architecture-and-api-integration)
    - [24. Scope and Engineering Limitations](#24-scope-and-engineering-limitations)
  - [Automatic RF Antenna Optimization](#automatic-rf-antenna-optimization-1)
    - [1. End-to-End Algorithm Workflow](#1-end-to-end-algorithm-workflow-2)
    - [2. Geometric Sector Optimization versus RF Antenna Optimization](#2-geometric-sector-optimization-versus-rf-antenna-optimization)
    - [3. Optimization Input Parameters](#3-optimization-input-parameters)
    - [4. Geospatial Target Acquisition](#4-geospatial-target-acquisition)
    - [5. Antenna Radiation Pattern Library](#5-antenna-radiation-pattern-library)
    - [6. Antenna Pattern Quality Validation](#6-antenna-pattern-quality-validation)
    - [7. Frequency Compatibility Filtering](#7-frequency-compatibility-filtering)
    - [8. POP Antenna Height Validation](#8-pop-antenna-height-validation)
    - [9. Absolute POP Antenna Elevation](#9-absolute-pop-antenna-elevation)
    - [10. Individual Subscriber Antenna Elevation](#10-individual-subscriber-antenna-elevation)
    - [11. Three-Dimensional Link Distance Calculation](#11-three-dimensional-link-distance-calculation)
    - [12. Missing Elevation Data and Horizontal Distance Fallback](#12-missing-elevation-data-and-horizontal-distance-fallback)
    - [13. Link Distance Precomputation](#13-link-distance-precomputation)
    - [14. Radiation Pattern Sample Representation](#14-radiation-pattern-sample-representation)
    - [15. Radiation Pattern Parsing and Angular Sorting](#15-radiation-pattern-parsing-and-angular-sorting)
    - [16. Antenna Azimuth Search Space](#16-antenna-azimuth-search-space)
    - [17. Relative Azimuth Calculation](#17-relative-azimuth-calculation)
    - [18. Binary Search for Radiation Pattern Evaluation](#18-binary-search-for-radiation-pattern-evaluation)
    - [19. Circular Linear Interpolation](#19-circular-linear-interpolation)
    - [20. Circular Boundary Handling](#20-circular-boundary-handling)
    - [21. Directional Antenna Gain Evaluation](#21-directional-antenna-gain-evaluation)
    - [22. Optional Directional EIRP Filtering](#22-optional-directional-eirp-filtering)
    - [23. Free-Space Path Loss](#23-free-space-path-loss)
    - [24. Radio Link Budget Model](#24-radio-link-budget-model)
    - [25. Received Signal Power Calculation](#25-received-signal-power-calculation)
    - [26. Receiver Sensitivity and Link Margin](#26-receiver-sensitivity-and-link-margin)
    - [27. Fade Margin and RF Link Viability](#27-fade-margin-and-rf-link-viability)
    - [28. Multi-Antenna Discrete Exhaustive Search](#28-multi-antenna-discrete-exhaustive-search)
    - [29. Reachable Building Count Maximization](#29-reachable-building-count-maximization)
    - [30. Average Received Signal Power](#30-average-received-signal-power)
    - [31. Average Link Margin](#31-average-link-margin)
    - [32. Minimum Link Margin](#32-minimum-link-margin)
    - [33. Lexicographic Azimuth Optimization](#33-lexicographic-azimuth-optimization)
    - [34. Deterministic Tie-Breaking and Empty Results](#34-deterministic-tie-breaking-and-empty-results)
    - [35. RF Coverage Percentage](#35-rf-coverage-percentage)
    - [36. Antenna Model Ranking](#36-antenna-model-ranking)
    - [37. Shared In-Memory Computational Architecture](#37-shared-in-memory-computational-architecture)
    - [38. Running Statistics and Memory Optimization](#38-running-statistics-and-memory-optimization)
    - [39. Computational Complexity Analysis](#39-computational-complexity-analysis)
    - [40. Theoretical Computational Workload](#40-theoretical-computational-workload)
    - [41. Computational Optimization Techniques](#41-computational-optimization-techniques)
    - [42. Data Structures and Algorithmic Components](#42-data-structures-and-algorithmic-components)
    - [43. Software Architecture and API Integration](#43-software-architecture-and-api-integration)
    - [44. Antenna Optimization Result Model](#44-antenna-optimization-result-model)
    - [45. Execution Diagnostics and Performance Instrumentation](#45-execution-diagnostics-and-performance-instrumentation)
    - [46. End-to-End Illustrative RF Evaluation](#46-end-to-end-illustrative-rf-evaluation)
      - [POP Installation Parameters](#pop-installation-parameters)
      - [Target Building Parameters](#target-building-parameters)
      - [Antenna and Radio Link Parameters](#antenna-and-radio-link-parameters)
      - [Step 1 — Absolute Antenna Elevations](#step-1--absolute-antenna-elevations)
      - [Step 2 — Vertical Elevation Difference](#step-2--vertical-elevation-difference)
      - [Step 3 — Three-Dimensional Distance](#step-3--three-dimensional-distance)
      - [Step 4 — Relative Azimuth](#step-4--relative-azimuth)
      - [Step 5 — Directional Antenna Gain](#step-5--directional-antenna-gain)
      - [Step 6 — Directional EIRP](#step-6--directional-eirp)
      - [Step 7 — Free-Space Path Loss](#step-7--free-space-path-loss)
      - [Step 8 — Received Signal Power](#step-8--received-signal-power)
      - [Step 9 — Link Margin](#step-9--link-margin)
      - [Step 10 — RF Viability](#step-10--rf-viability)
    - [47. Scope and Engineering Limitations](#47-scope-and-engineering-limitations)
- [Optimizations](#optimizations)
  - [LOS Performance Benchmark](#los-performance-benchmark)
  - [Benchmark Hardware](#benchmark-hardware)
- [Screenshots](#screenshots)
  - [1. Hierarchical Address Search](#1-hierarchical-address-search)
  - [2. Neighborhood-Level Internet Performance Analysis](#2-neighborhood-level-internet-performance-analysis)
  - [3. Automatic Optimal POP Site Discovery](#3-automatic-optimal-pop-site-discovery)
    - [District and Neighborhood Selection](#district-and-neighborhood-selection)
    - [POP Discovery Analysis Results](#pop-discovery-analysis-results)
    - [Line-of-Sight Analysis Results](#line-of-sight-analysis-results)
    - [GDAL Viewshed Analysis Results](#gdal-viewshed-analysis-results)
    - [GEM-15 Elevation Data Analysis](#gem-15-elevation-data-analysis)
    - [Computational System Statistics](#computational-system-statistics)
    - [Comprehensive Analysis Report](#comprehensive-analysis-report)
  - [4. POP Candidate Management](#4-pop-candidate-management)
    - [POP Candidate Dashboard](#pop-candidate-dashboard)
    - [Detailed POP Candidate Information](#detailed-pop-candidate-information)
    - [POP Candidate Update and Management](#pop-candidate-update-and-management)
  - [5. Automatic Geometric Sector Optimization](#5-automatic-geometric-sector-optimization)
    - [Sector Configuration and Spatial Coverage](#sector-configuration-and-spatial-coverage)
  - [6. Automatic RF Antenna Optimization](#6-automatic-rf-antenna-optimization)
    - [Radiation Pattern-Based Antenna Selection and Azimuth Optimization](#radiation-pattern-based-antenna-selection-and-azimuth-optimization)
  - [7. Geospatial Data Management](#7-geospatial-data-management)
    - [Database Management Dashboard](#database-management-dashboard)
    - [Database Tables and Spatial Metadata](#database-tables-and-spatial-metadata)
- [Installation and Configuration](#installation-and-configuration)
  - [Prerequisites](#prerequisites)
  - [Database Configuration](#database-configuration)
  - [Build and Run](#build-and-run)
  - [1. Restore Dependencies](#1-restore-dependencies)
  - [2. Build the Solution](#2-build-the-solution)
  - [3. Run the Application](#3-run-the-application)
  - [4. Access the Application](#4-access-the-application)
- [License](#license)




## Problem Statement


Wireless Internet Service Providers (WISPs) face several complex engineering challenges when planning network expansion into new geographical regions. These challenges include identifying suitable Point of Presence (POP) locations, evaluating terrain-dependent visibility, determining optimal sector orientations, selecting appropriate antenna models, and identifying regions with insufficient internet performance.

Conventional infrastructure discovery relies heavily on manual field surveys, physical rooftop inspections, visual assessments, and human decision-making. Evaluating thousands of potential locations through these methods introduces significant time, labor, and scalability constraints.

WispPlanner addresses these challenges by transforming manual wireless infrastructure planning into a computational, data-driven optimization problem.

The platform focuses on four primary engineering problems:

- **Optimal POP Site Selection:** Identifying the most promising central POP location for a star-topology PTMP network by evaluating building heights, terrain characteristics, viewshed coverage, and line-of-sight visibility.

- **Geometric Sector Optimization:** Determining suitable sector orientations, beamwidth configurations, target coverage, and sector load distribution using computational geometry and angular optimization algorithms.

- **RF Antenna Optimization:** Identifying suitable antenna models and azimuth orientations through real antenna radiation patterns, circular interpolation, free-space path loss, received signal power, and RF link budget calculations.

- **Regional Internet Performance Analysis:** Identifying geographical regions with poor internet performance to support data-driven infrastructure investment decisions.

An additional computational challenge arises from the scale of the underlying geospatial datasets. Processing approximately 1.12 million building address records and high-resolution elevation data requires efficient spatial indexing, memory management, and computational optimization.

To address this challenge, WispPlanner implements a shared in-memory computational architecture based on RasterGrid data structures, STRtree spatial indexing, zero-copy raster views, and CPU-based parallel processing.

The platform is designed to support engineering decisions before physical field validation, reducing unnecessary field exploration and improving the efficiency of wireless infrastructure planning.
## Author

- [Arda Baran](https://github.com/barannmeisterr)


## Project Objectives
The primary objective of WispPlanner is to transform conventional wireless infrastructure planning and manual POP discovery into an algorithm-driven, computationally efficient, and data-oriented engineering process.

The project objectives are divided into two main categories: domain-specific engineering objectives and technical software engineering objectives.

#### Primary Objectives

- **Automated POP Site Selection:** Automatically discover, evaluate, and rank potential Point of Presence (POP) locations from the building dataset of a selected geographical region. By combining GEM-15 DSM, DTM, and nDSM P95 elevation data, building height estimation, minimum candidate spacing constraints, terrain and surface analysis, GDAL viewshed analysis, STRtree spatial indexing, and parallel Line-of-Sight (LOS) computations, the system aims to identify the most suitable building for establishing a centralized POP capable of providing direct visibility to the maximum possible number of surrounding target buildings within a defined service radius.The ultimate objective is to maximize potential wireless service coverage from a single central POP within a star-topology Point-to-Multipoint (PTMP) network, thereby improving infrastructure utilization and reducing unnecessary field exploration before physical deployment.

- **Terrain-Aware Visibility Analysis:** Evaluate rooftop-to-rooftop visibility by analyzing digital elevation models, terrain characteristics, surface obstacles, GDAL viewshed results, and Line-of-Sight (LOS) computations.

- **Geometric Sector Optimization:** Determine suitable sector orientations and beamwidth configurations while maximizing geometrical target coverage and balancing target distribution across multiple sectors.

- **RF Antenna Optimization:** Identify suitable antenna models and azimuth orientations using real antenna radiation patterns, mathematical propagation models, and RF link budget calculations.

- **Regional Internet Performance Analysis:** Identify geographical regions with poor internet performance to support infrastructure expansion and investment decisions.

- **Field Survey Optimization:** Reduce unnecessary physical field exploration by identifying promising infrastructure locations before on-site validation.

- **Infrastructure Decision Support:** Provide quantitative and reproducible analytical results to support wireless network planning and infrastructure investment decisions.

#### Technical Objectives

- **Computational Efficiency:** Develop efficient algorithms capable of processing large-scale geospatial datasets and computationally intensive visibility analyses.

- **Memory Efficiency:** Minimize redundant memory allocations and data duplication through shared in-memory data structures and zero-copy raster views.

- **Spatial Query Optimization:** Utilize spatial indexing and efficient raster data structures to accelerate geographical searches and spatial computations.

- **Parallel Computing:** Exploit CPU-level parallelism to reduce the execution time of independent Line-of-Sight computations.

- **Database Workload Reduction:** Minimize repetitive database queries by reusing spatial datasets within a shared, analysis-scoped in-memory architecture.

- **Algorithmic Efficiency:** Evaluate and optimize the time and space complexity of core computational algorithms.

- **Scalability:** Support large-scale geographical datasets, extensive building collections, and multiple POP candidate evaluations.

- **Software Architecture:** Establish a modular, maintainable, and extensible software architecture based on Clean Architecture and SOLID principles.

- **Reproducibility:** Enable consistent and comparable analytical results through explicit configuration parameters, deterministic algorithms, and measurable performance benchmarks.
## Features

#### Automatic Optimal POP Site Discovery

- Automated discovery of potential Point of Presence (POP) locations within a selected geographical neighborhood.
- Identification of the most suitable central POP location for star-topology Point-to-Multipoint (PTMP) wireless networks.
- Building height estimation using GEM-15 DSM, DTM, and nDSM P95 elevation data.
- Height-based candidate selection and minimum spatial separation constraints.
- Configurable candidate limits and minimum building height thresholds.
- GDAL-based viewshed analysis.
- Terrain-aware rooftop-to-rooftop Line-of-Sight (LOS) analysis.
- Spatial evaluation of surrounding target buildings within a 3-kilometer radius.
- Visibility-based candidate ranking.
- Maximization of potential wireless service coverage among evaluated candidates.

#### Automatic Geometric Sector Optimization

- Single 90-degree sector optimization.
- Single 120-degree sector optimization.
- Omnidirectional coverage evaluation.
- Four-sector 90-degree configuration optimization.
- Automatic sector azimuth calculation.
- Angular target distribution analysis.
- Geometrical coverage maximization.
- Balanced target distribution across multiple sectors.

#### Automatic RF Antenna Optimization

- Automated antenna model and azimuth orientation evaluation.
- Real antenna radiation pattern-based gain calculations.
- Frequency compatibility filtering.
- Configurable azimuth search resolution.
- Elevation-aware three-dimensional distance calculations.
- Free-space path loss (FSPL) calculations.
- Received signal power estimation.
- Receiver sensitivity and fade margin evaluation.
- RF link budget calculations.
- Antenna ranking based on viable target count and average link margin.

#### Antenna Pattern Library

- Centralized antenna manufacturer and model database.
- Antenna technical specification storage.
- Azimuth and elevation radiation pattern sample storage.
- Manufacturer-based model filtering.
- Radiation pattern retrieval and evaluation.
- Integration with automatic RF antenna optimization.

#### Neighborhood-Level Internet Performance Analysis

- Download and upload speed analysis.
- Internet latency analysis.
- District-based geographical filtering.
- Identification of low-performing neighborhoods.
- Internet performance ranking.
- Statistical analysis and data availability evaluation.
- Geographic visualization of internet performance indicators.

#### Neighborhood Terrain and Building Statistics

- Dynamic geographical statistics calculation.
- Total building address count.
- Neighborhood area calculation.
- Minimum, maximum, and average DSM elevation.
- Minimum, maximum, and average DTM elevation.
- Average, maximum, and median estimated building height.
- Terrain elevation range calculation.
- Terrain elevation standard deviation analysis.

#### POP Candidate Management

- Creation, retrieval, update, and deletion of POP candidates.
- Geographic location and administrative address management.
- Building and structure information storage.
- Electricity availability and property permission records.
- Backhaul information management.
- Field observation and market research notes.
- Measured structure and antenna installation heights.
- Persistent storage of discovery and visibility analysis results.
- Analysis configuration and execution metadata management.

#### Hierarchical Address Management

- Province, district, neighborhood, street, and building hierarchy.
- Access to approximately 1.12 million building address records across Antalya, Türkiye.
- Hierarchical administrative address queries.
- Server-side building query pagination.
- Spatially referenced building records enriched with elevation attributes.

#### Interactive Geospatial Visualization

- Leaflet-based interactive map interface.
- POP candidate visualization.
- Building location visualization.
- Neighborhood boundary visualization.
- Internet performance mapping.
- Interactive inspection of geographical and analytical results.

#### Geospatial Data Management

- PostgreSQL/PostGIS spatial database integration.
- Database schema and table inspection.
- Estimated record count analysis.
- Table and index storage size inspection.
- Geometry type and spatial reference system inspection.
- Database maintenance statistics.
- Streaming GeoJSON export.
- Coordinate transformation to EPSG:4326 during GeoJSON export.
- Database connectivity testing.

#### High-Performance In-Memory Computing

- Shared, analysis-scoped in-memory data pool.
- Contiguous raster storage using one-dimensional arrays.
- Constant-time raster cell access.
- STRtree spatial indexing.
- Zero-copy raster views.
- Reusable building and POP candidate collections.
- Reduced repetitive database queries.
- Reduced redundant memory allocations and data duplication.

#### Parallel Computing

- Sequential LOS execution.
- Target-level parallel LOS execution.
- POP-level parallel LOS execution.
- Configurable degree of parallelism.
- CPU-based parallel processing.
- Thread-local statistics aggregation.
- Execution time measurement.
- Comparative performance benchmarking.

#### Modular Software Architecture

- Four-layer architecture based on Clean Architecture principles.
- Separation of domain, application, infrastructure, and presentation responsibilities.
- Repository Pattern.
- Dependency Injection.
- RESTful API endpoints.
- Asynchronous database operations.
- Input validation and structured error handling.
- Modular and reusable computational components.
## Tech Stack

WispPlanner combines modern software engineering technologies, spatial database systems, geospatial processing libraries, and high-performance computational techniques.

#### Programming Languages

| Technology | Purpose |
|---|---|
| C# | Backend development, algorithm implementation, and computational processing |
| Python | Geospatial data processing, data acquisition, and GDAL integration |
| SQL | Relational and spatial database operations |
| PL/Python | Database-side Python execution and GDAL viewshed integration |
| JavaScript | Client-side application logic and interactive map operations |
| HTML5 | Web application structure |
| CSS3 | User interface styling and responsive layouts |

#### Backend Technologies

| Technology | Purpose |
|---|---|
| .NET 8 | Application runtime and development platform |
| ASP.NET Core | Web application and REST API development |
| Entity Framework Core | Object-relational mapping and database access |
| Npgsql | PostgreSQL connectivity and direct database operations |
| System.Text.Json | JSON serialization and deserialization |
| LINQ | Data filtering, transformation, aggregation, and ordering |
| Task Parallel Library (TPL) | CPU-based parallel computing |
| Dependency Injection | Application dependency management |

#### Geospatial Technologies, Libraries and Data Structures

| Technology / Data Structure | Purpose |
|---|---|
| GDAL | Raster processing, elevation data preparation, and viewshed analysis |
| NetTopologySuite | Spatial geometry operations and spatial indexing |
| STRtree | Hierarchical spatial indexing and efficient geographical radius queries |
| RasterGrid (Custom Implementation) | Memory-efficient, contiguous raster representation with O(1) cell access |
| RasterGridBuilder (Custom Implementation) | Raster tile assembly, grid alignment validation, and shared raster construction |
| RasterGridView (Custom Implementation) | Candidate-specific zero-copy spatial windows over shared raster arrays |
| BuildingSpatialIndex (Custom Implementation) | STRtree-based building indexing with bounding box queries and exact radius filtering |
| Regular Spatial Grid | Uniform 15-meter raster cell organization for direct coordinate-to-index mapping |
| Row-Major Array Layout | One-dimensional representation of two-dimensional raster grids |
| PostGIS Raster | Spatial raster storage, retrieval, clipping, and statistical analysis |
| PROJ | Coordinate reference system transformations |
| QGIS | Geospatial data inspection, processing, and validation |
| NumPy | Numerical array operations and raster processing |
| Leaflet.js | Interactive geographical map visualization |
| GeoJSON | Spatial vector data exchange and visualization |
| GeoTIFF | Georeferenced raster data storage |

#### Geospatial Technologies and Libraries

| Technology | Purpose |
|---|---|
| GDAL | Raster processing, elevation data preparation, and viewshed analysis |
| NetTopologySuite | Geometry operations and spatial indexing |
| STRtree | In-memory spatial indexing and geographical radius queries |
| PROJ | Coordinate reference system transformations |
| QGIS | Geospatial data inspection, processing, and validation |
| NumPy | Numerical array operations and raster processing |
| Leaflet.js | Interactive geographical map visualization |
| GeoJSON | Spatial vector data exchange and visualization |
| GeoTIFF | Georeferenced raster data storage |

#### Computational Technologies

| Technology | Purpose |
|---|---|
| Contiguous Arrays | Memory-efficient raster representation |
| ReadOnlySpan | Read-only access to raster array contents |
| Array.Copy | Efficient raster tile assembly |
| Parallel.For | Parallel execution of independent LOS computations |
| Interlocked | Thread-safe aggregation of parallel computation statistics |
| HashSet | Duplicate detection and raster tile alignment validation |
| STRtree Spatial Index | Efficient spatial candidate retrieval |
| Zero-Copy Raster Views | Reuse of shared raster memory without per-candidate duplication |

#### Development and Database Management Tools

| Tool | Purpose |
|---|---|
| Visual Studio Community | C# and .NET application development |
| pgAdmin | PostgreSQL administration and query execution |
| QGIS | Spatial data inspection and geospatial analysis |
| raster2pgsql | GeoTIFF raster import into PostGIS |
| pg_dump | PostgreSQL database backup |
| Git | Source code version control |
| GitHub | Source code hosting and technical documentation |

#### Architectural and Engineering Principles

- Clean Architecture
- SOLID Principles
- Separation of Concerns
- Repository Pattern
- Dependency Injection
- Data Transfer Objects
- Modular Algorithm Design
- In-Memory Computing
- Spatial Data Engineering
- Parallel Computing
- Mathematical Modeling
- Algorithmic Optimization
- Time and Space Complexity Analysis


## System Architecture

WispPlanner is designed as a modular web-based engineering application following Clean Architecture principles. The system separates presentation responsibilities, application logic, domain models, and infrastructure operations into four architectural layers.

This architectural approach emphasizes separation of concerns, dependency management, maintainability, computational efficiency, and extensibility.

#### Architectural Overview

```mermaid
flowchart TD
    UI["Web Client - HTML, CSS, JavaScript, Leaflet"]
    API["Presentation Layer - ASP.NET Core"]
    APP["Application Layer - Services and Algorithms"]
    DOM["Domain Layer - Entities and Enums"]
    INF["Infrastructure Layer - Repositories and Data Access"]
    DB[("PostgreSQL / PostGIS")]
    GDAL["PL/Python and GDAL"]

    UI <-->|HTTP / JSON| API
    API --> APP
    APP --> DOM
    API --> INF
    INF --> APP
    INF --> DOM
    INF <--> DB
    DB <--> GDAL
```

#### Presentation Layer

The presentation layer provides the communication interface between the web client and the application.

**Responsibilities:**

- REST API endpoint management.
- HTTP request and response handling.
- Request parameter validation.
- JSON serialization and deserialization.
- Geometry serialization.
- Dependency Injection configuration.
- Static web application hosting.
- Application service integration.
- HTTP error response generation.

The presentation layer exposes endpoints for POP discovery, POP candidate management, sector optimization, RF antenna optimization, address queries, internet performance analysis, antenna library operations, and geospatial data export.

#### Application Layer

The application layer contains the primary computational logic and application-specific workflows of WispPlanner.

**Responsibilities:**

- Application service orchestration.
- POP discovery algorithms.
- Line-of-Sight computations.
- Geometric sector optimization.
- RF antenna optimization.
- Mathematical radio link calculations.
- Spatial indexing.
- In-memory raster management.
- Parallel computation.
- Analysis context construction.
- Data Transfer Objects.
- Repository interfaces.

Core computational components include:

| Component | Responsibility |
|---|---|
| FindPopCandidateAlgorithm | Automated POP discovery and visibility-based ranking |
| PopAnalysisContextBuilder | Construction of the shared spatial analysis context |
| PopAnalysisContext | Shared analysis data and computational resources |
| RasterGrid | Contiguous in-memory raster representation |
| RasterGridBuilder | Raster tile validation and assembly |
| RasterGridView | Candidate-specific zero-copy raster access |
| BuildingSpatialIndex | STRtree-based spatial indexing |
| LineSampler | Mathematical line interpolation and sampling |
| LosAlgorithm | Individual rooftop-to-rooftop visibility calculation |
| SequentialLosAlgorithm | Sequential target analysis |
| ParallelLosAlgorithm | Parallel target analysis |
| MultiPopLosAlgorithm | Multi-candidate analysis and ranking |
| AutomaticSectorOptimizer | Geometric sector optimization |
| AutomaticAntennaOptimizer | Antenna model and azimuth optimization |
| AntennaPatternEvaluator | Antenna radiation pattern interpolation |
| RadioLinkBudgetCalculator | RF link budget calculations |

#### Domain Layer

The domain layer represents the core data entities and domain concepts of the application.

**Responsibilities:**

- Administrative address entities.
- Building entities.
- POP candidate entities.
- Antenna pattern entities.
- Internet performance entities.
- Domain-specific enumerations.
- Representation of persistent engineering information.

The domain layer remains independent of web interface and database implementation details.

#### Infrastructure Layer

The infrastructure layer provides concrete implementations of database access and persistence operations.

**Responsibilities:**

- PostgreSQL connection management.
- Entity Framework Core integration.
- Npgsql-based database operations.
- Repository implementations.
- Spatial SQL queries.
- PostGIS geometry and raster operations.
- Raster tile retrieval.
- Administrative address retrieval.
- POP candidate persistence.
- Antenna pattern retrieval.
- Database-side GDAL viewshed function integration.

#### Dependency Injection

WispPlanner uses the built-in .NET Dependency Injection container to manage application dependencies.

The application uses scoped database contexts and repository instances. The database connection abstraction is registered as a singleton, while individual database connections are opened when required.

This approach avoids maintaining a single permanently shared database connection and allows database operations to use Npgsql connection pooling.

#### Repository Pattern

Repository interfaces define the data access contracts required by the application layer.

Concrete repository implementations reside in the infrastructure layer and provide access to PostgreSQL/PostGIS through Entity Framework Core and Npgsql.

This separation allows computational algorithms to operate on application-level data structures without directly implementing database access logic.

#### POP Discovery Execution Workflow

```mermaid
sequenceDiagram
    participant UI as Web Client
    participant API as PopDiscoveryController
    participant S as PopDiscoveryService
    participant A as FindPopCandidateAlgorithm
    participant B as PopAnalysisContextBuilder
    participant R as PopDiscoveryRepository
    participant DB as PostgreSQL/PostGIS

    UI->>API: Request POP discovery
    API->>API: Validate request
    API->>S: FindPopCandidatesAsync
    S->>A: ExecuteAsync
    A->>B: Build shared analysis context
    B->>R: Retrieve spatial datasets
    R->>DB: Spatial queries and GDAL viewshed
    DB-->>R: Candidates, buildings and raster tiles
    R-->>B: Spatial data
    B->>B: Construct RasterGrid and STRtree
    B-->>A: PopAnalysisContext
    A->>A: Parallel LOS computation
    A->>A: Visibility-based candidate ranking
    A-->>S: Ranked candidate results
    S-->>API: Result DTOs
    API-->>UI: JSON response
```

#### Shared In-Memory Computational Architecture

WispPlanner separates persistent spatial data storage from computational processing.

Required geographical datasets are retrieved from PostgreSQL/PostGIS and assembled into a shared analysis-scoped memory context.

```mermaid
flowchart TD
    DB[("PostgreSQL / PostGIS")]
    B["PopAnalysisContextBuilder"]
    C["Shared PopAnalysisContext"]

    DB --> B
    B --> C

    C --> P["POP Candidate Collection"]
    C --> BC["Building Collection"]
    C --> RG["RasterGrid"]
    C --> ST["STRtree Spatial Index"]

    P --> LOS["Parallel LOS Computation"]
    BC --> LOS
    RG --> LOS
    ST --> LOS

    LOS --> R["Visibility Statistics"]
    R --> O["Candidate Ranking"]
```

The shared computational context minimizes repetitive database queries and avoids creating independent raster datasets for every POP candidate.

Candidate-specific raster views reference the same underlying raster arrays. Parallel workers reuse shared spatial data structures throughout the analysis.

#### Architectural Characteristics

- Modular computational components.
- Dependency Injection-based object construction.
- Repository-based persistence abstraction.
- Analysis-scoped shared memory architecture.
- Separation of persistent storage and computational processing.
- Asynchronous database access.
- CPU-based parallel execution.
- REST-based client-server communication.
- Structured request validation and error handling.

The architecture follows Clean Architecture principles while retaining pragmatic infrastructure access in selected administrative and database management endpoints.


## Database Architecture

WispPlanner uses PostgreSQL and PostGIS as its centralized relational and geospatial data infrastructure.

The database integrates administrative address records, building locations, digital elevation models, antenna radiation patterns, internet performance data, and persistent POP analysis results.

PostgreSQL is used not only as a persistent storage system but also as a spatial processing environment supporting vector operations, raster analysis, precomputation, and database-side geospatial functions.

#### Database Overview

| Property | Description |
|---|---|
| Database Name | wisp_planner |
| Database Management System | PostgreSQL |
| Spatial Extension | PostGIS |
| Spatial Data Types | Geometry and Raster |
| Primary Geographic CRS | EPSG:4326 |
| Computational CRS | EPSG:32636 |
| Building Address Records | Approximately 1.12 million |
| Primary Elevation Resolution | 15 meters |
| Raster Tile Dimensions | 64 × 64 pixels |
| Raster Cell Representation | 32-bit floating-point |

#### Database Schema Organization

The database is organized into three primary application schemas.

| Schema | Responsibility |
|---|---|
| public | Administrative addresses, buildings, POP candidates, and internet performance |
| terrain | Digital elevation models, terrain derivatives, raster datasets, and spatial analysis functions |
| antenna_library | Antenna technical specifications and radiation pattern data |

#### Administrative Address Data Model

| Table | Responsibility |
|---|---|
| iller | Province records |
| ilceler | District records |
| mahalleler | Neighborhood records and geographical boundaries |
| yollar | Street and road records |
| binalar | Building address points and precomputed elevation attributes |

```mermaid
erDiagram
    ILLER ||--o{ ILCELER : contains
    ILCELER ||--o{ MAHALLELER : contains
    MAHALLELER ||--o{ YOLLAR : contains
    MAHALLELER ||--o{ BINALAR : contains
    YOLLAR ||--o{ BINALAR : contains
    MAHALLELER o|--o{ POP_ADAYLARI : associated_with
    YOLLAR o|--o{ POP_ADAYLARI : associated_with
    MAHALLELER ||--o| MAHALLE_INTERNET_PERFORMANSI : aggregates
```

#### Building Data Model

The public.binalar table stores approximately 1.12 million spatially referenced building address records across Antalya.

Building records are identified through a composite primary key consisting of:

- id
- yol_id
- mahalle_id

Each building record includes administrative identifiers, address information, geographical geometry, source metadata, timestamps, and precomputed elevation attributes.

#### GEM-15 Building Elevation Attributes

| Column | Description |
|---|---|
| gem15_dsm | Mean digital surface elevation |
| gem15_dtm | Estimated ground elevation |
| gem15_dsm_p05 | Fifth-percentile surface elevation |
| gem15_dsm_p50 | Median surface elevation |
| gem15_dsm_p95 | Ninety-fifth-percentile surface elevation |
| gem15_dsm_std | Surface elevation standard deviation |
| gem15_ndsm | Normalized digital surface height |
| gem15_ndsm_p05 | P05 normalized surface height |
| gem15_ndsm_p50 | P50 normalized surface height |
| gem15_ndsm_p95 | P95 normalized surface height |
| gem15_percentile_spread | Difference between upper and lower elevation percentiles |
| gem15_upper_deviation | Upper elevation deviation |
| gem15_lower_deviation | Lower elevation deviation |
| gem15_offset_x | Horizontal raster sampling offset |
| gem15_offset_y | Vertical raster sampling offset |
| gem15_sample_geometry | Selected elevation sampling location |
| gem15_center_ndsm_p95 | P95 normalized height at the original center cell |
| gem15_height_gain | Height difference introduced by neighborhood-based sampling |

Elevation attributes are precomputed and stored as physical database columns to avoid repeating large-scale raster sampling operations during every POP discovery request.

The original building geometry is preserved separately from the selected elevation sampling geometry.

#### POP Candidate Data Model

The public.pop_adaylari table stores discovered and manually registered POP candidates.

The data model includes:

- Candidate identifiers and administrative addresses.
- Geographic and projected coordinates.
- Candidate and structure classifications.
- Electricity availability.
- Property permission information.
- Backhaul descriptions.
- Measured structure height.
- Antenna installation height.
- GEM-15 elevation attributes.
- Field observation notes.
- GDAL viewshed statistics.
- LOS visibility statistics.
- Original candidate rank.
- Final optimization rank.
- Analysis execution times.
- Analysis configuration parameters.
- Analysis run identifiers and timestamps.
- Target building counts.

This structure allows POP discovery results to be preserved for subsequent engineering evaluation and infrastructure planning.

#### Terrain Raster Schema

The terrain schema stores aligned geospatial raster datasets derived from GEM-15 elevation models.

| Raster Dataset | Description |
|---|---|
| gem15_v11_dsm_antalya | DSM and surface elevation statistics |
| gem15_v11_dtm_antalya | Estimated bare-earth terrain elevation |
| gem15_v11_ndsm_antalya | Normalized digital surface model |
| gem15_v11_ndsm_p05_antalya | P05 normalized surface height |
| gem15_v11_ndsm_p50_antalya | P50 normalized surface height |
| gem15_v11_ndsm_p95_antalya | P95 normalized surface height |
| gem15_v11_percentile_spread_antalya | Surface elevation percentile spread |
| gem15_v11_upper_deviation_antalya | Upper elevation deviation |
| gem15_v11_lower_deviation_antalya | Lower elevation deviation |
| gem15_v11_slope_antalya | Terrain slope |
| gem15_v11_aspect_antalya | Terrain aspect |
| gem15_v11_hillshade_antalya | Terrain hillshade |
| gem15_v11_nodata_mask_antalya | Missing-data mask |
| gem15_v11_anomaly_mask_antalya | Elevation anomaly mask |

Legacy elevation datasets are also retained separately.

#### Raster Storage Architecture

Raster datasets are stored using PostGIS Raster with the following characteristics:

- EPSG:32636 projected coordinate reference system.
- 15-meter spatial resolution.
- Aligned raster grids.
- 64 × 64 pixel raster tiles.
- 32-bit floating-point cell values.
- NaN-based missing-data representation.
- Spatially indexed raster coverage.

The primary DSM raster contains five bands:

| Band | Content |
|---|---|
| 1 | Mean DSM elevation |
| 2 | DSM P05 |
| 3 | DSM P50 |
| 4 | DSM P95 |
| 5 | DSM standard deviation |

The DTM raster contains one terrain elevation band.

Each 64 × 64 raster tile contains 4,096 cells and covers a nominal geographical area of 960 × 960 meters.

Raster tiling enables the application to retrieve only the raster tiles intersecting the required analysis region instead of loading the complete Antalya elevation dataset.

#### Database-Side Geospatial Processing

PostGIS functions are used for:

- Coordinate transformations.
- Spatial intersection queries.
- Polygon validation.
- Spatial buffering.
- Point-in-polygon evaluation.
- Raster clipping.
- Raster value extraction.
- Raster summary statistics.
- Geographical area calculation.
- Spatial distance calculation.
- GeoJSON generation.

The database also integrates a PL/Python-based GDAL viewshed function for height-based POP candidate selection and preliminary visibility analysis.

#### Internet Performance Data Model

Internet performance records are stored and aggregated geographically to support neighborhood-level analysis.

| Database Object | Responsibility |
|---|---|
| internet_performans_analizi | Source geographical internet performance observations |
| mahalle_internet_performansi | Materialized neighborhood-level performance aggregation |

The aggregated data includes download speed, upload speed, latency, observation coverage, and related geographical information.

#### Antenna Library Schema

The antenna_library.patterns table stores antenna model information and radiation pattern datasets.

Stored attributes include:

- Manufacturer.
- Model name.
- Antenna category.
- Polarization.
- Source archive and source format.
- Data quality status.
- Angular mapping information.
- Radiation pattern value semantics.
- Sample count.
- Technical specifications.
- Radiation pattern samples.
- SHA-256 pattern identifier.
- Import timestamp.

Technical specifications and radiation pattern samples are stored using JSON-based structures.

#### Indexing Strategy

WispPlanner uses relational and spatial indexing to improve database query efficiency.

| Index Type | Application |
|---|---|
| B-tree | Identifiers, foreign keys, names, and numerical attributes |
| GiST | Spatial geometry and raster coverage queries |
| Partial Indexes | Selected non-null elevation attributes |
| Composite Primary Key | Building record identification |

Spatial indexes reduce unnecessary geographical record scans during spatial intersection and candidate retrieval operations.

#### Data Integrity and Persistence

The database uses primary keys, foreign keys, composite identifiers, check constraints, and application-level validation to maintain relational and domain-specific consistency.

Persistent storage is separated from temporary computational data structures. Large-scale LOS calculations are performed in application memory after the required spatial datasets have been retrieved.

This hybrid database and in-memory architecture combines spatial database capabilities with efficient application-level computational processing.
## Geospatial Data Sources

WispPlanner integrates multiple geographical and engineering datasets to support automated wireless infrastructure discovery, terrain-aware visibility analysis, sector optimization, and RF antenna evaluation.

The platform combines spatial vector data, digital elevation raster data, geographical internet performance observations, and antenna radiation pattern information within a centralized PostgreSQL/PostGIS database.

#### Data Source Overview

| Data Source | Data Type | Primary Purpose |
|---|---|---|
| TKGM MEGSIS | Spatial vector data | Administrative addresses and building locations |
| GEM-15 v1.1 | Elevation raster data | Terrain, surface, and building height analysis |
| Legacy Elevation Models | Elevation raster data | Previously acquired elevation datasets |
| Internet Performance Dataset | Spatial performance data | Neighborhood-level internet performance analysis |
| Antenna Radiation Pattern Datasets | RF engineering data | Antenna model and orientation optimization |

#### TKGM MEGSIS Administrative and Building Data

Administrative address and building location data were acquired through the TKGM MEGSIS Web API.

The collected geographical information includes:

- Province records.
- District records.
- Neighborhood records.
- Neighborhood geographical boundaries.
- Street and road records.
- Building address points.
- Geographical coordinates.
- Source identifiers and metadata.

The resulting dataset contains approximately 1.12 million building address records across Antalya, Türkiye.

The geographical data is organized into a hierarchical relational structure and stored using PostGIS geometry types.

Building records represent address locations rather than independently verified physical building footprints or household counts.

#### GEM-15 Digital Elevation Models

GEM-15 v1.1 provides the primary elevation dataset used by WispPlanner.

| Property | Description |
|---|---|
| Dataset | GEM-15 v1.1 |
| Spatial Resolution | 15 meters |
| Data Type | Georeferenced elevation raster |
| Primary Elevation Models | DSM and DTM |
| Vertical Reference | EGM2008 |
| Computational CRS | EPSG:32636 |
| Processing Region | Antalya, Türkiye |
| Raster Storage | PostGIS Raster |

Dataset documentation:

https://developers.google.com/earth-engine/datasets/catalog/projects_climate-and-sustainability_assets_gem-15_v1_1

#### Digital Surface Model (DSM)

The Digital Surface Model represents surface elevation, including terrain, buildings, vegetation, and other above-ground objects.

DSM data is used for:

- Surface elevation analysis.
- Rooftop elevation estimation.
- Viewshed analysis.
- Line-of-Sight obstacle detection.
- Terrain and surface visibility evaluation.

#### Digital Terrain Model (DTM)

The Digital Terrain Model represents estimated bare-earth ground elevation.

DTM data is used for:

- Ground elevation analysis.
- Terrain topography evaluation.
- Terrain elevation statistics.
- Normalized surface height calculation.
- Absolute antenna installation elevation estimation.

#### GEM-15 Elevation Bands

| Band | Description |
|---|---|
| dsm | Mean surface elevation |
| dtm | Estimated ground elevation |
| dsm_percentile_5 | Fifth-percentile surface elevation |
| dsm_percentile_50 | Median surface elevation |
| dsm_percentile_95 | Ninety-fifth-percentile surface elevation |
| dsm_std | Surface elevation standard deviation |

#### Normalized Digital Surface Models

Normalized Digital Surface Models are derived by subtracting ground elevation from surface elevation.

$$
nDSM = DSM - DTM
$$

Percentile-based normalized surface models are calculated as follows:

$$
nDSM_{P05} = DSM_{P05} - DTM
$$

$$
nDSM_{P50} = DSM_{P50} - DTM
$$

$$
nDSM_{P95} = DSM_{P95} - DTM
$$

WispPlanner primarily uses nDSM P95 as a building height estimation attribute during POP candidate selection.

DSM P95 is used as the estimated surface elevation for rooftop-to-rooftop visibility computations.

#### Derived Terrain and Surface Datasets

Additional raster datasets are generated to support geographical analysis and elevation quality inspection.

| Dataset | Purpose |
|---|---|
| nDSM | Normalized surface height |
| nDSM P05 | Lower-percentile normalized surface height |
| nDSM P50 | Median normalized surface height |
| nDSM P95 | Upper-percentile normalized surface height |
| Percentile Spread | Surface elevation variability |
| Upper Deviation | Upper surface elevation deviation |
| Lower Deviation | Lower surface elevation deviation |
| Slope | Terrain steepness |
| Aspect | Terrain orientation |
| Hillshade | Terrain relief visualization |
| NoData Mask | Missing-data identification |
| Anomaly Mask | Elevation anomaly identification |

#### Spatial Coordinate Reference Systems

WispPlanner uses two primary coordinate reference systems.

| CRS | Purpose |
|---|---|
| EPSG:4326 — WGS 84 | Geographic coordinate storage, data exchange, and web visualization |
| EPSG:32636 — WGS 84 / UTM Zone 36N | Metric distance calculations, raster processing, spatial indexing, and LOS analysis |

Spatial data is transformed into the projected coordinate reference system before metric computational operations.

This allows Euclidean distance calculations and direct raster cell indexing in meter-based coordinates.

#### Raster Data Preparation Pipeline

GEM-15 raster datasets undergo multiple preprocessing stages before being integrated into the spatial database.

```mermaid
flowchart TD
    A["GEM-15 Source Raster Tiles"]
    B["Coordinate System Transformation"]
    C["Raster Grid Alignment"]
    D["Raster Mosaicking"]
    E["Antalya Region Clipping"]
    F["Terrain and Surface Derivative Generation"]
    G["NoData and Anomaly Processing"]
    H["PostGIS Raster Import"]
    I["Building Elevation Precomputation"]

    A --> B --> C --> D --> E --> F --> G --> H --> I
```

The preprocessing pipeline uses GDAL, QGIS, numerical raster processing, and PostGIS tools.

Raster datasets are aligned to a common 15-meter grid and imported into PostgreSQL using 64 × 64 pixel raster tiles.

#### Raster Grid Characteristics

| Property | Value |
|---|---:|
| Spatial Resolution | 15 m |
| Pixel Area | 225 m² |
| Grid Width Before Tile Padding | 20,122 pixels |
| Grid Height Before Tile Padding | 10,175 pixels |
| Total Cells Per Unpadded Band | 204,741,350 |
| Tile Width | 64 pixels |
| Tile Height | 64 pixels |
| Cells Per Tile | 4,096 |
| Nominal Tile Width | 960 m |
| Nominal Tile Height | 960 m |
| Cell Data Type | Float32 |

PostGIS raster import may introduce additional boundary padding to maintain consistent tile dimensions.

#### Building Elevation Precomputation

Building address points are enriched with elevation information before runtime POP discovery operations.

A 3 × 3 raster neighborhood surrounding each building address point is evaluated using normalized P95 surface height.

The cell with the maximum valid nDSM P95 value is selected as the elevation sampling location.

$$
c^* = \arg\max_{c \in N_{3 \times 3}} \left(DSM_{P95}(c)-DTM(c)\right)
$$

The selected cell supplies the corresponding elevation attributes, while the original building geometry remains unchanged.

The resulting dataset stores:

- Original geographical coordinates.
- Selected elevation sampling coordinates.
- Horizontal and vertical sampling offsets.
- DSM and DTM elevation values.
- Surface elevation percentile values.
- Normalized surface height values.
- Original center-cell height.
- Sampling-related height gain.

This preprocessing strategy reduces repetitive runtime raster sampling and supports efficient height-based POP candidate selection.

#### Internet Performance Data

Geographical internet performance observations are integrated into the spatial database to support regional infrastructure planning.

The dataset includes:

- Download speed.
- Upload speed.
- Latency.
- Geographical observation coverage.
- Test and device-related metadata where available.

Internet performance observations are geographically aggregated into neighborhood-level statistics.

The resulting materialized data supports geographical filtering, performance ranking, and identification of regions with relatively poor observed internet performance.

Low observed internet performance is treated as a planning indicator rather than definitive evidence of missing fiber infrastructure or confirmed customer demand.

#### Antenna Radiation Pattern Data

WispPlanner integrates antenna radiation pattern datasets and associated technical specifications into a centralized antenna library.

The data includes:

- Manufacturer and model information.
- Antenna category.
- Polarization.
- Supported frequency ranges.
- Nominal antenna gain.
- Beamwidth information.
- Azimuth radiation pattern samples.
- Elevation radiation pattern samples.
- Source format and data quality metadata.

Compatible radiation pattern datasets are used to estimate directional antenna gain during automatic RF antenna optimization.

#### Data Quality and Engineering Limitations

The spatial datasets provide model-based estimates rather than direct physical measurements.

Important considerations include:

- Building address points may not coincide with exact rooftop locations.
- A 15-meter raster cell may contain multiple structures or vegetation.
- Neighborhood-based elevation sampling may select nearby elevated objects.
- DSM and DTM values contain inherent estimation uncertainty.
- NoData regions may prevent reliable visibility classification.
- Raster-derived visibility does not guarantee RF link feasibility.
- Internet performance observations may have uneven geographical coverage.

WispPlanner uses these datasets to support computational infrastructure planning and candidate prioritization before physical field validation.
## Algorithms and Optimization Methods
### Automatic Optimal POP Site Discovery

WispPlanner provides an algorithm-driven approach to discovering promising Point of Presence (POP) locations for Point-to-Multipoint (PTMP) wireless network deployments. Its primary objective is to identify, among the eligible buildings in a selected neighborhood, the candidate capable of establishing the greatest number of geometrically unobstructed links to surrounding buildings within a predefined analysis radius.

Rather than relying solely on building height, absolute elevation, manual field inspections, or visual assessments, the discovery pipeline combines geospatial data engineering, digital elevation modeling, spatial search-space reduction, GDAL viewshed analysis, shared in-memory data structures, spatial indexing, fixed-step Line-of-Sight (LOS) analysis, and CPU-based parallel computing.

The final result is a ranked list of potential POP sites, supported by building-level elevation data, visibility statistics, execution metrics, and geographical information for subsequent field validation and wireless network planning.

#### 1. End-to-End Algorithm Workflow

The complete discovery pipeline is divided into an offline data preparation stage and a request-specific analysis stage.

```mermaid
flowchart TD
    A["Administrative boundaries and building address data"] --> C[("PostgreSQL / PostGIS")]
    B["GEM-15 DSM and DTM raster data"] --> C
    C --> D["Offline building elevation precomputation"]
    D --> E["Neighborhood selection"]
    E --> F["Height-based candidate selection and minimum spacing"]
    F --> G["PL/Python and GDAL viewshed statistics"]
    G --> H["Shared in-memory PopAnalysisContext"]
    H --> I["RasterGrid and STRtree spatial index"]
    I --> J["Candidate-specific zero-copy raster views"]
    J --> K["Parallel building-to-building LOS analysis"]
    K --> L["Visibility and performance statistics"]
    L --> M["Final candidate ranking"]
    M --> N["Best evaluated POP candidate"]
    M --> O["Complete ranked candidate list"]
    O --> P["Optional candidate persistence and field validation"]
```

#### 2. Geospatial Data Acquisition

The platform integrates hierarchical administrative and building address data acquired through the TKGM MEGSIS API for Antalya, Türkiye.

The dataset contains approximately **1.12 million building address records**, together with administrative relationships, geographic coordinates, and available boundary geometries.

The relational address hierarchy is organized as follows:

```text
Province
└── District
    └── Neighborhood
        └── Road
            └── Building address record
```

The PostgreSQL/PostGIS database stores these relationships in the following core tables:

- `public.iller`
- `public.ilceler`
- `public.mahalleler`
- `public.yollar`
- `public.binalar`

Administrative polygons define geographical areas, while building address points represent potential infrastructure locations and target locations.

Spatial queries, relational identifiers, and geographical boundaries allow the algorithm to restrict candidate discovery to the selected neighborhood without limiting potential target buildings to that neighborhood.

The approximately 1.12 million records represent building address points, not a verified count of unique physical building footprints.

#### 3. Digital Elevation Model Integration

WispPlanner integrates **GEM-15 v1.1 digital elevation data with 15-meter spatial resolution** into the centralized spatial database.

| Elevation model | Description |
| --- | --- |
| DSM — Digital Surface Model | Represents surface elevation, including buildings, vegetation, and terrain. |
| DTM — Digital Terrain Model | Represents estimated bare-earth ground elevation. |
| nDSM — Normalized Digital Surface Model | Represents estimated height above the ground, derived by subtracting terrain elevation from surface elevation. |

$$
nDSM = DSM - DTM
$$

The raster data is stored in the following PostGIS Raster tables:

- `terrain.gem15_v11_dsm_antalya`
- `terrain.gem15_v11_dtm_antalya`

The dataset includes DSM, DTM, DSM P05, DSM P50, DSM P95, DSM standard deviation, and derived nDSM statistics.

The percentile-based values characterize the elevation dataset. P95 is the supplied upper-percentile surface elevation statistic, rather than a guarantee that the measured value corresponds exactly to a building rooftop.

Two precomputed values are particularly important:

| Field | Role in the discovery algorithm |
| --- | --- |
| `gem15_ndsm_p95` | Estimated height above ground used for initial building candidate filtering and ranking. |
| `gem15_dsm_p95` | Absolute surface elevation used for LOS endpoint elevations and intermediate obstacle comparison. |

The P95-based height estimate is:

$$
H_{estimated} = DSM_{P95} - DTM
$$

For example, a surface elevation of 335.29 m and a ground elevation of 301.64 m produce an estimated height above ground of approximately 33.65 m.

#### 4. Spatial Coordinate System Transformation

The platform distinguishes between geographic coordinates used for data storage and visualization and projected coordinates used for metric calculations.

| Coordinate system | Application |
| --- | --- |
| EPSG:4326 — WGS 84 | Original geographical coordinates, address points, administrative boundaries, and map visualization. |
| EPSG:32636 — WGS 84 / UTM Zone 36N | Metric distance calculations, buffer operations, raster indexing, spatial radius queries, and LOS interpolation. |

PostGIS performs the coordinate transformation:

```sql
ST_Transform(geometry, 32636)
```

Metric coordinates allow horizontal source-to-target distances to be calculated using Euclidean geometry:

$$
d = \sqrt{(x_2-x_1)^2+(y_2-y_1)^2}
$$

This avoids repeatedly performing geographic-coordinate distance calculations inside the LOS sampling loop. The projected geometry and raster grid must use a consistent coordinate reference system.

#### 5. Building Height Precomputation

Instead of repeatedly extracting elevation data from the raster database for every candidate and every target building during each analysis request, WispPlanner precomputes building-level elevation statistics and stores them in the building table.

This approach moves repetitive elevation extraction into an offline preprocessing stage.

##### Neighborhood-Based Raster Sampling

A building address point does not necessarily correspond to the center of its rooftop. It may represent an entrance, a nearby road position, or another point with a lower elevation than the surrounding structure.

To reduce this effect, the elevation preprocessing evaluates the center cell and its neighboring cells in a 3 × 3 raster neighborhood. A representative sample location can therefore differ from the original building address location.

```text
Illustrative 3 × 3 neighborhood (estimated heights in meters)

+--------+--------+--------+
|  12.5  |  16.4  |  27.8* |
+--------+--------+--------+
|  11.2  |   8.1o |  22.4  |
+--------+--------+--------+
|   5.2  |   9.3  |  19.5  |
+--------+--------+--------+

o = original center cell
* = selected higher sample cell
Each raster cell: 15 m × 15 m
```

The original address geometry is preserved separately from the sample geometry used for the elevation model.

Stored GEM-15 attributes include:

| Field | Description |
| --- | --- |
| `gem15_dsm`, `gem15_dtm` | Surface and ground elevations. |
| `gem15_dsm_p05`, `gem15_dsm_p50`, `gem15_dsm_p95` | Surface elevation percentile values. |
| `gem15_dsm_std` | Surface elevation standard deviation. |
| `gem15_ndsm`, `gem15_ndsm_p05`, `gem15_ndsm_p50`, `gem15_ndsm_p95` | Derived normalized surface-height statistics. |
| `gem15_percentile_spread` | Derived percentile spread. |
| `gem15_upper_deviation`, `gem15_lower_deviation` | Derived upper and lower elevation deviation indicators. |
| `gem15_offset_x`, `gem15_offset_y` | Selected sampling offsets. |
| `gem15_sample_geometry` | Selected geographical sampling location. |
| `gem15_center_ndsm_p95` | P95-based normalized height at the original center cell. |
| `gem15_height_gain` | Estimated height gain associated with the selected sample. |
| `geometry_utm` | Projected analysis geometry exposed by the application DTO/query. |

Precomputation provides two main benefits:

- Building heights are not recalculated from the original raster data during each LOS operation.
- Source and target endpoint elevations can be retrieved directly from their building DTOs.

The 3 × 3 sampling strategy is an estimation technique, not a structure-footprint reconstruction method. Nearby buildings or vegetation may affect the selected sample, and field measurements remain necessary to verify actual building heights.

#### 6. Neighborhood Selection and Geospatial Statistics

The user selects a district and a neighborhood through the application interface, such as Konyaaltı / Uncalı or Döşemealtı / Yeniköy.

PostGIS retrieves the corresponding neighborhood polygon and repairs invalid geometries where necessary using `ST_MakeValid` and polygon extraction.

The platform also supports neighborhood-level statistical analysis based on the actual geographic polygon. DSM and DTM raster tiles are intersected and clipped to the neighborhood boundary, while building statistics are computed using spatial containment.

The primary PostGIS operations include:

- `ST_Intersects`
- `ST_Clip`
- `ST_SummaryStatsAgg`
- `ST_Covers`
- `ST_Area`
- `ST_Transform`

The neighborhood statistics endpoint provides **13 metrics**:

| Metric | Description |
| --- | --- |
| Mean DSM elevation | Mean surface elevation within the neighborhood polygon. |
| Mean DTM elevation | Mean ground elevation within the neighborhood polygon. |
| Mean estimated building height | Mean valid positive P95-based normalized building height. |
| Terrain elevation range | Difference between maximum and minimum DTM elevation. |
| Minimum DSM elevation | Lowest included surface elevation. |
| Maximum DSM elevation | Highest included surface elevation. |
| Minimum DTM elevation | Lowest included ground elevation. |
| Maximum DTM elevation | Highest included ground elevation. |
| Neighborhood area | Projected polygon area in square kilometers. |
| Total building count | Number of building address records covered by the polygon. |
| Maximum estimated building height | Largest valid estimated building height. |
| Median estimated building height | Median valid estimated building height. |
| DTM standard deviation | Variation of ground elevation within the polygon. |

These geographic DSM and DTM means are derived from raster cells within the neighborhood boundary, rather than from building address-point elevation averages.

The statistics module provides geographical context for the user. Neighborhood mean DSM is **not** a mandatory candidate elimination threshold in the final height-first discovery design.

#### 7. Height-Based Candidate Selection

Evaluating every building as a potential POP against every nearby target building would produce a substantially larger computational workload.

WispPlanner therefore first reduces the candidate search space using configurable building-height and spatial-separation constraints.

| Analysis parameter | Default |
| --- | ---: |
| Candidate limit | 100 |
| Minimum spacing | 100 m |
| Minimum estimated building height | 10 m |
| LOS sampling step | 7.5 m |
| Maximum degree of parallelism | 4 |
| Target analysis radius | 3,000 m |
| Shared buffer distance | 3,075 m |

The API supports a candidate limit of 1–300 and a sampling step of at least 1 m, with worker count constrained by the available logical processors.

##### Height-First Filtering and Ranking

The selected neighborhood's original building address points must satisfy the administrative membership and geographic boundary checks. The candidate must also have a finite P95-based normalized height meeting the configured minimum height, as well as a nonempty sampling geometry.

The SQL selection logic uses the following principles:

```sql
WHERE b.mahalle_id = p.mahalle_id
  AND ST_Covers(m.geometry, b.geometry)
  AND b.gem15_ndsm_p95 >= p.minimum_height
  AND b.gem15_ndsm_p95 < 'Infinity'::double precision
  AND b.gem15_sample_geometry IS NOT NULL
  AND NOT ST_IsEmpty(b.gem15_sample_geometry)
```

Candidates are ordered by estimated height in descending order, with deterministic identifier-based tie-breaking:

```sql
ORDER BY
    c.building_height DESC,
    c.id,
    c.yol_id,
    c.mahalle_id
```

This prevents a relatively short structure located on elevated terrain from being prioritized solely because its absolute DSM elevation is high.

##### Minimum Spatial Separation

A neighborhood may contain several tall buildings in the same residential complex or within a small area. Selecting all of them could overrepresent one part of the neighborhood in the limited candidate pool.

A greedy spatial selection process is implemented using a recursive SQL CTE:

1. Select the highest eligible building.
2. Iterate through the remaining height-ranked buildings.
3. Reject a candidate when its projected sample location lies within the configured minimum spacing of an already selected candidate.
4. Select the next eligible building.
5. Stop when the requested candidate limit is reached or no eligible candidate remains.

For positive minimum spacing, the SQL condition uses `NOT ST_DWithin` against all previously selected sample geometries. A zero spacing value disables this restriction.

The result is a height-prioritized, spatially separated candidate set. The result may contain fewer than 100 buildings if insufficient records meet the eligibility and spacing requirements. It is not necessarily the raw highest 100 buildings without constraints.

#### 8. GDAL Viewshed Analysis

The selected candidates receive an initial raster-based visibility assessment through the PostgreSQL function `terrain.find_best_pop_candidates`, implemented with PL/Python, GDAL, NumPy, and PostGIS Raster.

The height-first SQL implementation limits viewshed processing to the already selected candidates. The legacy candidate-limit parameter remains for compatibility, while the requested result limit controls the number selected and analyzed.

The DSM P95 raster band is mosaicked using `ST_Union`, exported as GeoTIFF bytes using `ST_AsGDALRaster`, and loaded into GDAL's virtual filesystem and memory dataset. Surrounding building positions are retrieved once and indexed using a 500-meter spatial hash grid, followed by exact radius filtering.

The GDAL layer uses `ViewshedGenerate` in edge mode. In the height-first SQL script, observer and target offsets are zero relative to the DSM P95 surface, and the curvature coefficient is zero. The raster viewshed radius is 3,030 m, with reported area and building statistics limited to the actual 3,000 m analysis radius.

##### NoData-Aware Raster Visibility

Missing raster information must not be treated as a valid low surface or as proof of visibility.

The SQL implementation constructs a shared invalid-data mask from non-finite values, explicit NoData values, and the GDAL mask band. Missing raster extent is padded as unknown when needed, while preserving raster alignment.

If local missing data is present, the implementation:

1. Evaluates GDAL viewshed results with two temporary finite stress-test surfaces: one with very low replacements for missing cells and one with very high replacements.
2. Compares the two visibility outputs without writing the artificial elevations back into PostgreSQL.
3. Constructs a conservative angular NoData horizon using 4,096 angular bins, cell extents, nearest possible missing-cell distances, and a priority queue.
4. Marks disagreeing, missing, or potentially NoData-shadowed cells as unknown.
5. Performs an additional angular check using the actual target sample coordinates and marks unresolved same-cell targets as unknown.

The stress-test surfaces are computational assumptions, not estimates of the missing terrain or buildings. The conservative mask may classify additional links as unknown to avoid unjustified certainty.

| Raster value | Meaning |
| ---: | --- |
| 255 | Visible |
| 0 | Invisible |
| 128 | Unknown |
| 127 | Outside the viewshed |

A selected candidate is not discarded solely because NoData exists. When a valid observation cannot be made, the candidate can remain in the results with unavailable/unknown visibility statistics.

##### Viewshed Statistics

For each selected candidate, the function derives:

- Total target building count.
- Visible building count.
- Invisible building count.
- Unknown building count.
- Building visibility ratio.
- Visible geographical area in square kilometers.

$$
VisibilityRatio_{GDAL} = \frac{N_{visible}}{N_{total}}\times100
$$

The area of one 15 m × 15 m raster cell is:

$$
A_{pixel}=15\times15=225\;m^2
$$

The visible area inside the analysis radius is:

$$
A_{visible}=\frac{N_{visiblePixels}\times225}{10^6}\;km^2
$$

The calculation validates that visible, invisible, and unknown target counts account for the entire target set.

The GDAL statistics are preserved independently of the subsequent C# LOS statistics. The height-first SQL function retains the initial candidate order rather than reranking or eliminating candidates based on viewshed visibility. Final optimization ranking is performed after the C# building-to-building LOS analysis.

#### 9. Shared Spatial Analysis Buffer

A POP candidate close to the selected neighborhood boundary may provide unobstructed links to buildings in surrounding neighborhoods.

Restricting target selection to the original neighborhood polygon would incorrectly exclude those opportunities.

The application creates a shared projected buffer around the neighborhood:

```csharp
private const double AnalysisRadius = 3000.0;
private const double BufferDistance = 3075.0;
```

The 3,075 m buffer includes an additional 75 m margin for raster and sampling boundaries.

```mermaid
flowchart LR
    A["Selected neighborhood polygon"] --> B["3,075 m shared buffer"]
    B --> C["Shared building collection"]
    B --> D["Shared DSM, DSM P95 and DTM raster tiles"]
    C --> E["POP-specific 3,000 m radius query"]
    D --> F["POP-specific raster view"]
```

POP candidates originate from the selected neighborhood. Their target buildings originate from their own circular 3 km analysis regions, including buildings in neighboring administrative areas when applicable.

#### 10. Shared In-Memory Computational Architecture

After the initial database operations, WispPlanner builds a request-specific computational context using the `PopAnalysisContextBuilder` class.

Instead of loading building collections and raster arrays separately for each POP candidate, the application loads the necessary geographical data into RAM once for the current analysis and reuses it across all candidate analyses.

```csharp
public sealed class PopAnalysisContext
{
    public Guid MahalleId { get; }
    public double AnalysisRadius { get; }
    public Geometry BufferGeometry { get; }
    public IReadOnlyList<PopCandidateDto> Candidates { get; }
    public IReadOnlyList<BinaDto> Buildings { get; }
    public RasterGrid RasterGrid { get; }
    public BuildingSpatialIndex SpatialIndex { get; }

    public int CandidateCount => Candidates.Count;
    public int BuildingCount => Buildings.Count;
}
```

The context-building process consists of:

1. Creating the neighborhood buffer geometry.
2. Retrieving height-filtered POP candidates and their GDAL viewshed statistics.
3. Loading the shared target building collection.
4. Retrieving DSM and DSM P95 raster tiles.
5. Retrieving DTM raster tiles.
6. Building the shared contiguous raster representation.
7. Constructing a shared STRtree building spatial index.
8. Returning the initialized analysis context.

```mermaid
flowchart TD
    DB[("PostgreSQL / PostGIS")] --> CB["PopAnalysisContextBuilder"]
    CB --> CT["Shared PopAnalysisContext (RAM)"]
    CT --> A["POP candidate collection"]
    CT --> B["Shared building collection"]
    CT --> C["Shared RasterGrid"]
    CT --> D["Shared STRtree index"]
    B --> P1["POP 1 analysis"]
    B --> P2["POP 2 analysis"]
    B --> PN["POP N analysis"]
    C --> P1
    C --> P2
    C --> PN
    D --> P1
    D --> P2
    D --> PN
```

Key architectural benefits include:

- Database access is concentrated in the preparation phase.
- The C# LOS computational loop performs no per-link database round trips.
- All candidates reuse the shared building collection and raster arrays.
- The spatial index is constructed once per analysis.
- Parallel workers do not duplicate the geographical datasets.
- Raster views and radius queries limit candidate-specific processing.

The context is scoped to the analysis rather than maintained as a global permanent raster cache. When an analysis finishes and its temporary objects are no longer referenced, they become eligible for normal .NET garbage collection. This does not imply immediate memory release or a forced garbage collection operation.

#### 11. RasterGrid — Contiguous In-Memory Raster Storage

The elevation rasters are stored in PostGIS as aligned 64 × 64 pixel tiles with 15 m cell size.

The `RasterGridBuilder` class assembles these tiles into one logically continuous grid. Three one-dimensional arrays hold the elevation layers:

```csharp
private readonly float[] _dsm;
private readonly float[] _dsmP95;
private readonly float[] _dtm;
```

The public raster bands are exposed as read-only spans, enabling indexed access without exposing mutable arrays through these accessors.

For projected point coordinates $(x,y)$, raster column and row indices are calculated from the upper-left corner of the grid:

$$
column = \left\lfloor\frac{x-OriginX}{CellSize}\right\rfloor
$$

$$
row = \left\lfloor\frac{OriginY-y}{CellSize}\right\rfloor
$$

The two-dimensional raster index is translated into a one-dimensional row-major array index:

$$
index = row\times Width+column
$$

This enables **O(1)** raster cell access after coordinate-to-index conversion, without searching raster tiles or querying PostgreSQL for individual samples.

The builder:

- Calculates common raster bounds.
- Validates finite origin coordinates and expected tile dimensions.
- Checks array sizes and pixel-count arithmetic.
- Validates tile alignment and duplicate tile positions.
- Verifies that DSM and DTM tile positions match.
- Initializes raster arrays with `float.NaN` to represent missing cells.
- Copies tiles into the shared arrays using row-based `Array.Copy`.
- Returns `float.NaN` for positions outside the valid grid.

##### Observed Raster Memory Usage

The Yeniköy analysis context contained:

| Metric | Value |
| --- | ---: |
| Raster SRID | 32636 |
| Cell size | 15 m |
| Raster width | 768 pixels |
| Raster height | 832 pixels |
| Total pixels per band | 638,976 |
| Raster bands | 3 |
| Shared building records | 29,461 |
| Raster array storage | 7,667,712 bytes |
| Raster array storage | 7.31 MiB |
| Shared buffer area | 95.25 km² |

Since each `float` occupies four bytes, the raw storage cost of the three raster bands is:

$$
Memory_{bytes}=Width\times Height\times BandCount\times4
$$

$$
768\times832\times3\times4=7,667,712\;bytes
$$

The 7.31 MiB figure covers only the three raw elevation arrays, not the total managed process memory, DTOs, raster tile loading overhead, or spatial index.

#### 12. RasterGridView — Zero-Copy Raster Views

Each candidate requires access to the raster region surrounding its own coordinates.

Creating a separate raster array for each candidate would duplicate overlapping geographical data and increase memory allocation.

WispPlanner instead implements `RasterGridView`, which retains a reference to the shared `RasterGrid` and identifies its accessible row and column window.

```csharp
var view = new RasterGridView(
    context.RasterGrid,
    x,
    y,
    context.AnalysisRadius);
```

A view stores its center, radius, minimum and maximum row/column, local dimensions, and derived origin. It translates coordinates into the underlying shared grid's global index rather than copying the elevation values.

```mermaid
flowchart TD
    R["Shared RasterGrid: DSM / DSM P95 / DTM"]
    V1["RasterGridView: POP 1"] --> R
    V2["RasterGridView: POP 2"] --> R
    VN["RasterGridView: POP N"] --> R
```

A view's access window is rectangular and clipped to the parent grid. The circular analysis radius is enforced separately by exact radius filtering and LOS distance validation.

The zero-copy design allows many POP candidates to reuse the same raster memory while maintaining independent access windows.

##### Zero-Copy View Validation

A dedicated validation test compared candidate-specific view access with direct access to the shared raster:

| Metric | Result |
| --- | ---: |
| POP candidates | 100 |
| Successfully created views | 100 |
| Invalid candidates | 0 |
| Invalid bounds | 0 |
| Samples per view | 1,000 |
| Total samples | 100,000 |
| Matching samples | 100,000 |
| Mismatched samples | 0 |
| NoData samples | 9 |
| Match percentage | 100% |
| Outside-boundary tests | 400 |
| Passed boundary tests | 400 |
| Total view creation time | 1.6618 ms |
| Average view creation time | 16.62 µs |
| Validation time | 135.2974 ms |
| Shared raw raster storage | 7.31 MiB |

The test establishes equivalence for the tested raster accesses and boundary cases, not a formal proof of correctness for every possible geometry or dataset.

#### 13. STRtree Spatial Indexing

The shared building collection may contain tens of thousands of target records.

Scanning the entire building pool separately for every POP candidate would introduce unnecessary processing costs. WispPlanner builds a shared `STRtree<int>` spatial index using NetTopologySuite.

```csharp
private readonly List<BinaDto> _buildings;
private readonly STRtree<int> _tree;
```

STRtree is a hierarchical spatial index based on the Sort-Tile-Recursive packing approach. Instead of duplicating each building entity within the index, the tree stores integer indices referring to the shared building collection.

Only valid finite UTM point geometries are inserted, and the tree is built before analysis queries begin.

##### Two-Stage Radius Query

1. Construct an axis-aligned bounding box centered on the POP candidate with a half-width and half-height equal to the analysis radius.
2. Query the STRtree for potentially matching buildings.
3. Apply an exact circular radius filter to eliminate candidates outside the circle, including those in the bounding box corners.

The second stage compares squared distances to avoid unnecessary square-root calculations:

$$
(x_b-x_p)^2+(y_b-y_p)^2\leq R^2
$$

```csharp
double dx = coordinate.X - x;
double dy = coordinate.Y - y;
double distanceSquared = dx * dx + dy * dy;

if (distanceSquared <= radiusSquared)
{
    result.Add(index);
}
```

The source building itself is excluded before LOS evaluation.

This two-stage spatial search reduces the number of buildings examined without relying on a rectangular approximation for the final radius test.

#### 14. Building-to-Building Line-of-Sight Analysis

The C# LOS algorithm evaluates every target building within the candidate's analysis radius. Unlike the GDAL raster visibility result, this stage constructs an independent source-to-target line using the precomputed elevation values of both building records.

The algorithm uses the candidate's and target's projected analysis geometries and their DSM P95 elevation values directly from their DTOs:

$$
Z_{POP}=DSM_{P95,POP}
$$

$$
Z_{target}=DSM_{P95,target}
$$

It does not extract endpoint elevations from the raster for every link. The shared DSM P95 raster is used to evaluate the intermediate obstacles.

##### 14.1. Geometry and Distance Validation

Before sampling, the algorithm validates:

- Non-null and nonempty source and target geometries.
- Matching raster and geometry spatial reference systems.
- Finite source and target coordinates.
- Positive and finite sampling step.
- Positive horizontal distance within the analysis radius.
- Available and finite endpoint DSM P95 values.
- Valid and distinct source and target raster-cell indices.

A failed validation produces an unknown result rather than a false visibility classification.

##### 14.2. Three-Dimensional Line Interpolation

The source and target points are represented as:

$$
P_0=(x_0,y_0,z_0),\qquad P_1=(x_1,y_1,z_1)
$$

A point along the straight LOS segment is computed using linear interpolation:

$$
P(t)=P_0+t(P_1-P_0),\quad 0\leq t\leq1
$$

Equivalently:

$$
x(t)=x_0+t(x_1-x_0)
$$

$$
y(t)=y_0+t(y_1-y_0)
$$

$$
z(t)=z_0+t(z_1-z_0)
$$

##### 14.3. Fixed-Step Line Sampling

The default sampling step is 7.5 m. The horizontal link distance determines the number of segments:

$$
N=\left\lceil\frac{d}{step}\right\rceil
$$

For intermediate sample index $i$:

$$
t_i=\frac{i}{N},\qquad i=1,\ldots,N-1
$$

This produces evenly spaced samples at a distance no greater than the requested step.

Each sample's horizontal coordinates are translated into a global raster index through the candidate's zero-copy raster view. The DSM P95 elevation at that location is compared with the interpolated LOS elevation.

$$
Clearance(t_i)=Z_{LOS}(t_i)-Z_{DSM,P95}(x(t_i),y(t_i))
$$

| Clearance | Interpretation |
| --- | --- |
| Positive | The LOS segment is above the sampled surface. |
| Zero or negative | The LOS segment intersects or falls below the sampled surface. |

The source and target raster cells are excluded from intermediate obstacle evaluation to reduce endpoint self-obstruction artifacts.

The `LineSampler` and `LosAlgorithm` classes implement the sampling and classification process.

##### 14.4. Early Termination

Once an intermediate point produces a confirmed obstruction, the algorithm returns immediately:

```csharp
if (clearance <= 0)
{
    return new LosResult(
        LosStatus.Blocked,
        distance,
        minimumClearance,
        samplesChecked);
}
```

Early termination reduces unnecessary sampling operations, particularly in dense urban regions or locations with substantial terrain obstacles.

The minimum observed clearance and number of checked samples are retained in the result.

##### 14.5. NoData-Aware LOS Classification

The LOS algorithm distinguishes three outcomes:

| LOS status | Meaning |
| --- | --- |
| `Visible` | At least one valid intermediate sample was evaluated, no obstruction was found, and no missing intermediate sample was encountered. |
| `Blocked` | A confirmed sampled obstacle intersects the line of sight. |
| `Unknown` | Missing, invalid, out-of-bounds, or insufficient data prevents a reliable classification, and no confirmed obstruction was found. |

Missing intermediate DSM values and positions outside the raster view raise a NoData flag. The analysis can continue searching for a confirmed obstruction.

Consequently, a known obstruction produces a blocked result even if an earlier intermediate sample was missing. If no obstruction is found but missing samples exist, the result is unknown. A link for which no valid intermediate samples are available also remains unknown.

This classification avoids treating absent elevation information as proof of an unobstructed link.

The fixed-step implementation is a sampling-based geometric model, not an exact traversal of every intersected raster cell. Finer sampling can change classifications and computational cost. It does not create additional spatial information beyond the original 15 m source resolution.

#### 15. CPU-Based Parallel Computing

Source-to-target LOS evaluations are independent computations for a given read-only geographical context, making the workload suitable for CPU-based parallel execution.

WispPlanner implements three execution strategies:

| Execution strategy | Scheduling model |
| --- | --- |
| Sequential | POP candidates and their target buildings are evaluated without explicit parallel scheduling, providing a correctness and performance baseline. |
| Target-Level Parallel | One POP candidate is processed at a time while its independent target-building LOS operations are distributed among workers. |
| POP-Level Parallel | Multiple POP candidates are assigned to workers concurrently, with sequential target analysis within each candidate. |

```mermaid
flowchart TD
    subgraph S["Sequential"]
        S1["Target 1"] --> S2["Target 2"] --> S3["Target 3"]
    end
    subgraph T["Target-Level Parallel"]
        T0["POP 1"] --> T1["Worker 1: target subset"]
        T0 --> T2["Worker 2: target subset"]
        T0 --> T3["Worker N: target subset"]
    end
    subgraph P["POP-Level Parallel"]
        P0["Shared analysis context"] --> P1["Worker 1: POP 1"]
        P0 --> P2["Worker 2: POP 2"]
        P0 --> P3["Worker N: POP N"]
    end
```

The implementation uses .NET parallel processing, independent LOS calculations, worker-local statistics aggregation and synchronized combination of results. All workers reuse the shared building pool, raster arrays, and spatial index.

The selected production application strategy is target-level parallelism:

```csharp
MultiPopLosResult analysisResult =
    MultiPopLosAlgorithm.Calculate(
        context,
        LosExecutionMode.TargetLevelParallel,
        maxDegreeOfParallelism,
        step,
        cancellationToken);
```

The default maximum degree of parallelism is four, and the API constrains it according to the available logical processor count.

The architecture avoids nested POP-level and target-level parallel scheduling in the selected execution mode. The execution strategy changes the scheduling of calculations, not their intended visibility model.

#### 16. Performance Benchmarking and Validation

The discovery algorithm was benchmarked using real geographical data from Yeniköy, Döşemealtı, Antalya, with 100 selected POP candidates, a 3,000 m analysis radius, a 7.5 m sampling step, and four logical processors.

The development system was equipped with an Intel Core i7-7500U CPU and 16 GB of RAM.

##### Workload Characteristics

| Metric | Result |
| --- | ---: |
| Selected and analyzed POP candidates | 100 |
| Shared building collection | 29,461 |
| Total source-to-target LOS calculations | 1,739,250 |
| Total checked intermediate samples | 193,756,819 |
| Visible links | 333,497 |
| Blocked links | 1,404,779 |
| Unknown links | 974 |
| Count validation | Passed |

The link counts refer to candidate-target pairs rather than unique buildings. The same target may be evaluated by multiple candidates.

##### Execution Strategy Comparison

| Execution mode | Maximum degree of parallelism | LOS analysis time | Speedup |
| --- | ---: | ---: | ---: |
| Sequential | 1 | 88.7836 s | 1.00× |
| Target-Level Parallel | 4 | 55.2553 s | 1.61× |
| POP-Level Parallel | 4 | 56.7284 s | 1.57× |

```mermaid
xychart-beta
    title "Measured LOS analysis duration (seconds)"
    x-axis ["Sequential", "Target parallel", "POP parallel"]
    y-axis "Seconds" 0 --> 100
    bar [88.78, 55.26, 56.73]
```

Target-level parallelism reduced the measured analysis duration by approximately **37.8%** relative to the sequential baseline.

$$
Speedup=\frac{T_{sequential}}{T_{parallel}}
$$

$$
Reduction=\left(1-\frac{T_{parallel}}{T_{sequential}}\right)\times100
$$

The complete request durations, including preparation, were approximately 96.46 s, 61.02 s, and 61.60 s for sequential, target-level parallel, and POP-level parallel execution, respectively.

All three execution strategies produced identical aggregate visibility classifications, sample counts, and count-validation outcomes in this test. Aggregate matching demonstrates consistency for the tested workload but is not equivalent to exhaustive per-link or universal correctness verification.

The results are measured on one hardware configuration and dataset; performance varies with processor characteristics, candidate count, building density, sampling step, raster coverage, and early-termination frequency.

#### 17. Visibility-Based Candidate Ranking and Optimization

After all selected candidates have been evaluated, the algorithm ranks them according to their C# LOS statistics.

The optimization is not based on absolute building elevation or estimated building height alone.

The final ranking uses the following priorities:

1. Number of visible target buildings, descending.
2. LOS visibility ratio, descending.
3. Estimated building height, descending.
4. Original candidate rank as a deterministic tie-breaker.

The LOS statistics satisfy the following count relationship:

$$
N_{analyzed}=N_{visible}+N_{blocked}+N_{unknown}
$$

The visibility ratio uses the entire analyzed target count, including unknown results:

$$
VisibilityRatio_{LOS}=\frac{N_{visible}}{N_{analyzed}}\times100
$$

For a candidate set $C$ and target set $B_p$ within the radius of candidate $p$, the primary optimization objective is:

$$
POP^*=\underset{p\in C}{\arg\max}\sum_{b\in B_p}\mathbf{1}[LOS(p,b)=Visible]
$$

Where:

- $C$ is the height-filtered, spatially separated candidate set.
- $B_p$ is the set of eligible target building records around candidate $p$.
- $\mathbf{1}[\cdot]$ equals 1 for a visible link and 0 otherwise.
- $POP^*$ represents the best evaluated POP candidate according to the primary objective.

This objective prioritizes the absolute number of potential geometrically visible target buildings rather than favoring a high percentage over a small number of surrounding targets.

##### Example: Yeniköy POP Discovery

In the Yeniköy benchmark, the building identified as **15 (Şelale Termessos Hastanesi)** was initially ranked third but achieved the highest final optimization rank.

| Metric | Result |
| --- | ---: |
| Original POP rank | 3 |
| Final optimization rank | 1 |
| Estimated building height | 26.80 m |
| DSM P95 elevation | 327.15 m |
| DTM elevation | 300.34 m |
| GDAL visible buildings | 3,159 |
| GDAL visibility ratio | 16.96% |
| C# LOS analyzed buildings | 18,624 |
| C# LOS visible buildings | 6,387 |
| C# LOS blocked buildings | 12,236 |
| C# LOS unknown buildings | 1 |
| C# LOS visibility ratio | 34.29% |
| Checked LOS samples | 2,971,404 |

This demonstrates why the tallest candidate is not automatically the best POP location. Surrounding terrain, obstacles, building distribution, and candidate position all affect the final visibility-based ranking.

GDAL viewshed and C# LOS results are reported separately because they implement different visibility evaluation procedures. The different counts are not in themselves a direct measure of which method is more accurate.

#### 18. Result Generation, API Integration, and Persistence

The final application algorithm is implemented in the `FindPopCandidateAlgorithm` class, which coordinates preparation, parallel LOS evaluation, ranking, and conversion of analysis results into `PopCandidateDto` objects.

The principal application flow follows the project's Clean Architecture-based separation of concerns:

```mermaid
flowchart TD
    UI["Web application"] --> AC["PopDiscoveryController"]
    AC --> AS["PopDiscoveryService"]
    AS --> ALG["FindPopCandidateAlgorithm"]
    ALG --> PCB["PopAnalysisContextBuilder"]
    PCB --> IR["IPopDiscoveryRepository"]
    IR --> REP["PopDiscoveryRepository"]
    REP --> DB[("PostgreSQL / PostGIS")]
    PCB --> CT["Shared PopAnalysisContext (RAM)"]
    CT --> LOS["MultiPopLosAlgorithm"]
    LOS --> R["Ranked List of PopCandidateDto"]
    R --> UI
```

The controller exposes the discovery endpoint:

```http
GET /api/PopDiscovery/find-pop-candidates
```

Example query parameters:

```text
mahalleId=<neighborhood-guid>
limit=100
minimumSpacing=100
minimumHeight=10
step=7.5
maxDegreeOfParallelism=4
includeTargetBuildings=false
```

It also exposes neighborhood statistics separately through:

```http
GET /api/PopDiscovery/mahalle-statistics?mahalleId=<neighborhood-guid>
```

Each returned candidate contains:

- Building identity, address details, original geography, and projected analysis geometry.
- Available building-level GEM-15 DSM, DTM, percentile, and normalized height statistics.
- Original candidate rank and final optimization rank.
- GDAL total, visible, invisible, and unknown building counts.
- GDAL visibility ratio and visible area.
- C# LOS analyzed, visible, blocked, and unknown building counts.
- C# LOS visibility ratio and analysis duration.
- Total checked LOS samples.
- Spatial query and raster view creation times.
- Total candidate analysis duration and count-validation status.

When `includeTargetBuildings` is enabled, the algorithm additionally evaluates and returns detailed target-building results, including visibility status, distance, minimum clearance, and sample count. This optional operation performs additional LOS computations and increases the size of the response.

Discovery results are returned without automatically persisting every candidate. The user can save selected candidates to the `public.pop_adaylari` table through the POP candidate management functionality.

The persisted record can include elevation data, ranking, GDAL and LOS statistics, analysis configuration, execution metrics, analysis run identifiers, timestamps, target-building count, and field information such as structure type, electricity availability, property permission, antenna mounting height, and backhaul notes. The target-building field stores a count, not the complete collection of per-link results.

Saved candidates support subsequent field evaluation and the separate sector and RF antenna optimization modules.

#### 19. Scope and Engineering Limitations

The discovery pipeline is designed as a decision-support tool for identifying promising sites before field validation, rather than a guarantee of operational wireless coverage.

- The optimal result is relative to the selected candidate set, the input dataset, the search radius, and the implemented visibility objective. It is not a proven global optimum across all buildings.
- Building heights and rooftop positions are estimated from 15 m GEM-15 raster data and address-point sampling, not from surveyed building heights or exact rooftop footprints.
- Fixed-step LOS sampling may miss some intersected cells; changing the sampling step can affect classifications and runtime.
- GDAL and C# LOS visibility are geometric surface-based estimates. They do not, on their own, account for antenna installation height, Fresnel-zone clearance, diffraction, interference, throughput, subscriber demand, regulatory constraints, or the availability of power, property permission, and backhaul.
- Measured structure height, actual antenna installation height, RF link budgets, antenna radiation patterns, geometric sector arrangements, and field inspections are addressed through later planning stages.
- Unknown classifications are preserved instead of assuming that missing elevation data is visible or blocked.

By combining precomputed geospatial data, height-first candidate selection, NoData-aware raster visibility, shared in-memory computation, zero-copy raster access, STRtree indexing, parallel LOS evaluation, and visibility-based optimization, WispPlanner converts a largely manual infrastructure discovery task into a systematic and measurable computational planning workflow.

### Automatic Geometric Sector Optimization

WispPlanner provides an automated computational geometry-based approach to determining optimal sector orientations for Point-to-Multipoint (PTMP) wireless network deployments.

The primary objective is to identify sector configurations that maximize the number of geometrically covered target buildings or minimize the imbalance between multiple sectors around a selected Point of Presence (POP).

Rather than relying on manual azimuth selection and visual geographical assessments, the optimization algorithm combines angular normalization, angular sorting, circular arrays, sliding window algorithms, the two-pointers technique, modular arithmetic, rotational symmetry, minimax optimization, and lexicographic optimization.

The geometric sector optimization algorithm is implemented in the `AutomaticSectorOptimizer` class.

#### 1. End-to-End Algorithm Workflow

```mermaid
flowchart TD
    A["Selected POP candidate"] --> B["Retrieve surrounding buildings"]
    B --> C["PostGIS distance and azimuth calculations"]
    C --> D["Angular validation and normalization"]
    D --> E["Angular sorting"]
    E --> F["Sorted azimuth array"]
    F --> G["Extended circular array"]
    G --> H["90-degree sliding window"]
    G --> I["120-degree sliding window"]
    F --> J["Omnidirectional coverage"]
    F --> K["Four-sector rotation search"]
    K --> L["Rotational symmetry"]
    L --> M["Minimax and sum of squares optimization"]
    H --> N["Sector optimization results"]
    I --> N
    J --> N
    M --> N
    N --> O["Interactive geographical visualization"]
```

The optimization pipeline consists of the following stages:

1. Retrieve the selected POP candidate.
2. Retrieve surrounding building address records within the configured analysis radius.
3. Calculate geographical distances and azimuth angles.
4. Validate and normalize target azimuths.
5. Sort the angular dataset.
6. Construct an extended circular array.
7. Evaluate single 90-degree and 120-degree sector configurations.
8. Evaluate omnidirectional coverage.
9. Evaluate four-sector configurations using rotational symmetry.
10. Select the optimal sector orientations.
11. Calculate geometrical coverage statistics.
12. Return the optimization results for geographical visualization.

#### 2. Supported Sector Configurations

The platform supports four different geometrical sector configurations.

| Configuration | Number of sectors | Individual beamwidth | Total angular coverage |
| --- | ---: | ---: | ---: |
| Single 90° sector | 1 | 90° | 90° |
| Single 120° sector | 1 | 120° | 120° |
| Omnidirectional | 1 | 360° | 360° |
| Four-sector configuration | 4 | 90° | 360° |

Single-sector configurations maximize the number of buildings contained within a directional angular interval.

The four-sector configuration provides complete angular coverage while minimizing the imbalance in target distribution between sectors.

```text
Single 90°        Single 120°       Omnidirectional       Four 90° sectors

     \ | /             \ | /              ______               \  |  /
      \|/               \|/             /        \              \ | /
       P                 P             |    P     |          ---- P ----
                                        \________/              / | \
                                                               /  |  \

P = Point of Presence
```

The diagrams are conceptual illustrations of the supported configurations.

#### 3. Geospatial Target Acquisition

The selected POP candidate represents the central reference point of the sector optimization process.

The `PopOptimizationRepository` retrieves the POP information and surrounding building address records from PostgreSQL/PostGIS.

Unlike the automatic POP discovery module, sector optimization begins with an already selected POP location rather than searching for new candidate locations.

The geographical target retrieval process uses:

- Spatial bounding box filtering.
- Geographic distance calculations.
- Radius-based spatial filtering.
- Geographic azimuth calculations.
- Exclusion of building records located at the POP coordinates.

The primary PostGIS functions include:

- `ST_Buffer`
- `ST_Envelope`
- `ST_DWithin`
- `ST_Distance`
- `ST_Azimuth`
- `ST_Equals`

The geographical distance between the POP and a target building is calculated using PostGIS geography operations.

```sql
ST_Distance(
    pop_geometry::geography,
    building_geometry::geography
)
```

The geographical azimuth is calculated as:

```sql
DEGREES(
    ST_Azimuth(
        pop_geometry::geography,
        building_geometry::geography
    )
)
```

These SQL expressions illustrate the spatial operations used during target acquisition.

Each target building is represented by its geographical coordinates, distance from the selected POP, azimuth angle, and available elevation attributes.

The spatial dataset is retrieved before the angular optimization begins. Consequently, the sector optimization algorithm does not perform additional database queries for every evaluated orientation.

#### 4. Angular Representation and Azimuth Normalization

The geographical target collection is represented as:

$$
B=\{b_1,b_2,\ldots,b_n\}
$$

Each building has a corresponding azimuth angle relative to the POP:

$$
A=\{\theta_1,\theta_2,\ldots,\theta_n\}
$$

Azimuth angles follow the geographical directional convention.

| Direction | Azimuth |
| --- | ---: |
| North | 0° |
| Northeast | 45° |
| East | 90° |
| Southeast | 135° |
| South | 180° |
| Southwest | 225° |
| West | 270° |
| Northwest | 315° |

```text
                    North
                      0°
                      |
          315°        |        45°
               \      |      /
                \     |     /
West 270° ------------P------------ 90° East
                /     |     \
               /      |      \
          225°        |        135°
                      |
                     180°
                    South
```

All valid azimuth angles are normalized into the interval:

$$
0\leq\theta<360
$$

The normalization function is:

$$
normalize(\theta)=((\theta\bmod360)+360)\bmod360
$$

For example:

| Original angle | Normalized angle |
| ---: | ---: |
| -30° | 330° |
| 0° | 0° |
| 90° | 90° |
| 360° | 0° |
| 390° | 30° |
| 720° | 0° |

An equivalent C# implementation is:

```csharp
private static double NormalizeAngle(double angle)
{
    return ((angle % 360.0) + 360.0) % 360.0;
}
```

Non-finite azimuth values are excluded from the valid angular dataset.

Transforming geographical target locations into one-dimensional angular values allows the optimization algorithm to operate on numerical arrays instead of repeatedly performing complex geographical geometry operations.

#### 5. Angular Sorting

The valid azimuth values are stored in a numerical array and sorted in ascending order.

$$
\theta_1\leq\theta_2\leq\cdots\leq\theta_n
$$

For example:

```text
Unsorted azimuths:

[350, 15, 90, 5, 180, 270, 45]

Sorted azimuths:

[5, 15, 45, 90, 180, 270, 350]
```

The sorted array provides the foundation for efficient angular interval searches.

An equivalent C# operation is:

```csharp
Array.Sort(azimuths);
```

The sorted angular collection is reused across the supported sector configurations.

The time complexity of angular sorting is:

$$
T_{sorting}(n)=O(n\log n)
$$

The numerical azimuth array requires:

$$
S_{angles}(n)=O(n)
$$

A `double` value occupies eight bytes. Therefore, the raw storage requirement for an array containing n azimuth values is:

$$
Memory_{angles}=8n\;bytes
$$

This excludes array headers, building DTOs, and other managed objects.

#### 6. Circular Array Data Structure

Azimuth angles represent a circular coordinate system rather than a conventional linear numerical domain.

A directional sector may cross the 360-degree boundary and include buildings located near both 0° and 360°.

For example, a sector starting at 330° with a beamwidth of 90° covers the following angular intervals:

$$
[330,360)\cup[0,60)
$$

A conventional linear interval search would require separate handling of these two intervals.

WispPlanner eliminates this discontinuity by constructing an extended circular array.

Each element of the sorted azimuth array is duplicated with a 360-degree offset:

$$
A_{extended}=
[\theta_1,\ldots,\theta_n,
\theta_1+360,\ldots,\theta_n+360]
$$

For example:

```text
Original sorted array:

[5, 15, 45, 90, 180, 270, 350]

Extended circular array:

[5, 15, 45, 90, 180, 270, 350,
 365, 375, 405, 450, 540, 630, 710]
```

The original circular interval can now be represented as a continuous linear interval:

$$
[330,420)
$$

The extended array allows the sliding window algorithm to evaluate sectors crossing the north direction without introducing special-case interval splitting.

An equivalent C# implementation is:

```csharp
int n = azimuths.Length;

double[] extended = new double[2 * n];

for (int i = 0; i < n; i++)
{
    extended[i] = azimuths[i];
    extended[i + n] = azimuths[i] + 360.0;
}
```

The construction complexity is:

$$
T_{circular}(n)=O(n)
$$

$$
S_{circular}(n)=O(n)
$$

The extended array contains exactly 2n numerical elements.

Its raw numerical storage requirement is:

$$
Memory_{extended}=16n\;bytes
$$

The original and extended azimuth arrays together require approximately:

$$
Memory_{combined}=24n\;bytes
$$

This calculation represents the raw numerical array storage rather than the complete optimization process memory.

#### 7. Sliding Window Algorithm

The sliding window algorithm identifies the angular interval containing the maximum number of target buildings for a specified sector beamwidth.

Let the sector beamwidth be:

$$
\beta
$$

For a sector starting at angle s, the geometrical coverage count is defined as:

$$
C(s,\beta)=
\sum_{i=1}^{n}
\mathbf{1}
[normalize(\theta_i-s)<\beta]
$$

Where the indicator function returns one when the target building lies inside the sector and zero otherwise.

The optimization objective is:

$$
s^*=\underset{s}{\arg\max}\;C(s,\beta)
$$

The algorithm uses a half-open angular interval:

$$
[s,s+\beta)
$$

The starting boundary is included, while the ending boundary is excluded.

This boundary convention ensures consistent angular membership evaluation.

For the single-sector maximum-count objective, it is sufficient to evaluate sector starting positions associated with target azimuths. An optimal nonempty interval can be shifted to its first included target without losing its previously included targets.

This avoids the need to evaluate every possible continuous angular orientation.

#### 8. Two-Pointers Technique

The sliding window algorithm uses two monotonically advancing pointers.

| Pointer | Responsibility |
| --- | --- |
| Left pointer | Identifies the beginning of the current angular interval. |
| Right pointer | Identifies the exclusive ending position of the current interval. |

For each left pointer position, the right pointer advances while the angular difference remains smaller than the specified beamwidth.

$$
A_{extended}[right]-A_{extended}[left]<\beta
$$

The number of buildings inside the current interval is:

$$
C=right-left
$$

The right pointer is not reset to the beginning of the array after every iteration.

Both pointers advance monotonically, preventing repeated traversal of the same angular elements.

```text
Example: 90-degree sector

Sorted azimuths:

[5, 15, 45, 90, 180, 270, 350]

First window:

[5, 15, 45, 90, 180, 270, 350]
 ^               ^
 left            right

Covered buildings = 4

Angular interval = [5°, 95°)
```

The following C# example illustrates the core computational logic:

```csharp
int right = 0;
int bestCount = 0;
double bestStart = 0;

for (int left = 0; left < n; left++)
{
    while (
        right < left + n &&
        extended[right] - extended[left] < beamwidth)
    {
        right++;
    }

    int currentCount = right - left;

    if (currentCount > bestCount)
    {
        bestCount = currentCount;
        bestStart = extended[left];
    }
}
```

The `right < left + n` condition prevents counting the same target building more than once through the duplicated circular array.

When multiple intervals contain the same maximum number of buildings, the first encountered optimal interval is retained.

Although the implementation contains a nested loop, the total number of pointer movements remains linear.

$$
T_{slidingWindow}(n)=O(n)
$$

The auxiliary space complexity of the pointer operations themselves is:

$$
S_{pointers}(n)=O(1)
$$

The complete single-sector optimization requires O(n) additional array storage because of the circular array.

Including angular sorting, the total computational complexity becomes:

$$
T_{singleSector}(n)=O(n\log n)
$$

#### 9. Automatic 90-Degree Sector Optimization

The 90-degree sector configuration uses a fixed horizontal beamwidth of:

$$
\beta=90^\circ
$$

The sliding window algorithm evaluates the angular dataset and identifies the interval containing the maximum number of target buildings.

The optimal starting angle is:

$$
s^*_{90}=
\underset{s}{\arg\max}\;C(s,90)
$$

The corresponding antenna orientation is represented by the center of the selected interval:

$$
Azimuth_{90}=normalize(s^*_{90}+45)
$$

For example, if the selected starting angle is 330°, the sector covers:

$$
[330,360)\cup[0,60)
$$

The corresponding center azimuth is:

$$
normalize(330+45)=15^\circ
$$

The resulting configuration includes the optimal sector orientation, beamwidth, covered building count, and geometrical coverage ratio.

#### 10. Automatic 120-Degree Sector Optimization

The same circular sliding window algorithm is reused for the 120-degree configuration.

$$
\beta=120^\circ
$$

The optimal starting angle is:

$$
s^*_{120}=
\underset{s}{\arg\max}\;C(s,120)
$$

The optimal center azimuth is:

$$
Azimuth_{120}=normalize(s^*_{120}+60)
$$

The wider angular interval allows the optimization algorithm to evaluate an alternative directional sector configuration.

The 90-degree and 120-degree configurations share the same underlying angular optimization principles.

Because both configurations operate on the same valid target dataset, the maximum geometrical coverage count of the 120-degree configuration cannot be smaller than that of the 90-degree configuration.

This relationship concerns geometrical coverage only. It does not imply that a wider antenna beamwidth provides superior RF performance.

#### 11. Omnidirectional Coverage Evaluation

The omnidirectional configuration covers the complete angular domain.

$$
\beta=360^\circ
$$

All valid target azimuths are geometrically included.

$$
C_{omni}=n
$$

The geometrical coverage ratio is:

$$
CoverageRatio_{omni}=100\%
$$

For an empty target collection, the coverage ratio is defined as zero.

No directional orientation search is necessary.

After angular preprocessing, the omnidirectional target count can be obtained directly from the array length.

$$
T_{omni}=O(1)
$$

$$
S_{omni}=O(1)
$$

The omnidirectional configuration provides a reference for comparing directional sector coverage counts.

Complete angular coverage does not guarantee complete wireless service coverage.

#### 12. Four-Sector Configuration Optimization

The four-sector configuration divides the complete angular domain into four equal 90-degree sectors.

$$
4\times90^\circ=360^\circ
$$

Unlike single-sector optimization, every valid target building is geometrically assigned to one of the four sectors.

Therefore, maximizing the total number of covered buildings does not distinguish different four-sector orientations.

The primary objective becomes minimizing the concentration of target buildings within individual sectors.

Let the base rotation angle be:

$$
\alpha
$$

The starting angle of sector k is:

$$
S_k=normalize(\alpha+90k)
$$

Where:

$$
k\in\{0,1,2,3\}
$$

The center azimuth of each sector is:

$$
M_k=normalize(\alpha+90k+45)
$$

For example, a base rotation of 20° produces:

| Sector | Start angle | Center azimuth | End angle |
| --- | ---: | ---: | ---: |
| Sector 1 | 20° | 65° | 110° |
| Sector 2 | 110° | 155° | 200° |
| Sector 3 | 200° | 245° | 290° |
| Sector 4 | 290° | 335° | 20° |

The fourth sector crosses the 360-degree boundary.

#### 13. Constant-Time Sector Assignment

Each target building is assigned to exactly one sector using modular arithmetic and integer indexing.

The relative azimuth is:

$$
\theta_{relative}=normalize(\theta_i-\alpha)
$$

The corresponding sector index is:

$$
sector(\theta_i,\alpha)=
\left\lfloor
\frac{normalize(\theta_i-\alpha)}{90}
\right\rfloor
$$

The resulting index belongs to:

$$
sector(\theta_i,\alpha)\in\{0,1,2,3\}
$$

An equivalent C# implementation is:

```csharp
double relativeAngle =
    NormalizeAngle(azimuth - baseRotation);

int sectorIndex =
    (int)(relativeAngle / 90.0);

sectorCounts[sectorIndex]++;
```

A fixed-size integer array stores the target count of each sector:

```csharp
int[] sectorCounts = new int[4];
```

This approach eliminates the need to construct four independent geographical polygons and perform repeated point-in-polygon tests for every target.

Each target assignment requires constant time:

$$
T_{assignment}=O(1)
$$

Assigning all n target buildings for one rotation requires:

$$
T_{distribution}(n)=O(n)
$$

The fixed-size sector count array requires:

$$
S_{distribution}=O(1)
$$

#### 14. Rotational Symmetry and Search Space Reduction

A configuration containing four identical 90-degree sectors exhibits rotational symmetry.

Rotating the complete configuration by 90 degrees produces the same geographical partition with different sector labels.

For example:

```text
Base rotation: 0°

Sector boundaries:
0°, 90°, 180°, 270°

Base rotation: 90°

Sector boundaries:
90°, 180°, 270°, 0°
```

Both configurations contain the same geographical boundaries.

The optimization objective is independent of sector labels because it evaluates the distribution of building counts rather than the identity of a particular sector.

Consequently, the complete integer rotation search space:

$$
\alpha\in\{0,1,\ldots,359\}
$$

Can be reduced to:

$$
\alpha\in\{0,1,\ldots,89\}
$$

The algorithm evaluates 90 distinct base rotations using a one-degree angular resolution.

The reduction in the number of evaluated configurations is:

$$
Reduction=
\left(1-\frac{90}{360}\right)\times100
$$

$$
Reduction=75\%
$$

This reduces the number of rotation evaluations by a factor of four.

The 75% reduction applies specifically to the number of evaluated integer rotation configurations. It does not represent a measured 75% reduction in total application execution time.

The resulting optimum is relative to the implemented one-degree rotation search resolution.

#### 15. Minimax Sector Distribution Optimization

For a given base rotation, the target distribution is represented by:

$$
D(\alpha)=[c_0,c_1,c_2,c_3]
$$

The sector counts satisfy:

$$
\sum_{k=0}^{3}c_k=n
$$

The primary optimization objective is to minimize the maximum number of buildings assigned to any individual sector.

$$
F_1(\alpha)=\max_{k=0}^{3}c_k
$$

The minimax optimization objective is:

$$
\alpha^*=
\underset{\alpha\in\{0,\ldots,89\}}{\arg\min}
\left(\max_{k=0}^{3}c_k\right)
$$

For example, consider two different rotation configurations containing 1,000 target buildings.

| Configuration | Sector 1 | Sector 2 | Sector 3 | Sector 4 | Maximum count |
| --- | ---: | ---: | ---: | ---: | ---: |
| Configuration A | 400 | 300 | 200 | 100 | 400 |
| Configuration B | 280 | 260 | 240 | 220 | 280 |

Both configurations provide complete angular coverage.

However, Configuration B is preferred because its most heavily populated sector contains fewer target buildings.

The theoretical lower bound for the maximum sector count is:

$$
F_{1,min}\geq\left\lceil\frac{n}{4}\right\rceil
$$

For 1,000 target buildings, the theoretical lower bound is 250 buildings per sector.

The actual geographical distribution may prevent this ideal balance from being achieved.

#### 16. Sum of Squares Minimization

Multiple rotation configurations may produce the same maximum sector count.

A secondary optimization objective is therefore required to distinguish configurations with equal minimax scores.

WispPlanner uses the sum of squared sector counts:

$$
F_2(\alpha)=\sum_{k=0}^{3}c_k^2
$$

Squaring the counts penalizes uneven target distributions.

For example:

| Configuration | Sector counts | Maximum count | Sum of squares |
| --- | --- | ---: | ---: |
| Configuration A | [300, 300, 300, 100] | 300 | 280,000 |
| Configuration B | [300, 250, 250, 200] | 300 | 255,000 |

Both configurations have the same maximum sector count.

Configuration B is preferred because it produces a smaller sum of squared counts.

The relationship between the sum of squares and distribution variance can be expressed using the mean sector count:

$$
\mu=\frac{n}{4}
$$

The population variance is:

$$
\sigma^2=
\frac{1}{4}\sum_{k=0}^{3}(c_k-\mu)^2
$$

Since the total number of targets remains constant:

$$
\sigma^2=
\frac{1}{4}\sum_{k=0}^{3}c_k^2-\mu^2
$$

Therefore, minimizing the sum of squared counts is equivalent to minimizing the population variance of the sector distribution when the total target count is fixed.

The implementation uses a 64-bit integer representation for the sum of squared counts to reduce the risk of integer overflow.

#### 17. Lexicographic Optimization

The final four-sector configuration is selected using two ordered optimization objectives.

1. Minimize the maximum individual sector count.
2. Minimize the sum of squared sector counts when the maximum counts are equal.

The complete optimization objective is:

$$
\alpha^*=
\underset{\alpha\in\{0,\ldots,89\}}{\arg\min}
\left(
\max_{k=0}^{3}c_k,
\sum_{k=0}^{3}c_k^2
\right)
$$

The objectives are compared lexicographically rather than combined into an arbitrary weighted score.

An equivalent C# comparison is:

```csharp
bool isBetter =
    currentMax < bestMax ||
    (
        currentMax == bestMax &&
        currentSumOfSquares < bestSumOfSquares
    );
```

When both optimization metrics are equal, the first encountered configuration is retained.

The resulting optimization process is deterministic for the same valid angular dataset and rotation search resolution.

#### 18. Four-Sector Rotation Search Algorithm

The algorithm evaluates each of the 90 distinct base rotation angles.

```mermaid
flowchart TD
    A["Initialize best configuration"] --> B["Set base rotation to zero"]
    B --> C["Initialize four sector counters"]
    C --> D["Assign target buildings to sectors"]
    D --> E["Calculate maximum sector count"]
    E --> F["Calculate sum of squared counts"]
    F --> G{"Better configuration?"}
    G -->|Yes| H["Update best configuration"]
    G -->|No| I["Advance rotation"]
    H --> I
    I --> J{"More rotations?"}
    J -->|Yes| C
    J -->|No| K["Return optimal sector configuration"]
```

The following C# example illustrates the core rotation search logic:

```csharp
int bestRotation = 0;
int bestMax = int.MaxValue;
long bestSumOfSquares = long.MaxValue;

int[] bestCounts = new int[4];

for (int rotation = 0; rotation < 90; rotation++)
{
    int[] counts = new int[4];

    foreach (double azimuth in azimuths)
    {
        double relativeAngle =
            NormalizeAngle(azimuth - rotation);

        int sectorIndex =
            (int)(relativeAngle / 90.0);

        counts[sectorIndex]++;
    }

    int currentMax = counts.Max();

    long currentSumOfSquares = 0;

    foreach (int count in counts)
    {
        currentSumOfSquares += (long)count * count;
    }

    bool isBetter =
        currentMax < bestMax ||
        (
            currentMax == bestMax &&
            currentSumOfSquares < bestSumOfSquares
        );

    if (isBetter)
    {
        bestRotation = rotation;
        bestMax = currentMax;
        bestSumOfSquares = currentSumOfSquares;

        Array.Copy(counts, bestCounts, 4);
    }
}
```

The code illustrates the algorithmic principles of the four-sector search rather than reproducing the complete application class.

Unlike the single-sector sliding window algorithm, this stage uses an exhaustive search over the reduced discrete rotation space.

#### 19. Geometrical Coverage Statistics

Each sector configuration produces numerical coverage statistics.

The geometrical coverage ratio is calculated as:

$$
CoverageRatio=
\frac{N_{covered}}{N_{total}}\times100
$$

Where:

- $N_{covered}$ represents the number of target buildings geometrically contained within the configuration.
- $N_{total}$ represents the total number of valid target buildings.

For the four-sector configuration:

$$
N_{covered}=c_0+c_1+c_2+c_3
$$

For nonempty valid target collections:

$$
CoverageRatio_{4-sector}=100\%
$$

The four-sector distribution can additionally be interpreted using the percentage of buildings assigned to each sector:

$$
SectorShare_k=
\frac{c_k}{n}\times100
$$

For example, consider an illustrative target dataset containing 10,000 buildings.

| Configuration | Covered buildings | Geometrical coverage |
| --- | ---: | ---: |
| Single 90° sector | 4,200 | 42% |
| Single 120° sector | 5,600 | 56% |
| Omnidirectional | 10,000 | 100% |
| Four 90° sectors | 10,000 | 100% |

An illustrative optimized four-sector distribution could be:

| Sector | Target buildings | Distribution share |
| --- | ---: | ---: |
| Sector 1 | 2,600 | 26% |
| Sector 2 | 2,500 | 25% |
| Sector 3 | 2,500 | 25% |
| Sector 4 | 2,400 | 24% |

These values demonstrate how geometrical optimization results can be interpreted. They are illustrative examples rather than measured WispPlanner benchmark results.

#### 20. Computational Complexity Analysis

Let:

- n represent the number of valid target building azimuths.
- r represent the number of evaluated base rotation angles.
- k represent the number of sectors.

For the implemented four-sector configuration:

$$
r=90,\qquad k=4
$$

| Computational operation | Time complexity | Auxiliary space complexity |
| --- | --- | --- |
| Angular validation and normalization | O(n) | O(n) |
| Angular sorting | O(n log n) | Implementation-dependent sorting workspace |
| Extended circular array construction | O(n) | O(n) |
| Single 90° sliding window | O(n) | O(1) after array construction |
| Single 120° sliding window | O(n) | O(1) after array construction |
| Omnidirectional evaluation | O(1) | O(1) |
| Individual sector assignment | O(1) | O(1) |
| One four-sector distribution evaluation | O(n) | O(1) |
| Complete four-sector rotation search | O(rn) | O(1) |
| Sector count comparison | O(1) | O(1) |

The overall computational time complexity is:

$$
T(n,r)=O(n\log n+rn)
$$

Since the number of evaluated rotation angles is constant:

$$
r=90
$$

The rotation search becomes:

$$
O(90n)=O(n)
$$

Therefore, the overall computational time complexity is:

$$
T(n)=O(n\log n)
$$

The overall auxiliary space complexity is:

$$
S(n)=O(n)
$$

These complexity calculations describe the application-level angular optimization process and exclude database query execution, geographical data retrieval, DTO construction, network communication, and frontend rendering.

##### Sliding Window versus Naive Interval Search

A naive approach could evaluate each target azimuth as a possible sector start and independently scan every target building.

Its worst-case time complexity would be:

$$
T_{naive}(n)=O(n^2)
$$

The sorted circular array and two-pointers approach reduces this to:

$$
T_{optimized}(n)=O(n\log n)
$$

After sorting and circular array construction, the interval search itself requires only:

$$
O(n)
$$

This improvement is particularly important when evaluating dense geographical regions containing thousands of target building records.

##### Theoretical Operation Count Comparison

For an illustrative dataset containing 10,000 target buildings:

| Approach | Approximate operation scale |
| --- | ---: |
| Naive pairwise interval search | 100,000,000 |
| Sorting — n log₂ n | 132,877 |
| Single sliding window — pointer movement scale | Linear |
| Four-sector search without rotational symmetry | 3,600,000 target assignments |
| Four-sector search with rotational symmetry | 900,000 target assignments |

These figures describe theoretical computational workload scales rather than measured execution times.

#### 21. Data Structures and Algorithmic Techniques

The geometric sector optimization module combines several fundamental computer science concepts.

| Data structure or technique | Application |
| --- | --- |
| Array | Contiguous storage of target azimuth values. |
| Circular array | Representation of angular intervals crossing the 360-degree boundary. |
| Fixed-size integer array | Storage of four-sector target distribution counts. |
| Angular sorting | Preparation of ordered angular data. |
| Sliding window | Maximum directional sector coverage search. |
| Two pointers | Linear traversal of angular intervals. |
| Modular arithmetic | Angle normalization and sector assignment. |
| Direct indexing | Constant-time sector counter updates. |
| Computational geometry | Representation and evaluation of directional coverage. |
| Rotational symmetry | Reduction of the four-sector rotation search space. |
| Exhaustive search | Evaluation of the 90 distinct integer base rotations. |
| Minimax optimization | Minimization of the most heavily populated sector. |
| Sum of squares minimization | Reduction of target distribution imbalance. |
| Lexicographic optimization | Ordered comparison of multiple optimization objectives. |
| Deterministic tie-breaking | Reproducible selection between equivalent configurations. |

#### 22. In-Memory Computational Processing

The sector optimization algorithm separates geographical data retrieval from angular computational processing.

PostgreSQL/PostGIS performs the geographical filtering, distance calculation, and azimuth calculation stages.

The application then operates on numerical arrays stored in managed memory.

```mermaid
flowchart TD
    DB[("PostgreSQL / PostGIS")] --> R["PopOptimizationRepository"]
    R --> B["Target building collection"]
    B --> A["Normalized azimuth array"]
    A --> S["Sorted angular array"]
    S --> C["Extended circular array"]
    C --> W1["90-degree sliding window"]
    C --> W2["120-degree sliding window"]
    S --> O["Omnidirectional count"]
    S --> F["Four-sector rotation search"]
    W1 --> RES["Optimization results"]
    W2 --> RES
    O --> RES
    F --> RES
```

The computational design provides the following benefits:

- Geographical target data is retrieved before angular optimization.
- Numerical arrays provide direct indexed access.
- Sorted angular data can be reused across configurations.
- Circular arrays eliminate repeated angular boundary handling.
- Sector assignment uses direct integer indexing.
- The four-sector search requires only a fixed number of counters per evaluated rotation.
- No raster sampling is required during the geometric sector optimization stage.
- No per-orientation database queries are required.

Unlike the automatic POP discovery module, geometric sector optimization does not require `RasterGrid`, `RasterGridView`, or parallel LOS calculations.

The angular optimization algorithm uses a separate computational model based on the spatial distribution of target azimuths.

#### 23. Software Architecture and API Integration

The geometric sector optimization functionality is integrated into the application through the existing Clean Architecture-based structure.

| Component | Responsibility |
| --- | --- |
| `PopOptimizationController` | HTTP request handling and optimization endpoint management. |
| `PopOptimizationService` | Optimization workflow orchestration. |
| `IPopOptimizationRepository` | Data retrieval abstraction. |
| `PopOptimizationRepository` | POP information and geographical target retrieval. |
| `AutomaticSectorOptimizer` | Angular and geometrical sector optimization. |
| PostgreSQL/PostGIS | Spatial filtering, geographical distance, and azimuth calculations. |
| Web client | Optimization result presentation and geographical visualization. |

```mermaid
flowchart TD
    UI["Web application"] --> C["PopOptimizationController"]
    C --> S["PopOptimizationService"]
    S --> IR["IPopOptimizationRepository"]
    IR --> R["PopOptimizationRepository"]
    R --> DB[("PostgreSQL / PostGIS")]
    R --> B["POP and target building data"]
    B --> S
    S --> A["AutomaticSectorOptimizer"]
    A --> O1["Optimal 90-degree sector"]
    A --> O2["Optimal 120-degree sector"]
    A --> O3["Omnidirectional configuration"]
    A --> O4["Balanced four-sector configuration"]
    O1 --> RES["Optimization results"]
    O2 --> RES
    O3 --> RES
    O4 --> RES
    RES --> UI
```

The sector optimization results provide the geometrical information required to compare supported configurations, including sector orientations, beamwidths, covered building counts, and target distribution statistics.

The resulting configurations can be evaluated independently through the RF antenna optimization functionality.

#### 24. Scope and Engineering Limitations

The geometric sector optimization module is designed to evaluate angular target coverage and target distribution around a selected POP.

Its results represent geometrical coverage rather than guaranteed operational wireless coverage.

Important engineering limitations include:

- Buildings located within a sector are not necessarily visible from the POP.
- Geometrical coverage does not guarantee sufficient received signal power.
- The optimization does not independently evaluate terrain obstruction or Fresnel-zone clearance.
- Antenna radiation patterns are not represented by ideal geometrical sectors in real deployments.
- Building address counts do not necessarily represent unique physical structures, households, subscribers, or active customers.
- Equal building distribution does not guarantee equal network traffic or throughput distribution.
- The four-sector optimum is limited to the implemented one-degree rotation search resolution.
- The algorithm does not independently optimize frequency allocation, interference, channel utilization, antenna transmission power, or network capacity.
- The optimization does not replace physical site surveys or actual RF measurements.

RF-specific parameters, antenna radiation patterns, directional gain, free-space path loss, receiver sensitivity, received signal power, and fade margin are evaluated separately through the Automatic RF Antenna Optimization module.

By combining angular sorting, circular arrays, sliding window algorithms, the two-pointers technique, rotational symmetry, minimax optimization, and lexicographic comparison, WispPlanner transforms manual sector orientation planning into a deterministic, computationally efficient, and mathematically defined optimization process.

### Automatic RF Antenna Optimization

WispPlanner provides an automated radiation pattern-based Radio Frequency (RF) antenna optimization module designed to identify suitable antenna models and azimuth orientations for Point-to-Multipoint (PTMP) wireless network deployments.

The primary objective is to determine which antenna model and horizontal orientation maximize the number of surrounding target buildings satisfying the configured RF link budget requirements.

Unlike conventional geometric sector planning, which represents antenna coverage using ideal angular intervals, the RF antenna optimization module evaluates directional antenna gain using actual antenna radiation pattern datasets.

The optimization process combines antenna pattern validation, frequency compatibility filtering, elevation-aware distance precomputation, angular normalization, binary search, circular linear interpolation, free-space propagation modeling, RF link budget calculations, discrete exhaustive search, and lexicographic optimization.

The core computational algorithm is implemented in the `AutomaticAntennaOptimizer` class.

#### 1. End-to-End Algorithm Workflow

```mermaid
flowchart TD
    A["Selected POP candidate"] --> B["Retrieve POP installation information"]
    B --> C["Retrieve surrounding target buildings"]
    C --> D["Validate POP structure and antenna heights"]
    D --> E["Calculate absolute POP antenna elevation"]
    E --> F["Calculate subscriber antenna elevations"]
    F --> G["Precompute three-dimensional link distances"]

    H[("Antenna pattern library")] --> I["Pattern quality validation"]
    I --> J["Frequency compatibility filtering"]
    J --> K["Parse and sort radiation pattern samples"]

    G --> L["Antenna and azimuth search"]
    K --> L

    L --> M["Relative azimuth calculation"]
    M --> N["Binary search"]
    N --> O["Circular linear interpolation"]
    O --> P["Directional antenna gain"]
    P --> Q["Optional directional EIRP filtering"]
    Q --> R["Free-space path loss"]
    R --> S["RF link budget calculation"]
    S --> T["Link viability classification"]
    T --> U["Aggregate viable building statistics"]
    U --> V["Select best azimuth for each antenna"]
    V --> W["Rank evaluated antenna models"]
    W --> X["Automatic antenna optimization results"]
```

The complete optimization pipeline consists of:

1. Retrieve the selected POP candidate.
2. Retrieve surrounding building address records.
3. Validate measured structure and antenna installation heights.
4. Calculate the absolute POP antenna elevation.
5. Calculate individual subscriber antenna elevations.
6. Precompute horizontal or three-dimensional link distances.
7. Retrieve antenna radiation pattern datasets.
8. Filter antenna patterns according to data quality.
9. Filter antenna models according to operating frequency.
10. Parse and sort radiation pattern samples.
11. Evaluate possible antenna azimuth orientations.
12. Calculate the relative direction of each target building.
13. Estimate directional antenna gain through circular interpolation.
14. Apply optional directional EIRP filtering.
15. Calculate free-space path loss.
16. Calculate received signal power and link margin.
17. Classify RF link viability.
18. Aggregate viable target statistics.
19. Select the optimal evaluated azimuth for each antenna.
20. Rank compatible antenna models.
21. Return optimization results to the application interface.

#### 2. Geometric Sector Optimization versus RF Antenna Optimization

Geometric sector optimization and RF antenna optimization address different engineering problems.

| Characteristic | Geometric sector optimization | RF antenna optimization |
| --- | --- | --- |
| Primary objective | Maximize angular coverage or balance sector distribution | Maximize RF-viable target count |
| Coverage representation | Ideal angular intervals | Direction-dependent antenna gain |
| Antenna model selection | Not required | Evaluated across compatible antenna models |
| Radiation pattern | Not used | Used |
| Frequency compatibility | Not evaluated | Evaluated |
| Distance-dependent propagation loss | Not evaluated | Evaluated |
| Receiver sensitivity | Not evaluated | Evaluated |
| Fade margin | Not evaluated | Evaluated |
| Three-dimensional distance | Not required | Used when elevation data is available |
| Main computational technique | Sliding window and rotational symmetry | Discrete exhaustive search and numerical interpolation |

A geometrically covered building is not necessarily an RF-viable target.

Similarly, a building outside an antenna's nominal beamwidth may still satisfy the configured link budget requirements because real antenna radiation patterns do not have perfectly defined angular boundaries.

The RF optimization module therefore evaluates directional antenna gain rather than using nominal beamwidth as a strict coverage boundary.

#### 3. Optimization Input Parameters

The automatic antenna optimization algorithm receives three principal input components:

- A POP optimization context containing the selected POP and surrounding target buildings.
- A collection of antenna radiation pattern records.
- A radio link profile containing the configured RF parameters.

The main algorithm interface is:

```csharp
public AutomaticAntennaOptimizationDto Optimize(
    PopOptimizationContextDto context,
    IReadOnlyList<AntennaPattern> antennas,
    RadioLinkProfile profile,
    int azimuthStepDegrees = 1,
    double? maxEirpDbm = null)
```

| Parameter | Description |
| --- | --- |
| `context` | Selected POP, target building collection, and search radius information. |
| `antennas` | Available antenna radiation pattern records. |
| `profile` | Radio frequency and link budget configuration. |
| `azimuthStepDegrees` | Angular search resolution, expressed in degrees. |
| `maxEirpDbm` | Optional directional EIRP filtering threshold. |

The default azimuth search step is one degree.

The operating frequency and transmission power are supplied through the radio link profile. They are not independently optimized by the antenna search algorithm.

#### 4. Geospatial Target Acquisition

The selected POP candidate represents the central geographical reference point of the RF optimization process.

The surrounding building dataset is retrieved from PostgreSQL/PostGIS through the optimization repository.

Each target building contains geographical and engineering attributes required for subsequent RF calculations.

These attributes include:

- Building identity.
- Administrative address identifiers.
- Geographical coordinates.
- Horizontal distance from the POP.
- Geographical azimuth.
- Available GEM-15 ground elevation.
- Available GEM-15 rooftop elevation estimate.

PostGIS geography operations calculate geographical distances and azimuth angles.

The geographical data is retrieved before the antenna optimization begins.

The computational algorithm subsequently reuses the target building collection without issuing additional database queries for each antenna model, azimuth orientation, or individual radio link evaluation.

#### 5. Antenna Radiation Pattern Library

WispPlanner maintains a centralized antenna radiation pattern library within the PostgreSQL database.

```text
antenna_library
└── patterns
```

The antenna library stores technical specifications, radiation pattern samples, manufacturer information, and source-related metadata.

| Attribute | Description |
| --- | --- |
| Pattern SHA-256 | Pattern identification hash. |
| Manufacturer | Antenna manufacturer. |
| Model name | Antenna model identifier. |
| Antenna category | Antenna classification. |
| Polarization | Antenna polarization information. |
| Source archive | Original source archive. |
| Source member | Source file within the archive. |
| Source format | Original radiation pattern format. |
| Quality status | Radiation pattern data quality classification. |
| Angle mapping | Angular sample mapping classification. |
| Value semantics | Interpretation metadata for radiation pattern values. |
| Sample count | Number of radiation pattern samples. |
| Technical specifications | Structured antenna specification data. |
| Samples | Azimuth and elevation radiation pattern values. |
| Imported timestamp | Dataset import information. |

Technical specifications and radiation pattern samples are represented using structured JSON data.

The library separates antenna characteristics from the computational optimization algorithm, allowing additional compatible antenna datasets to be introduced without redesigning the optimization procedure.

#### 6. Antenna Pattern Quality Validation

Not every antenna radiation pattern dataset is suitable for reliable angular evaluation.

Some datasets may contain incomplete angular information, ambiguous sample ordering, unsupported mappings, or insufficient radiation pattern samples.

WispPlanner applies explicit quality constraints before evaluating an antenna.

An antenna must satisfy the following conditions:

| Validation attribute | Required value |
| --- | --- |
| Quality status | `EXPLICIT_ANGLE_DATA` |
| Angle mapping | `EXPLICIT_CSV_ANGLES` or `MSI_EXPLICIT_ANGLES` |
| Sample count | 360 |

The implemented filtering condition is:

```csharp
if (antenna.QualityStatus != "EXPLICIT_ANGLE_DATA" ||
    (
        antenna.AngleMapping != "EXPLICIT_CSV_ANGLES" &&
        antenna.AngleMapping != "MSI_EXPLICIT_ANGLES"
    ) ||
    antenna.SampleCount != 360)
{
    continue;
}
```

Antenna records failing these conditions are excluded from the optimization search.

This filtering reduces the search space and prevents explicitly unsupported radiation pattern mappings from being evaluated.

However, a sample count of 360 does not independently establish that every sample is separated by exactly one degree or that the gain values have been physically calibrated.

#### 7. Frequency Compatibility Filtering

An antenna must support the operating frequency defined in the radio link profile.

Let the configured operating frequency be:

$$
f
$$

Let the supported antenna frequency interval be:

$$
[f_{min},f_{max}]
$$

The compatibility condition is:

$$
f_{min}\leq f\leq f_{max}
$$

The algorithm retrieves the following technical specification fields:

| JSON property | Purpose |
| --- | --- |
| `Frequency Start (MHz)` | Minimum supported frequency. |
| `Frequency End (MHz)` | Maximum supported frequency. |
| `Nominal Gain (dBi)` | Nominal antenna gain. |
| `Beamwidth (Degrees)` | Nominal antenna beamwidth. |

Technical specification values may be represented as JSON numbers or numeric strings.

The parser uses invariant-culture numerical conversion and rejects non-finite values.

The complete compatibility condition includes:

```csharp
return start > 0 &&
       end >= start &&
       frequencyMHz >= start &&
       frequencyMHz <= end &&
       beamwidth > 0 &&
       beamwidth <= 360;
```

For example, consider an illustrative operating frequency of 5,500 MHz.

| Antenna | Supported frequency range | Compatibility |
| --- | --- | --- |
| Antenna A | 5,150–5,850 MHz | Compatible |
| Antenna B | 2,400–2,500 MHz | Incompatible |
| Antenna C | 5,470–5,725 MHz | Compatible |
| Antenna D | 5,725–5,850 MHz | Incompatible |

Only compatible antenna models proceed to the computational search.

Frequency compatibility filtering avoids performing expensive directional evaluations for antenna models that do not support the configured operating frequency.

#### 8. POP Antenna Height Validation

Unlike the automatic POP discovery module, RF antenna optimization uses the measured structure height and the configured antenna installation height.

The selected POP must provide valid values for:

- Measured structure height.
- Antenna mounting height above the structure.

Both values must be finite and nonnegative.

The POP antenna height above ground level is:

$$
H_{POP,AGL}=H_{structure}+H_{mount}
$$

Where:

- $H_{structure}$ is the measured building or structure height.
- $H_{mount}$ is the antenna installation height above the structure.
- AGL means Above Ground Level.

The implemented calculation is:

```csharp
double popAntennaHeightAgl =
    buildingHeight.Value +
    antennaMountHeight.Value;
```

Invalid or missing measured structure and antenna mounting heights cause the optimization operation to fail rather than silently assuming an installation height.

#### 9. Absolute POP Antenna Elevation

The POP antenna elevation relative to the vertical elevation reference is calculated using GEM-15 DTM ground elevation.

$$
Z_{POP}=DTM_{POP}+H_{structure}+H_{mount}
$$

Equivalently:

$$
Z_{POP}=DTM_{POP}+H_{POP,AGL}
$$

The algorithm refers to this absolute antenna elevation as AMSL, or Above Mean Sea Level.

The calculation is performed only when a finite ground elevation is available.

```csharp
double? popAntennaElevationAmsl = null;

if (popGroundElevation is double ground &&
    double.IsFinite(ground))
{
    double calculatedAmsl =
        ground + popAntennaHeightAgl;

    if (double.IsFinite(calculatedAmsl))
    {
        popAntennaElevationAmsl =
            calculatedAmsl;
    }
}
```

For example:

| Parameter | Value |
| --- | ---: |
| GEM-15 DTM ground elevation | 300 m |
| Measured structure height | 25 m |
| Antenna mounting height | 5 m |
| Total antenna height above ground | 30 m |
| Absolute POP antenna elevation | 330 m |

The calculation distinguishes absolute geographical elevation from height above the local ground surface.

#### 10. Individual Subscriber Antenna Elevation

Each target building has its own estimated rooftop elevation.

The subscriber antenna is assumed to be installed two meters above the target building's rooftop.

The implemented mounting height is:

```csharp
const double subscriberAntennaMountHeight = 2.0;
```

The subscriber antenna elevation is:

$$
Z_{subscriber,i}
=
Z_{roof,i}+H_{subscriber,mount}
$$

Using the implemented mounting height:

$$
Z_{subscriber,i}=Z_{roof,i}+2
$$

The rooftop elevation estimate is supplied through the building's GEM-15-based `RoofElevationMeters` attribute.

```csharp
double? subscriberAntennaAmsl = null;

if (building.RoofElevationMeters
        is double roofElevation &&
    double.IsFinite(roofElevation))
{
    subscriberAntennaAmsl =
        roofElevation +
        subscriberAntennaMountHeight;
}
```

Each subscriber antenna therefore receives an individual absolute elevation estimate.

The subscriber antenna height is not assumed to be equal to the POP antenna height above ground.

For example:

| Target building | Estimated rooftop elevation | Subscriber antenna elevation |
| --- | ---: | ---: |
| Building A | 310 m | 312 m |
| Building B | 250 m | 252 m |
| Building C | 180 m | 182 m |

The two-meter mounting height is a fixed modeling assumption rather than a measured installation height for every target building.

#### 11. Three-Dimensional Link Distance Calculation

Horizontal geographical distance does not account for the vertical elevation difference between the transmitting and receiving antennas.

WispPlanner calculates an elevation-aware link distance when both absolute antenna elevations are available.

Let:

- $d_h$ represent horizontal geographical distance.
- $Z_{POP}$ represent absolute POP antenna elevation.
- $Z_{subscriber}$ represent absolute subscriber antenna elevation.

The vertical elevation difference is:

$$
\Delta Z=Z_{subscriber}-Z_{POP}
$$

The three-dimensional distance is:

$$
d_{3D}=\sqrt{d_h^2+\Delta Z^2}
$$

```text
POP antenna
     *
     |\
     | \
     |  \  Three-dimensional distance
  ΔZ |   \
     |    \
     +-----* Subscriber antenna

        d_h
```

An illustrative calculation:

$$
d_h=1000\;m
$$

$$
Z_{POP}=330\;m
$$

$$
Z_{subscriber}=230\;m
$$

$$
\Delta Z=230-330=-100\;m
$$

$$
d_{3D}=\sqrt{1000^2+100^2}
$$

$$
d_{3D}\approx1004.99\;m
$$

The implemented calculation is:

```csharp
double elevationDifference =
    subscriberAmsl - popAmsl;

double horizontalDistance =
    building.DistanceMeters;

double calculatedDistance = Math.Sqrt(
    horizontalDistance * horizontalDistance +
    elevationDifference * elevationDifference
);
```

This distance is an elevation-aware geometric approximation based on horizontal geographical distance and absolute elevation difference.

It does not represent a terrain-following propagation path or an obstruction-aware radio propagation model.

#### 12. Missing Elevation Data and Horizontal Distance Fallback

Not every building record contains a valid rooftop elevation estimate.

The selected POP may also lack valid ground elevation information.

The algorithm initializes the link distance using the available horizontal geographical distance.

```csharp
double distance3D = building.DistanceMeters;
```

The distance is replaced with the calculated three-dimensional distance only when both absolute antenna elevations are available and the calculated result is finite.

| POP antenna elevation | Subscriber antenna elevation | Distance model |
| --- | --- | --- |
| Available | Available | Three-dimensional distance |
| Available | Missing | Horizontal distance |
| Missing | Available | Horizontal distance |
| Missing | Missing | Horizontal distance |

This fallback allows antenna optimization to continue when some elevation attributes are unavailable.

However, horizontal distance fallback may underestimate the actual antenna-to-antenna distance.

The implementation maintains diagnostic counters for buildings with ground elevation information, buildings with rooftop elevation information, and buildings evaluated using three-dimensional distances.

The presence of subscriber DTM information alone is not sufficient for the three-dimensional calculation. The subscriber's rooftop elevation is the relevant endpoint elevation attribute.

#### 13. Link Distance Precomputation

The distance between a selected POP and a target building does not change when a different antenna model or azimuth orientation is evaluated.

Recalculating the same three-dimensional distance inside every antenna and azimuth iteration would introduce redundant computation.

WispPlanner therefore precomputes the target distances once before the antenna search begins.

```csharp
var buildingDistances = context.Buildings
    .Select(building =>
    {
        // Calculate the elevation-aware distance
        // or retain the horizontal fallback.

        return new
        {
            Building = building,
            Distance3D = distance3D
        };
    })
    .ToArray();
```

The code above illustrates the resulting in-memory representation. The complete implementation also includes the elevation validation and diagnostic counters described previously.

```mermaid
flowchart TD
    A["Shared target building collection"] --> B["Calculate subscriber elevations"]
    B --> C["Calculate link distances once"]
    C --> D["Precomputed building distance array"]

    D --> E["Antenna A evaluations"]
    D --> F["Antenna B evaluations"]
    D --> G["Antenna N evaluations"]
```

Let:

- n represent the number of target buildings.
- m represent the number of compatible antenna records.
- k represent the number of evaluated azimuth orientations.

Without distance precomputation, the distance calculation could be repeated:

$$
mkn
$$

times.

With precomputation, the distance preparation requires:

$$
n
$$

target-level distance evaluations.

The distance preprocessing complexity is:

$$
T_{distance}(n)=O(n)
$$

The additional in-memory distance collection requires:

$$
S_{distance}(n)=O(n)
$$

This optimization reduces redundant distance calculations without changing the subsequent antenna search objective.

#### 14. Radiation Pattern Sample Representation

An antenna radiation pattern describes how antenna gain varies with direction.

The antenna pattern evaluator processes numerical samples representing angular positions and associated azimuth and elevation values.

An illustrative JSON representation is:

```json
[
    {
        "angle_deg": 0,
        "azimuth_value": 16.0,
        "elevation_value": 16.0
    },
    {
        "angle_deg": 1,
        "azimuth_value": 15.98,
        "elevation_value": 15.95
    },
    {
        "angle_deg": 2,
        "azimuth_value": 15.94,
        "elevation_value": 15.80
    }
]
```

The actual optimization accepts antenna records containing 360 samples.

The example above shows only three illustrative samples to demonstrate the data structure.

The nominal antenna gain describes a reference antenna characteristic, while the directional radiation pattern provides gain values associated with individual angular directions.

The RF optimization algorithm uses the horizontal azimuth pattern.

Elevation radiation pattern samples are stored in the antenna library, but vertical directional gain and electrical or mechanical downtilt optimization are not applied by the current automatic antenna search.

#### 15. Radiation Pattern Parsing and Angular Sorting

The `AntennaPatternEvaluator` component converts the stored radiation pattern JSON into a numerical representation suitable for repeated angular evaluation.

The optimizer parses the radiation pattern once for each compatible antenna before evaluating its possible azimuth orientations.

```csharp
var samples =
    _patternEvaluator.ParseSamples(
        antenna.Samples);
```

The pattern processing approach includes:

- Reading numerical angular positions.
- Reading azimuth radiation pattern values.
- Reading elevation radiation pattern values.
- Validating numerical values.
- Sorting samples according to angular position.
- Rejecting duplicate angular positions.

Sorting enables efficient binary search during subsequent directional gain evaluations.

Let p represent the number of pattern samples.

The parsing and validation workload is linear in the number of samples, while angular sorting requires:

$$
T_{patternSorting}(p)=O(p\log p)
$$

The numerical pattern representation requires:

$$
S_{pattern}(p)=O(p)
$$

For the supported antenna patterns:

$$
p=360
$$

Parsing is performed outside the orientation and target-building loops, avoiding repeated JSON deserialization for individual RF link calculations.

Malformed pattern data encountered during parsing may cause the operation to fail. The quality metadata filter is not a substitute for complete numerical validation.

#### 16. Antenna Azimuth Search Space

The antenna orientation is represented by its horizontal azimuth angle.

The algorithm evaluates orientations from zero degrees up to, but not including, 360 degrees.

Let the configured azimuth step be:

$$
s
$$

The evaluated orientation set is:

$$
A_s=\{js\mid j\in\mathbb{Z}_{\geq0},\;js<360\}
$$

The number of evaluated orientations is:

$$
k=\left\lceil\frac{360}{s}\right\rceil
$$

The default search resolution is:

$$
s=1^\circ
$$

Therefore:

$$
k=360
$$

The implemented search loop is:

```csharp
for (int azimuth = 0;
     azimuth < 360;
     azimuth += azimuthStepDegrees)
{
    // Evaluate the current antenna orientation.
}
```

The allowed azimuth step range is:

$$
1\leq s\leq360
$$

| Azimuth step | Evaluated orientations |
| ---: | ---: |
| 1° | 360 |
| 2° | 180 |
| 5° | 72 |
| 10° | 36 |
| 15° | 24 |
| 30° | 12 |
| 90° | 4 |
| 360° | 1 |

A smaller step provides a denser orientation search at a higher computational cost.

A larger step reduces the number of evaluated orientations but may miss better configurations between the evaluated angles.

The algorithm performs an exhaustive search over the configured discrete orientation set rather than a continuous global optimization.

#### 17. Relative Azimuth Calculation

Radiation pattern samples describe gain relative to the antenna's orientation.

A target building's geographical azimuth must therefore be converted into an antenna-relative direction.

Let:

- $\theta_i$ represent the geographical azimuth of target building i.
- $\alpha$ represent the evaluated antenna orientation.

The relative angular direction is:

$$
\delta_i=\theta_i-\alpha
$$

Because angles are circular, the relative direction is normalized into a signed angular interval.

$$
-180\leq\delta_i<180
$$

An equivalent normalization expression is:

$$
\delta_i=
(((\theta_i-\alpha+180)\bmod360)+360)\bmod360-180
$$

For example:

| Antenna orientation | Building azimuth | Relative direction |
| ---: | ---: | ---: |
| 90° | 90° | 0° |
| 90° | 120° | 30° |
| 90° | 60° | -30° |
| 350° | 10° | 20° |
| 10° | 350° | -20° |

A relative direction of zero degrees represents a target aligned with the antenna's reference forward direction.

The relative direction determines which part of the horizontal radiation pattern must be evaluated.

#### 18. Binary Search for Radiation Pattern Evaluation

The radiation pattern samples are stored in ascending angular order.

A requested relative direction may not correspond exactly to one of the available sample angles.

For a requested relative angle $\delta$, the evaluator identifies neighboring sample angles satisfying:

$$
\theta_L\leq\delta\leq\theta_R
$$

Where:

- $\theta_L$ is the lower neighboring sample angle.
- $\theta_R$ is the upper neighboring sample angle.

Instead of scanning every radiation pattern sample, the evaluator uses binary search to identify the appropriate sample or interpolation interval.

```text
Sorted angular samples:

[-180, -179, ..., -1, 0, 1, ..., 178, 179]

Requested relative angle:

23.4°

Neighboring samples:

23° and 24°
```

Binary search repeatedly divides the remaining angular search interval into smaller portions.

The worst-case search complexity is:

$$
T_{binarySearch}(p)=O(\log p)
$$

For 360 radiation pattern samples:

$$
\log_2(360)\approx8.49
$$

This corresponds to approximately nine binary search iterations in the worst-case scale, rather than a linear scan of up to 360 samples.

Because directional gain evaluation occurs inside the antenna, orientation, and target-building loops, efficient sample lookup is important for the total computational workload.

#### 19. Circular Linear Interpolation

Target azimuth values are continuous numerical values, while radiation pattern samples are stored at discrete angular positions.

Consequently, exact sample matching is not always possible.

WispPlanner estimates the directional antenna gain between neighboring samples using linear interpolation.

Let:

- $\theta_L$ represent the lower sample angle.
- $\theta_R$ represent the upper sample angle.
- $G_L$ represent the gain at the lower sample angle.
- $G_R$ represent the gain at the upper sample angle.
- $\delta$ represent the requested relative direction.

The interpolation factor is:

$$
t=\frac{\delta-\theta_L}{\theta_R-\theta_L}
$$

The interpolated gain is:

$$
G(\delta)=G_L+t(G_R-G_L)
$$

For example:

| Parameter | Value |
| --- | ---: |
| Lower sample angle | 20° |
| Upper sample angle | 21° |
| Lower sample gain | 14 dBi |
| Upper sample gain | 12 dBi |
| Requested relative angle | 20.25° |

The interpolation factor is:

$$
t=\frac{20.25-20}{21-20}=0.25
$$

The estimated gain is:

$$
G(20.25)=14+0.25(12-14)
$$

$$
G(20.25)=13.5\;dBi
$$

The interpolation calculation itself requires constant time after the neighboring samples have been located.

$$
T_{interpolation}=O(1)
$$

The combined binary search and interpolation complexity is:

$$
T_{gainEvaluation}(p)=O(\log p)
$$

Linear interpolation provides an estimate between supplied pattern samples. It does not introduce additional measured radiation pattern information.

#### 20. Circular Boundary Handling

Radiation pattern interpolation must account for the circular relationship between the first and last angular samples.

For example, angles near -180° and +180° represent neighboring physical directions.

A conventional linear interpolation implementation could incorrectly treat these directions as widely separated.

Circular interpolation resolves this discontinuity by treating the angular domain as periodic:

$$
G(\theta)=G(\theta+360)
$$

For a pattern represented in the signed angular domain, the last and first samples can be connected by shifting the first sample angle by 360 degrees when necessary.

```text
Circular angular boundary:

... 177°, 178°, 179°, -180°, -179° ...

Equivalent unwrapped interval:

... 177°, 178°, 179°, 180°, 181° ...
```

The evaluator can then interpolate across the circular boundary using a continuous numerical interval.

This approach prevents discontinuities in gain lookup when a requested relative direction crosses the angular boundary.

#### 21. Directional Antenna Gain Evaluation

The directional transmitting antenna gain is obtained from the horizontal radiation pattern.

```csharp
double directionalGain =
    _patternEvaluator.EvaluateAzimuthValue(
        samples,
        azimuth,
        building.AzimuthDegrees);
```

The gain is a function of the antenna model, evaluated orientation, and target direction.

$$
G_{tx,i}=G_m(\delta_i)
$$

Where:

- m identifies the antenna pattern.
- $\delta_i$ is the target's antenna-relative azimuth.
- $G_{tx,i}$ is the interpolated directional transmitting gain.

An illustrative radiation pattern may contain:

| Relative direction | Directional gain |
| ---: | ---: |
| 0° | 17 dBi |
| 30° | 14 dBi |
| 60° | 8 dBi |
| 90° | 1 dBi |
| 180° | -5 dBi |

These values are illustrative and do not represent a specific measured antenna model.

The current implementation assumes that the evaluated horizontal pattern values represent absolute directional gain in dBi.

Therefore, the nominal antenna gain is not added again to the interpolated directional gain.

Doing so would incorrectly count the antenna gain twice under the absolute-gain interpretation.

The nominal gain and beamwidth are retained as antenna specification and result attributes.

Pattern datasets containing relative attenuation rather than absolute gain require appropriate conversion before they can be reliably used by this computational model.

#### 22. Optional Directional EIRP Filtering

Equivalent Isotropically Radiated Power describes transmitted power combined with antenna gain in a specified direction.

The implemented directional EIRP calculation is:

$$
EIRP_i=P_{tx}+G_{tx,i}
$$

Where:

- $P_{tx}$ is the configured transmission power in dBm.
- $G_{tx,i}$ is the directional antenna gain in dBi.
- $EIRP_i$ is the directional result in dBm.

When an optional maximum EIRP value is supplied, the algorithm applies:

$$
EIRP_i\leq EIRP_{max}
$$

The implemented condition is:

```csharp
if (maxEirpDbm.HasValue)
{
    double eirp =
        profile.TransmitPowerDbm +
        directionalGain;

    if (eirp > maxEirpDbm.Value)
    {
        continue;
    }
}
```

For example:

$$
P_{tx}=20\;dBm
$$

$$
G_{tx,i}=15\;dBi
$$

$$
EIRP_i=35\;dBm
$$

If the configured threshold is 30 dBm, the target evaluation is skipped.

The current implementation applies this condition individually to evaluated target directions.

It does not reduce transmission power automatically or reject the entire antenna configuration based on its maximum radiation pattern gain.

Consequently, this feature is a directional computational filter rather than a complete regulatory EIRP compliance validation system.

#### 23. Free-Space Path Loss

Radio signals experience propagation loss as they travel through space.

WispPlanner uses the Free-Space Path Loss model to estimate distance-dependent propagation loss.

The underlying physical relationship is:

$$
FSPL=20\log_{10}\left(\frac{4\pi d}{\lambda}\right)
$$

Where:

- d is the propagation distance in meters.
- $\lambda$ is the wavelength in meters.

Wavelength is related to frequency by:

$$
\lambda=\frac{c}{f}
$$

Where c is the speed of light.

The practical engineering formula used for frequency in MHz and distance in kilometers is:

$$
FSPL_{dB}
=
32.44+
20\log_{10}(f_{MHz})+
20\log_{10}(d_{km})
$$

The distance is converted from meters to kilometers:

$$
d_{km}=\frac{d_m}{1000}
$$

An equivalent C# calculation is:

```csharp
double distanceKm =
    distanceMeters / 1000.0;

double fspl =
    32.44 +
    20.0 * Math.Log10(frequencyMHz) +
    20.0 * Math.Log10(distanceKm);
```

For example, consider an operating frequency of 5,500 MHz and a link distance of one kilometer.

$$
FSPL=
32.44+
20\log_{10}(5500)+
20\log_{10}(1)
$$

$$
FSPL\approx107.25\;dB
$$

The propagation loss increases logarithmically with distance and operating frequency.

| Distance | Illustrative FSPL at 5,500 MHz |
| ---: | ---: |
| 100 m | 87.25 dB |
| 500 m | 101.23 dB |
| 1 km | 107.25 dB |
| 2 km | 113.27 dB |
| 3 km | 116.79 dB |
| 5 km | 121.23 dB |

These values are theoretical free-space calculations rather than measured propagation losses.

The FSPL model does not independently account for terrain obstruction, vegetation attenuation, diffraction, reflection, multipath propagation, or atmospheric effects.

#### 24. Radio Link Budget Model

The radio link budget combines transmission power, antenna gains, propagation loss, and configured additional losses.

The received signal power is calculated as:

$$
P_{rx}
=
P_{tx}
+
G_{tx}
+
G_{rx}
-
FSPL
-
L_{additional}
$$

Where:

| Parameter | Description | Unit |
| --- | --- | --- |
| $P_{tx}$ | Transmission power | dBm |
| $G_{tx}$ | Directional transmitting antenna gain | dBi |
| $G_{rx}$ | Configured receiving antenna gain | dBi |
| FSPL | Free-space path loss | dB |
| $L_{additional}$ | Configured additional link losses | dB |
| $P_{rx}$ | Estimated received signal power | dBm |

The calculation is performed by the `RadioLinkBudgetCalculator` component.

```mermaid
flowchart LR
    A["Transmit power"] --> E["Link budget"]
    B["Directional transmit gain"] --> E
    C["Receive antenna gain"] --> E
    D["Free-space path loss"] --> E
    F["Additional losses"] --> E
    E --> G["Estimated received power"]
```

The receiving antenna gain is supplied by the radio link profile.

The current optimization evaluates transmitting antenna models and their horizontal orientations. It does not independently optimize the receiving antenna model or its directional radiation pattern.

#### 25. Received Signal Power Calculation

Consider an illustrative RF link configuration.

| Parameter | Value |
| --- | ---: |
| Operating frequency | 5,500 MHz |
| Link distance | 1,000 m |
| Transmission power | 20 dBm |
| Directional transmitting gain | 16 dBi |
| Receiving antenna gain | 13 dBi |
| Additional losses | 2 dB |
| Free-space path loss | 107.25 dB |

The received signal power is:

$$
P_{rx}=20+16+13-107.25-2
$$

$$
P_{rx}=-60.25\;dBm
$$

If the antenna orientation changes and the directional transmitting gain decreases to 6 dBi, the estimated received power becomes:

$$
P_{rx}=20+6+13-107.25-2
$$

$$
P_{rx}=-70.25\;dBm
$$

The 10 dB reduction in directional antenna gain produces a corresponding 10 dB reduction in the estimated received signal power when all other parameters remain constant.

This illustrates why antenna orientation and radiation pattern characteristics are important in wireless network planning.

#### 26. Receiver Sensitivity and Link Margin

Receiver sensitivity represents the minimum received signal power required by the configured receiver model or operating profile.

Let the receiver sensitivity be:

$$
P_{sensitivity}
$$

The estimated link margin is:

$$
M_{link}=P_{rx}-P_{sensitivity}
$$

For example:

$$
P_{rx}=-60.25\;dBm
$$

$$
P_{sensitivity}=-75\;dBm
$$

The resulting link margin is:

$$
M_{link}=-60.25-(-75)
$$

$$
M_{link}=14.75\;dB
$$

A positive link margin indicates that the estimated received signal power exceeds the configured receiver sensitivity.

However, a positive margin alone is not sufficient to satisfy a larger configured fade margin requirement.

#### 27. Fade Margin and RF Link Viability

Fade margin represents the additional link margin required beyond receiver sensitivity.

Let the configured fade margin requirement be:

$$
M_{fade}
$$

The RF viability condition is:

$$
M_{link}\geq M_{fade}
$$

Equivalently:

$$
P_{rx}\geq P_{sensitivity}+M_{fade}
$$

For example, if:

$$
P_{sensitivity}=-75\;dBm
$$

and:

$$
M_{fade}=10\;dB
$$

then the required received signal power is:

$$
P_{required}=-75+10=-65\;dBm
$$

| Estimated received power | Link margin | RF viability |
| ---: | ---: | --- |
| -55 dBm | 20 dB | Viable |
| -60 dBm | 15 dB | Viable |
| -65 dBm | 10 dB | Viable |
| -70 dBm | 5 dB | Not viable |
| -80 dBm | -5 dB | Not viable |

The optimizer obtains the link evaluation result through:

```csharp
var link =
    _linkCalculator.Calculate(
        item.Distance3D,
        directionalGain,
        profile);

if (!link.IsLinkViable)
{
    continue;
}
```

Only links satisfying the configured viability requirements contribute to the reachable building count and associated signal statistics.

RF viability in this context means that the target satisfies the implemented link budget model. It does not establish physical connectivity or verified service availability.

#### 28. Multi-Antenna Discrete Exhaustive Search

The automatic antenna optimization algorithm evaluates every compatible antenna record across the configured azimuth search space.

For each antenna orientation, every target building is evaluated independently.

The computational search therefore contains three principal dimensions:

1. Compatible antenna records.
2. Evaluated azimuth orientations.
3. Target building records.

```text
Antenna A
├── Azimuth 0°
│   ├── Building 1
│   ├── Building 2
│   └── Building N
├── Azimuth 1°
│   ├── Building 1
│   ├── Building 2
│   └── Building N
└── Azimuth 359°

Antenna B
├── Azimuth 0°
├── Azimuth 1°
└── Azimuth 359°

...

Antenna M
```

The algorithmic structure is equivalent to:

```csharp
foreach (var antenna in antennas)
{
    // Validate compatibility.
    // Parse the radiation pattern once.

    for (int azimuth = 0;
         azimuth < 360;
         azimuth += azimuthStepDegrees)
    {
        foreach (var item in buildingDistances)
        {
            // Evaluate directional antenna gain.
            // Apply optional EIRP filtering.
            // Calculate the RF link budget.
            // Aggregate viable link statistics.
        }

        // Compare the current orientation
        // with the best evaluated orientation.
    }

    // Store the best result for this antenna.
}
```

The exhaustive search ensures that every compatible antenna and every orientation in the configured discrete search space is considered.

The implementation does not use genetic algorithms, random search, gradient descent, or machine learning.

The search is deterministic for the same ordered input data and configuration.

#### 29. Reachable Building Count Maximization

The primary optimization objective is to maximize the number of target buildings satisfying the RF link budget requirements.

Let:

- m identify an antenna record.
- $\alpha$ represent an evaluated antenna orientation.
- B represent the target building collection.

The viability indicator is:

$$
V(m,\alpha,b)=
\begin{cases}
1,&\text{if the target satisfies the configured RF conditions}\\
0,&\text{otherwise}
\end{cases}
$$

The reachable building count is:

$$
N_{reachable}(m,\alpha)
=
\sum_{b\in B}V(m,\alpha,b)
$$

For each compatible antenna, the primary orientation optimization objective is:

$$
\alpha_m^*
=
\underset{\alpha\in A_s}{\arg\max}
N_{reachable}(m,\alpha)
$$

The optional directional EIRP filter is included in the viability evaluation when configured.

This objective prioritizes the absolute number of RF-viable target building records rather than selecting an antenna solely according to its nominal gain or nominal beamwidth.

#### 30. Average Received Signal Power

For each evaluated orientation, the algorithm accumulates the estimated received signal power of viable target links.

```csharp
powerSum += link.ReceivedPowerDbm;
```

The average received power metric is:

$$
\overline{P}_{rx}
=
\frac{1}{N_{reachable}}
\sum_{i=1}^{N_{reachable}}P_{rx,i}
$$

For example, consider three viable links:

$$
P_{rx,1}=-55\;dBm
$$

$$
P_{rx,2}=-60\;dBm
$$

$$
P_{rx,3}=-65\;dBm
$$

The arithmetic mean is:

$$
\overline{P}_{rx}
=
\frac{-55-60-65}{3}
$$

$$
\overline{P}_{rx}=-60\;dBm
$$

The implemented statistic is an arithmetic average of logarithmic dBm values.

It is not the arithmetic average of physical power expressed in watts or milliwatts.

When no viable target links are available, the average received power result is null.

#### 31. Average Link Margin

The average link margin describes the average margin among target buildings classified as RF-viable.

The algorithm accumulates viable link margins:

```csharp
marginSum += link.LinkMarginDb;
```

The average link margin is:

$$
\overline{M}
=
\frac{1}{N_{reachable}}
\sum_{i=1}^{N_{reachable}}M_i
$$

For example:

| Viable target | Link margin |
| --- | ---: |
| Building A | 20 dB |
| Building B | 15 dB |
| Building C | 10 dB |

The average link margin is:

$$
\overline{M}=\frac{20+15+10}{3}
$$

$$
\overline{M}=15\;dB
$$

Average link margin is used as the secondary optimization objective when two evaluated antenna orientations produce the same reachable building count.

Nonviable targets do not contribute to the average.

#### 32. Minimum Link Margin

The minimum link margin represents the weakest estimated margin among the viable target links.

$$
M_{min}
=
\min_{i\in B_{viable}}M_i
$$

The algorithm initializes the minimum margin with positive infinity:

```csharp
double minimumMargin =
    double.PositiveInfinity;
```

For each viable target, the minimum is updated:

```csharp
minimumMargin = Math.Min(
    minimumMargin,
    link.LinkMarginDb);
```

For the illustrative link margins of 20 dB, 15 dB, and 10 dB:

$$
M_{min}=10\;dB
$$

The minimum link margin provides additional information about the weakest viable link.

It is returned as an analytical result but is not used as an additional ranking criterion in the current optimization algorithm.

When no viable links exist, the minimum link margin result is null.

#### 33. Lexicographic Azimuth Optimization

Different antenna orientations may produce the same reachable building count.

The optimization therefore uses two ordered objectives:

1. Maximize the reachable building count.
2. Maximize the average link margin when reachable counts are equal.

The complete optimization objective for an individual antenna is:

$$
\alpha_m^*
=
\underset{\alpha\in A_s}{\arg\max}
\left(
N_{reachable}(m,\alpha),
\overline{M}(m,\alpha)
\right)
$$

The comparison is lexicographic.

The reachable building count has absolute priority over the average link margin.

The implemented comparison is:

```csharp
bool isBetter =
    reachableCount > bestCount ||
    (
        reachableCount == bestCount &&
        averageMargin >
        currentBestAverageMargin
    );
```

Consider the following illustrative orientation results:

| Azimuth | Reachable buildings | Average link margin |
| ---: | ---: | ---: |
| 40° | 1,250 | 19.0 dB |
| 41° | 1,280 | 16.5 dB |
| 42° | 1,280 | 18.2 dB |
| 43° | 1,270 | 21.0 dB |

The selected orientation is 42°.

Although the 43° orientation provides a higher average link margin, it reaches fewer target buildings.

The 41° and 42° orientations have equal reachable building counts, so the higher average link margin determines the final result.

The optimization does not combine these objectives using arbitrary numerical weights.

#### 34. Deterministic Tie-Breaking and Empty Results

The antenna orientations are evaluated in ascending numerical order.

The best result is updated only when the current orientation strictly improves one of the ordered optimization objectives.

If two orientations produce identical reachable building counts and identical average link margins, the first encountered orientation is retained.

The initial best count is:

```csharp
int bestCount = -1;
```

For an orientation with no viable targets, the average margin used for internal comparison is:

```csharp
double averageMargin =
    reachableCount > 0
        ? marginSum / reachableCount
        : double.NegativeInfinity;
```

The negative infinity value is an internal comparison mechanism rather than a returned physical link margin.

When the best evaluated orientation has no viable targets:

- Reachable building count is zero.
- Coverage percentage is zero.
- Average received power is null.
- Average link margin is null.
- Minimum link margin is null.

If no antenna satisfies the compatibility requirements, the final antenna result collection is empty.

These conditions prevent undefined average calculations and avoid presenting nonexistent RF measurements as valid numerical results.

#### 35. RF Coverage Percentage

The RF coverage percentage is calculated using the number of target building records classified as viable.

$$
Coverage_{RF}
=
\frac{N_{reachable}}{N_{total}}\times100
$$

The denominator represents the total building count in the optimization context.

The implemented calculation is:

```csharp
double coverage =
    context.BuildingCount > 0
        ? 100.0 * bestCount /
          context.BuildingCount
        : 0;
```

For example:

$$
N_{total}=10000
$$

$$
N_{reachable}=6500
$$

$$
Coverage_{RF}=65\%
$$

This percentage is a model-based RF viability metric.

It does not represent measured geographical area coverage, verified customer coverage, actual subscriber count, or guaranteed wireless service availability.

#### 36. Antenna Model Ranking

After the optimal evaluated orientation has been identified for every compatible antenna record, the algorithm ranks the antenna results.

The ranking criteria are:

1. Reachable building count in descending order.
2. Average link margin in descending order.

The implemented ranking is:

```csharp
var ordered = results
    .OrderByDescending(
        x => x.ReachableBuildingCount)
    .ThenByDescending(
        x => x.AverageLinkMarginDb)
    .ToList();

var bestAntenna =
    ordered.FirstOrDefault();
```

An illustrative antenna ranking is:

| Rank | Antenna | Best azimuth | Reachable buildings | Average link margin |
| ---: | --- | ---: | ---: | ---: |
| 1 | Antenna A | 72° | 6,500 | 18.5 dB |
| 2 | Antenna B | 68° | 6,500 | 16.2 dB |
| 3 | Antenna C | 95° | 6,200 | 21.4 dB |
| 4 | Antenna D | 110° | 5,800 | 23.1 dB |

Antenna A is preferred because it reaches the maximum number of targets and provides the higher average margin among antennas with equal reachable counts.

The overall optimization objective can be expressed as:

$$
(m^*,\alpha^*)
=
\underset{
m\in M_{compatible},
\alpha\in A_s
}{\arg\max}
\left(
N_{reachable}(m,\alpha),
\overline{M}(m,\alpha)
\right)
$$

The optimum is relative to the available compatible antenna records, configured orientation search resolution, target dataset, and radio link profile.

It is not a universal optimum across all commercially available antenna models or all possible wireless network configurations.

#### 37. Shared In-Memory Computational Architecture

The antenna optimization module separates persistent data retrieval from computational evaluation.

The application retrieves the required POP information, target building records, and antenna datasets before performing the RF optimization search.

```mermaid
flowchart TD
    DB[("PostgreSQL / PostGIS")] --> A["POP and target building data"]
    LIB[("Antenna pattern library")] --> B["Antenna pattern records"]

    A --> C["Shared optimization context"]
    C --> D["Precomputed target distance array"]

    B --> E["Compatible antenna"]
    E --> F["Parsed and sorted radiation pattern"]

    D --> G["Azimuth search"]
    F --> G

    G --> H["Directional gain evaluation"]
    H --> I["RF link budget calculation"]
    I --> J["Running statistics"]
    J --> K["Best orientation per antenna"]
    K --> L["Ranked antenna results"]
```

The computational design uses:

- Shared target building collections.
- Precomputed distance arrays.
- Parsed radiation pattern collections.
- Numerical angular search.
- Running aggregation variables.
- A collection of best-per-antenna results.

The implementation does not create a complete antenna-by-orientation-by-building result matrix.

Individual link evaluations are aggregated into counters and numerical statistics.

Only the best evaluated orientation and associated summary metrics are retained for each compatible antenna.

This approach avoids retaining all intermediate link evaluations in memory.

#### 38. Running Statistics and Memory Optimization

For each evaluated antenna orientation, the algorithm initializes a small set of aggregation variables.

```csharp
int reachableCount = 0;

double powerSum = 0;

double marginSum = 0;

double minimumMargin =
    double.PositiveInfinity;
```

Each viable target updates the current statistics.

```csharp
reachableCount++;

powerSum +=
    link.ReceivedPowerDbm;

marginSum +=
    link.LinkMarginDb;

minimumMargin = Math.Min(
    minimumMargin,
    link.LinkMarginDb);
```

The aggregation process does not require storing a separate collection of all viable link margins or received power values.

Average values are calculated from the accumulated sums and reachable target count.

The running aggregation state requires constant auxiliary space:

$$
S_{aggregation}=O(1)
$$

This approach is particularly important when evaluating millions of antenna-orientation-target combinations.

For example, consider:

- 50 compatible antenna records.
- 360 evaluated orientations.
- 10,000 target buildings.

The total number of possible target evaluations is:

$$
50\times360\times10000
=
180000000
$$

Storing one eight-byte numerical value for every possible evaluation would require:

$$
180000000\times8
=
1440000000\;bytes
$$

This corresponds to approximately 1.34 GiB of raw numerical storage.

The implemented running aggregation approach avoids allocating such a complete result matrix.

This example represents a theoretical workload and memory comparison rather than a measured application memory benchmark.

#### 39. Computational Complexity Analysis

Let:

- a represent the total number of antenna records supplied to the algorithm.
- m represent the number of compatible antenna records.
- n represent the number of target buildings.
- k represent the number of evaluated azimuth orientations.
- p represent the number of radiation pattern samples per antenna.

The number of evaluated azimuth orientations is:

$$
k=\left\lceil\frac{360}{s}\right\rceil
$$

Where s is the configured azimuth step.

The number of potential directional gain evaluations is:

$$
N_{evaluations}=mkn
$$

Each directional gain evaluation requires binary search and interpolation.

$$
T_{gain}(p)=O(\log p)
$$

The radio link budget calculation performs a fixed number of numerical operations.

$$
T_{link}=O(1)
$$

The resulting search complexity is:

$$
T_{search}(m,k,n,p)
=
O(mkn\log p)
$$

The individual computational stages are summarized below.

| Computational operation | Time complexity | Auxiliary space complexity |
| --- | --- | --- |
| Antenna metadata filtering | O(a) | O(1) per record |
| Building distance precomputation | O(n) | O(n) |
| Pattern parsing and sorting | O(p log p) per compatible antenna | O(p) |
| Relative azimuth calculation | O(1) | O(1) |
| Binary search | O(log p) | O(1) |
| Linear interpolation | O(1) | O(1) |
| Directional EIRP filtering | O(1) | O(1) |
| Free-space path loss | O(1) | O(1) |
| RF link budget calculation | O(1) | O(1) |
| Running statistics update | O(1) | O(1) |
| Complete antenna orientation search | O(mkn log p) | O(1) search state |
| Final antenna result sorting | O(m log m) | O(m) |

Assuming bounded-size technical specification records, the overall computational time complexity is:

$$
T=
O(
n+a+mp\log p+
mkn\log p+
m\log m
)
$$

For the supported pattern size:

$$
p=360
$$

Since the pattern sample count is fixed, the logarithmic pattern lookup factor becomes a bounded constant.

The complexity can therefore be simplified to:

$$
T=O(n+a+mkn+m\log m)
$$

For the default fixed one-degree search resolution:

$$
k=360
$$

The dominant target evaluation term becomes:

$$
O(mn)
$$

The fixed angular and pattern sizes do not eliminate the practical cost of evaluating hundreds of orientations for every compatible antenna.

The auxiliary space complexity, excluding the input datasets, is:

$$
S=O(n+m+p)
$$

With a fixed pattern size:

$$
S=O(n+m)
$$

These complexity calculations exclude database query execution, initial input dataset storage, network communication, and frontend rendering.

#### 40. Theoretical Computational Workload

The total search workload depends directly on the number of compatible antenna records, target buildings, and evaluated orientations.

Consider an illustrative dataset containing 10,000 target buildings and 50 compatible antenna records.

| Azimuth step | Orientations per antenna | Potential target evaluations |
| ---: | ---: | ---: |
| 1° | 360 | 180,000,000 |
| 2° | 180 | 90,000,000 |
| 5° | 72 | 36,000,000 |
| 10° | 36 | 18,000,000 |
| 15° | 24 | 12,000,000 |
| 30° | 12 | 6,000,000 |

Increasing the azimuth step from one degree to five degrees reduces the number of evaluated orientations from 360 to 72.

The theoretical reduction in target evaluation count is:

$$
Reduction=
\left(1-\frac{72}{360}\right)\times100
$$

$$
Reduction=80\%
$$

This reduction concerns the number of potential target evaluations rather than measured total application execution time.

The actual runtime also depends on pattern parsing, memory access, numerical operations, optional EIRP filtering, hardware characteristics, and database preparation.

#### 41. Computational Optimization Techniques

The RF antenna optimization module incorporates several algorithmic and computational efficiency techniques.

| Technique | Application |
| --- | --- |
| Search space filtering | Exclusion of unsupported antenna patterns and incompatible frequency ranges. |
| Distance precomputation | Avoidance of repeated three-dimensional distance calculations. |
| Array-based representation | Indexed access to precomputed target data. |
| Pattern preprocessing | Parsing radiation pattern data once per compatible antenna. |
| Angular sorting | Preparation of radiation pattern samples for efficient lookup. |
| Binary search | Efficient identification of neighboring radiation pattern samples. |
| Circular linear interpolation | Continuous directional gain estimation across angular boundaries. |
| Discrete exhaustive search | Evaluation of all configured antenna orientations. |
| Early filtering | Skipping target evaluations exceeding the optional directional EIRP threshold. |
| Running aggregation | Calculation of summary metrics without storing all individual link results. |
| Lexicographic optimization | Ordered comparison of reachable target count and average margin. |
| Deterministic tie-breaking | Reproducible selection between equivalent evaluated orientations. |

The current implementation performs the antenna and azimuth search sequentially.

Unlike the automatic POP discovery module, it does not currently use `Parallel.For` or explicit CPU-based parallel processing.

The RF calculations contain independent evaluation workloads that could support future parallel execution strategies, but parallel RF optimization is not claimed as an implemented feature.

#### 42. Data Structures and Algorithmic Components

The automatic antenna optimization module uses several complementary computational structures.

| Component | Responsibility |
| --- | --- |
| `AutomaticAntennaOptimizer` | Antenna compatibility filtering, orientation search, statistics aggregation, and final ranking. |
| `AntennaPatternEvaluator` | Radiation pattern parsing and directional gain evaluation. |
| `AntennaPatternSample` | Numerical representation of angular radiation pattern samples. |
| `RadioLinkBudgetCalculator` | Propagation loss, received power, link margin, and viability calculations. |
| `PopOptimizationContextDto` | Shared POP and target-building optimization context. |
| `RadioLinkProfile` | Configured RF link budget parameters. |
| `AntennaPattern` | Persistent antenna specification and radiation pattern entity. |
| `AntennaOptimizationResultDto` | Best evaluated orientation and associated metrics for an antenna record. |
| `AutomaticAntennaOptimizationDto` | Complete ranked antenna optimization response. |

The separation of responsibilities allows radiation pattern evaluation, mathematical link budget calculations, and antenna search logic to remain modular.

#### 43. Software Architecture and API Integration

The RF antenna optimization functionality is integrated into WispPlanner's Clean Architecture-based application structure.

```mermaid
flowchart TD
    UI["Web application"] --> C["PopOptimizationController"]
    C --> S["PopOptimizationService"]

    S --> R["POP optimization repository"]
    R --> DB[("PostgreSQL / PostGIS")]

    S --> AL["Antenna library data access"]
    AL --> ADB[("antenna_library.patterns")]

    R --> CT["POP optimization context"]
    CT --> AO["AutomaticAntennaOptimizer"]
    AL --> AO

    AO --> PE["AntennaPatternEvaluator"]
    AO --> LB["RadioLinkBudgetCalculator"]

    PE --> AO
    LB --> AO

    AO --> RES["AutomaticAntennaOptimizationDto"]
    RES --> UI
```

The optimization controller handles the HTTP request and communicates with the application service.

The application service coordinates the required data retrieval and computational operations.

The automatic antenna optimizer receives the prepared context, compatible input antenna collection, and radio link profile.

The computational components perform the numerical calculations independently of direct database access.

The final results are returned through structured Data Transfer Objects.

#### 44. Antenna Optimization Result Model

For every evaluated compatible antenna record, the optimizer returns a result containing the best evaluated orientation and associated RF metrics.

| Result attribute | Description |
| --- | --- |
| `PatternSha256` | Antenna radiation pattern identifier. |
| `Manufacturer` | Antenna manufacturer. |
| `ModelName` | Antenna model name. |
| `Polarization` | Antenna polarization metadata. |
| `NominalGainDbi` | Nominal antenna gain. |
| `BeamwidthDegrees` | Nominal antenna beamwidth. |
| `BestAzimuthDegrees` | Optimal evaluated antenna orientation. |
| `ReachableBuildingCount` | Number of targets satisfying the configured RF conditions. |
| `CoveragePercentage` | Percentage of target buildings classified as viable. |
| `AverageReceivedPowerDbm` | Arithmetic mean received power in dBm among viable targets. |
| `AverageLinkMarginDb` | Average link margin among viable targets. |
| `MinimumLinkMarginDb` | Minimum link margin among viable targets. |

The complete optimization response includes:

- Selected POP candidate identifier.
- Total target building count.
- Search radius in meters.
- Operating frequency in MHz.
- Evaluated compatible antenna count.
- Ranked antenna optimization results.

The result collection allows different antenna models to be compared using a consistent target dataset and radio link configuration.

#### 45. Execution Diagnostics and Performance Instrumentation

The automatic antenna optimizer includes diagnostic instrumentation to support engineering inspection of the computational workflow.

The implementation uses `Stopwatch` to delimit the optimization operation.

```csharp
var stopwatch = Stopwatch.StartNew();

// Height validation.
// Distance precomputation.
// Antenna evaluation.
// Result ranking.

stopwatch.Stop();
```

The console diagnostic output includes information such as:

- Selected POP name.
- POP ground elevation.
- Measured structure height.
- Antenna mounting height.
- Total antenna height above ground.
- Absolute POP antenna elevation.
- Assumed subscriber antenna mounting height.
- Number of target buildings with DTM information.
- Number of target buildings evaluated using three-dimensional distances.
- Best evaluated antenna manufacturer and model.
- Nominal antenna gain.
- Nominal antenna beamwidth.
- Best evaluated azimuth.
- Reachable building count.
- RF coverage percentage.

The algorithm also checks whether the calculated POP antenna height differs from the corresponding height stored in the optimization context.

A diagnostic warning is generated when the difference exceeds the implemented numerical tolerance or when the context height is non-finite.

Another warning is generated when the POP absolute antenna elevation is unavailable and horizontal distances are used.

The current implementation starts and stops a stopwatch, but the elapsed duration is not included in the returned optimization DTO or explicitly reported by the shown diagnostic output.

Consequently, measured RF optimization execution times and speedup figures are not claimed without dedicated benchmark results.

#### 46. End-to-End Illustrative RF Evaluation

Consider an illustrative POP and target building configuration.

##### POP Installation Parameters

| Parameter | Value |
| --- | ---: |
| GEM-15 ground elevation | 300 m |
| Measured structure height | 25 m |
| Antenna mounting height | 5 m |
| Absolute POP antenna elevation | 330 m |

##### Target Building Parameters

| Parameter | Value |
| --- | ---: |
| Estimated rooftop elevation | 228 m |
| Subscriber antenna mounting height | 2 m |
| Absolute subscriber antenna elevation | 230 m |
| Horizontal geographical distance | 1,000 m |
| Geographical azimuth | 110° |

##### Antenna and Radio Link Parameters

| Parameter | Value |
| --- | ---: |
| Evaluated antenna orientation | 90° |
| Directional gain at relative angle | 16 dBi |
| Operating frequency | 5,500 MHz |
| Transmission power | 20 dBm |
| Receiving antenna gain | 13 dBi |
| Additional losses | 2 dB |
| Receiver sensitivity | -75 dBm |
| Required fade margin | 10 dB |

##### Step 1 — Absolute Antenna Elevations

$$
Z_{POP}=300+25+5=330\;m
$$

$$
Z_{subscriber}=228+2=230\;m
$$

##### Step 2 — Vertical Elevation Difference

$$
\Delta Z=230-330=-100\;m
$$

##### Step 3 — Three-Dimensional Distance

$$
d_{3D}=\sqrt{1000^2+100^2}
$$

$$
d_{3D}\approx1004.99\;m
$$

##### Step 4 — Relative Azimuth

$$
\delta=110-90=20^\circ
$$

##### Step 5 — Directional Antenna Gain

The radiation pattern evaluator returns the illustrative gain:

$$
G_{tx}(20^\circ)=16\;dBi
$$

##### Step 6 — Directional EIRP

$$
EIRP=20+16=36\;dBm
$$

For this illustrative calculation, no optional maximum EIRP threshold is configured.

##### Step 7 — Free-Space Path Loss

$$
FSPL=
32.44+
20\log_{10}(5500)+
20\log_{10}(1.00499)
$$

$$
FSPL\approx107.29\;dB
$$

##### Step 8 — Received Signal Power

$$
P_{rx}=20+16+13-107.29-2
$$

$$
P_{rx}\approx-60.29\;dBm
$$

##### Step 9 — Link Margin

$$
M_{link}=-60.29-(-75)
$$

$$
M_{link}=14.71\;dB
$$

##### Step 10 — RF Viability

$$
14.71\geq10
$$

The target satisfies the configured RF link budget requirement.

The reachable building counter is incremented, and the received power and link margin contribute to the current orientation statistics.

This calculation is repeated for the target collection across the evaluated antenna orientations and compatible antenna records.

All numerical values in this example are illustrative engineering inputs rather than measured WispPlanner field results.

#### 47. Scope and Engineering Limitations

The automatic RF antenna optimization module provides model-based antenna and orientation recommendations for subsequent wireless infrastructure evaluation.

Its results should not be interpreted as guaranteed operational wireless coverage.

Important engineering limitations include:

- The propagation model is based on free-space path loss.
- Terrain-dependent LOS obstruction is not independently evaluated within the antenna optimization loop.
- Results from the automatic POP discovery LOS module are not automatically enforced as RF link eligibility constraints.
- Fresnel-zone clearance is not evaluated.
- Diffraction, reflection, multipath propagation, vegetation attenuation, and detailed atmospheric effects are not explicitly modeled.
- Vertical radiation pattern gain is not used during the automatic horizontal orientation search.
- Electrical and mechanical antenna downtilt are not optimized.
- The radiation pattern values are assumed to represent absolute directional gain in dBi.
- Frequency compatibility filtering does not independently optimize the operating frequency.
- Transmission power is a configured input rather than an optimization variable.
- The optional EIRP filter is applied to individual target directions and does not establish complete regulatory compliance.
- Subscriber antenna mounting height is assumed to be two meters above the estimated rooftop elevation.
- Missing absolute elevations cause horizontal distance fallback.
- GEM-15 rooftop elevations are estimates rather than surveyed antenna installation coordinates.
- Receiver sensitivity and receiving antenna gain depend on the configured radio link profile.
- Interference, channel utilization, noise conditions, modulation-dependent throughput, and actual subscriber traffic are not independently optimized.
- The antenna search is limited to the supplied compatible antenna records.
- The orientation optimum is limited to the configured discrete angular search resolution.
- Building address records do not necessarily correspond to unique physical buildings, households, subscribers, or active customers.
- The algorithm evaluates individual transmitting antenna configurations rather than jointly optimizing a complete multi-sector antenna deployment.
- Physical field validation, regulatory assessment, and actual RF measurements remain necessary before infrastructure deployment.

By combining antenna radiation pattern datasets, frequency compatibility filtering, elevation-aware distance precomputation, binary search, circular linear interpolation, free-space propagation modeling, RF link budget calculations, discrete exhaustive search, running statistical aggregation, and lexicographic optimization, WispPlanner transforms antenna selection and horizontal orientation planning into a deterministic, mathematically defined computational engineering process.
## Optimizations

WispPlanner is designed to efficiently process large-scale geospatial datasets containing approximately **1.12 million building address records**.

The platform incorporates several computational and memory optimization techniques:

- STRtree spatial indexing.
- Row-major RasterGrid data structures.
- Constant-time raster cell access.
- Zero-copy raster views.
- Shared in-memory analysis contexts.
- Elevation and distance precomputation.
- CPU-based parallel Line-of-Sight calculations.
- Early termination strategies.
- Search space reduction.
- Binary search and circular linear interpolation.
- Sliding window and two-pointer algorithms.
- Rotational symmetry optimization.
- Running statistical aggregation.
- Database spatial indexing and query optimization.

#### LOS Performance Benchmark

The following benchmark was conducted using **100 POP candidates** in Yeniköy, Döşemealtı, Antalya, Türkiye.

| Metric | Value |
| --- | ---: |
| POP candidates | 100 |
| Shared building records | 29,461 |
| LOS evaluations | 1,739,250 |
| Raster samples evaluated | 193,756,819 |
| Sequential execution | 88.780 seconds |
| Target-level parallel execution | 55.255 seconds |
| POP-level parallel execution | 56.728 seconds |
| Parallelism degree | 4 |
| Maximum observed speedup | **1.61x** |
| Execution time reduction | **37.8%** |

The benchmark demonstrates the computational benefits of shared in-memory data structures and CPU-based parallel processing.

> **Note:** Execution times exclude the initial shared analysis context preparation.

#### Benchmark Hardware

| Component | Specification |
| --- | --- |
| Processor | Intel Core i7-7500U |
| Physical cores | 2 |
| Logical processors | 4 |
| Memory | 16 GB RAM |
| Storage | 1 TB SSD |
| GPU | NVIDIA GeForce 940MX |
| Operating system | Windows 10 |

The LOS computations are CPU-based and do not require GPU acceleration.
## Screenshots

### 1. Hierarchical Address Search

![Hierarchical Address Search](screenshots/adres-arama.png)

---

### 2. Neighborhood-Level Internet Performance Analysis

![Neighborhood Internet Performance Analysis](screenshots/mahalle-bazli-internet-performans-analizi.png)

![Internet Performance Analysis Details](screenshots/mahalle-bazli-internet-performans-analizi-2.png)

---

### 3. Automatic Optimal POP Site Discovery

#### District and Neighborhood Selection

![District and Neighborhood Selection](screenshots/pop-discovery-ilce-ve-mahalle-secimi-il.png)

#### POP Discovery Analysis Results

![POP Discovery Analysis Results](screenshots/analiz-sonucu-1.png)

![POP Discovery Spatial Visualization](screenshots/analiz-sonucu-2.png)

#### Line-of-Sight Analysis Results

![Line-of-Sight Analysis Results](screenshots/analiz-sonucu-los.png)

#### GDAL Viewshed Analysis Results

![GDAL Viewshed Analysis Results](screenshots/analiz-sonucu-gdal.png)

#### GEM-15 Elevation Data Analysis

![GEM-15 Elevation Data Analysis](screenshots/analiz-sonucu-gem15-verileri.png)

#### Computational System Statistics

![Computational System Statistics](screenshots/analiz-sonucu-sistem.png)

#### Comprehensive Analysis Report

![Comprehensive Analysis Report](screenshots/genel-analiz-raporu.png)

---

### 4. POP Candidate Management

#### POP Candidate Dashboard

![POP Candidate Dashboard](screenshots/aday-listesi-dashboard.png)

#### Detailed POP Candidate Information

![POP Candidate Details 1](screenshots/aday-listesi-pop-detay-1.png)

![POP Candidate Details 2](screenshots/aday-listesi-pop-detay-2.png)

![POP Candidate Details 3](screenshots/aday-listesi-pop-detay-3.png)

![POP Candidate Details 4](screenshots/aday-listesi-pop-detay-4.png)

![POP Candidate Details 5](screenshots/aday-listesi-pop-detay-5.png)

![POP Candidate Details 6](screenshots/aday-listesi-pop-detay-6.png)

#### POP Candidate Update and Management

![POP Candidate Update 1](screenshots/aday-listesi-guncelle1.png)

![POP Candidate Update 2](screenshots/aday-listesi-guncelle2.png)

---

### 5. Automatic Geometric Sector Optimization

#### Sector Configuration and Spatial Coverage

![Geometric Sector Optimization 1](screenshots/pop-site-analizi-sektor1.png)

![Geometric Sector Optimization 2](screenshots/pop-site-analizi-sektor2.png)

![Geometric Sector Optimization 3](screenshots/pop-site-analizi-sektor3.png)

---

### 6. Automatic RF Antenna Optimization

#### Radiation Pattern-Based Antenna Selection and Azimuth Optimization

![Automatic RF Antenna Optimization](screenshots/pop-site-analizi-anten.png)

---

### 7. Geospatial Data Management

#### Database Management Dashboard

![Geospatial Database Management Dashboard](screenshots/veri-yonetimi-1.png)

#### Database Tables and Spatial Metadata

![Database Tables and Spatial Metadata](screenshots/veri-yonetimi-2.png)

## Installation and Configuration

#### Prerequisites

Before installing and running WispPlanner, ensure that the following software and dependencies are available:

| Requirement | Purpose |
| --- | --- |
| .NET 8 SDK | Application development and execution |
| PostgreSQL | Relational database management |
| PostGIS | Geospatial data storage and spatial operations |
| PostGIS Raster | Raster data storage and processing |
| PL/Python | Python-based PostgreSQL functions |
| GDAL | Geospatial raster processing and viewshed analysis |
| NumPy | Numerical and array-based computations |
| Visual Studio Community | Development and debugging environment |
| Geospatial datasets | Administrative, building, terrain, and elevation data |

#### Database Configuration

Configure the PostgreSQL connection settings in the application's `appsettings.json` file according to your local database environment.

The PostgreSQL database must contain the following schemas:

- `public`
- `terrain`
- `antenna_library`

The database must also contain the required:

- Hierarchical administrative address datasets.
- Building address records and spatial geometries.
- GEM-15 DSM, DTM, and derived raster datasets.
- Precomputed building elevation attributes.
- Antenna radiation patterns and technical specifications.
- Internet performance datasets.
- Spatial database functions.
- Materialized views.
- Spatial and relational database indexes.

#### Build and Run

Navigate to the root directory of the WispPlanner solution.

#### 1. Restore Dependencies

Restore all required NuGet packages:

```bash
dotnet restore
```

#### 2. Build the Solution

Compile the application and its dependent projects:

```bash
dotnet build
```

#### 3. Run the Application

Start the ASP.NET Core application:

```bash
dotnet run --project src/WispPlanner.Api
```

#### 4. Access the Application

Open a web browser and navigate to the local URL displayed in the application console.

Alternatively, open the solution in Visual Studio Community, select `WispPlanner.Api` as the startup project, and press `F5` to build and launch the application.

> **Note:** The required database schemas, geospatial datasets, PostgreSQL extensions, and spatial functions must be configured before running the application. Building the solution alone does not initialize the complete geospatial database.
    
## License

Copyright © 2026 Arda Baran. All rights reserved.WispPlanner is independently designed and developed by Arda Baran.The source code is made publicly available for educational, research, and professional portfolio review purposes.No permission is granted to reproduce, modify, redistribute, sublicense, or commercially exploit this software, in wholeor in part, without the prior written permission of thecopyright holder, except as permitted by applicable law or GitHub's Terms of Service.Third-party libraries, geospatial datasets, and antenna radiation pattern datasets remain subject to their respective licenses and terms of use.

