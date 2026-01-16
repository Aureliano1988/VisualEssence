# Visual Essence

**Visual Essence** is a Windows desktop application for visualizing and analyzing reservoir simulation models. It provides advanced tools for working with hydrodynamic models (ГДМ) commonly used in oil and gas reservoir engineering.

## Overview

Visual Essence is designed to help reservoir engineers visualize, analyze, and modify 3D grid-based reservoir simulation models. The application supports reading and processing ECLIPSE simulation files and provides interactive 3D visualization with OpenGL rendering.

## Features

### Data Import & Visualization
- **ECLIPSE File Support**: Reads and processes standard ECLIPSE simulation files:
  - `.EGRID` - Grid geometry data
  - `.INIT` - Initial property data
  - `.UNRST` - Restart files with dynamic properties
  - `.SMSPEC` / `.UNSMRY` - Summary data
- **3D Visualization**: Interactive OpenGL-based rendering of reservoir models
- **Multiple Views**: 
  - Map view (K-layer visualization)
  - I-direction cross-sections
  - J-direction cross-sections
  - Synchronized navigation between views

### Analysis Tools
- **Grid Operations**:
  - Grid filtering and manipulation
  - Property interpolation
  - Kriging interpolation for spatial data
  - Grid import/export functionality
- **Well Analysis**:
  - Well trajectory visualization
  - Well connection display
  - Production/injection data plotting
  - Well filtering and search
  - Well event tracking
- **Streamline Analysis**:
  - Streamline visualization
  - Flow path analysis
  - Time-of-flight (TOF) calculations
- **BullEye Diagrams**: Radial visualization of well-centric data
- **Sector Analysis**: Extract and analyze specific reservoir sectors

### Editing & Modification
- **Interactive Editing**: Brush tool for manual grid property modification
- **Cutoff Operations**: Apply value thresholds to properties
- **Smoothing & Noise**: Data smoothing and noise addition tools
- **Fill & Erase**: Region-based property manipulation
- **Adaptation**: Model calibration and parameter adjustment
- **Restore/Reduce**: Data restoration and reduction operations

### Data Export
- **Grid Export**: Export modified grids to ECLIPSE format
- **Sector Export**: Extract sub-models for detailed analysis
- **Excel Integration**: Export data to Excel for further analysis
- **Chart Export**: Generate plots and histograms

### Visualization Features
- **Color Palettes**: Multiple built-in color schemes (HSV, BTR, inverted options)
- **Histogram Plotting**: Statistical distribution visualization
- **Chart Generation**: Time-series plots using ZedGraph
- **Custom Filtering**: Create and apply custom data filters
- **Statistics**: Real-time statistics for displayed properties

## Technology Stack

- **Language**: C# (.NET Framework 4.5)
- **Graphics**: OpenTK (OpenGL wrapper for .NET)
- **Charting**: ZedGraph library
- **UI Framework**: Windows Forms
- **Network**: BytesRoad.NetSuit for FTP operations
- **Office Integration**: Microsoft Office Interop (Excel)

## System Requirements

- **OS**: Windows 7 or later
- **Framework**: .NET Framework 4.5 or higher
- **Graphics**: OpenGL-compatible graphics card
- **Memory**: Minimum 4GB RAM (8GB+ recommended for large models)
- **Display**: Minimum 1280x720 resolution

## Installation

### Pre-built Installer
1. Download the latest release from the `published/` directory
2. Run `setup.exe`
3. Follow the installation wizard

### Build from Source
1. Open `Essence_graphics.csproj` in Visual Studio 2012 or later
2. Restore NuGet packages (if applicable)
3. Build the solution (Release configuration recommended)
4. Executable will be generated in `bin/Release/`

## Project Structure

```
Visual Essence/
├── Essence_graphics/          # Main application source
│   ├── Windows/              # UI Forms and dialogs
│   ├── StorageClass/         # Core data structures
│   ├── Instruments/          # Analysis and editing tools
│   ├── Adds/                 # Custom controls and utilities
│   ├── Resources/            # Images, icons, palettes
│   └── Properties/           # Assembly info and settings
├── BytesRoad.NetSuit_2_0/    # Network library
├── published/                # Installation files
├── Nigthly/                  # Version history
└── setup.exe                 # Installer
```

## Key Components

### Core Classes
- **`CStorage`**: Central data management class
- **`CGridInfo`**: Grid geometry and coordinate handling
- **`CWell`**: Well data and connections
- **`CVizualization`**: Rendering and display logic
- **`CInstruments`**: Tool implementations
- **`CCell`**: Cell-level property access

### Main Windows
- **`Main_Form`**: Primary application window with 3D views
- **`LoadFiles`**: File loading dialog
- **`GridImport/Export`**: Grid I/O operations
- **`Interpolate`**: Interpolation settings
- **`Sector`**: Sector extraction
- **`DataChartScreen`**: Chart and plotting window

## Usage

1. **Load Data**: File → Load Files → Select ECLIPSE case files
2. **Navigate**: Use mouse to pan/zoom in 3D views
3. **Select Properties**: Choose properties from the tree view
4. **Apply Tools**: Use toolbar buttons or menu items for analysis
5. **Export Results**: File → Export or use sector exporter

## Version History

See `Nigthly/` directory for detailed version notes.

- **v2.0.0.0** (2019): Current stable release
- **v1.0.0.3**: Fixed grid export issues
- **v1.0.0.2**: Initial release

## Developer Information

- **Product Name**: Visual Essence
- **Assembly Title**: Visual Essence
- **Description**: Программа для работы с ГДМ (Hydrodynamic Model Software)
- **Company**: ЗН-Восток / СИАМ-Инжиниринг
- **Copyright**: Copyright © 2019
- **Build Date**: 09.08.2018

## Dependencies

### Required Libraries
- **OpenTK** (v1.1.0.0): OpenGL bindings
- **ZedGraph**: Chart and graph plotting
- **BytesRoad.Net.Ftp**: FTP client functionality
- **BytesRoad.Net.Sockets**: Network socket operations

All dependencies are included in the `dlls/` directory.

## License

This project includes third-party components:
- **BytesRoad.NetSuit**: Licensed under GNU GPL
- See `BytesRoad.NetSuit_2_0/license-GPL.txt` for details

## Notes

- The application is optimized for Russian language users (ru culture)
- Large models may require significant memory
- Ensure graphics drivers are up-to-date for optimal OpenGL performance
- Auto-save functionality available for long editing sessions

## Support

For issues, questions, or contributions, please refer to the project repository or contact the development team.

---

**Visual Essence** - Professional reservoir simulation visualization and analysis tool
