# AAF SDK C# Implementation

This directory contains a C# implementation of the Advanced Authoring Format (AAF) SDK, converted from the original C++ codebase.

## Overview

The AAF SDK C# implementation provides a modern, cross-platform API for working with AAF files. This is a native C# implementation, not a wrapper around the existing C++ libraries.

### Current Status

This is an initial implementation that provides:

- **Core Interfaces**: Basic AAF file, header, and mob operations
- **Type System**: AAF data types converted to C# equivalents
- **Factory Pattern**: Easy object creation following AAF conventions
- **Exception Handling**: Proper C# exception patterns with AAF result codes
- **Unit Tests**: Comprehensive test coverage for implemented features

### Architecture

The C# implementation follows these design principles:

- **Interfaces First**: All AAF objects are defined as interfaces (IAAFFile, IAAFHeader, etc.)
- **Factory Pattern**: Objects are created through AAFFactory static methods
- **Resource Management**: Proper IDisposable implementation for file resources
- **Result Codes**: AAF result codes are preserved for compatibility
- **Modern C#**: Uses latest C# features (nullable reference types, pattern matching, etc.)

## Projects

### AAF.Core
The main library containing:
- `AAFTypes.cs` - Basic AAF data types and enumerations
- `AAFResult.cs` - Result codes and exception types
- `AAFFactory.cs` - Factory methods for creating AAF objects
- `Interfaces/` - All AAF interface definitions
- `Implementation/` - Basic implementations of core interfaces

### AAF.Examples
Console application demonstrating:
- Creating new AAF files
- Reading existing AAF files
- Working with mobs and headers
- SDK version information

### AAF.Tests
Unit tests covering:
- File operations
- Mob management
- Header operations
- Data type functionality

## Building

```bash
cd src/dotnet
dotnet build
```

## Running Examples

```bash
cd src/dotnet
dotnet run --project AAF.Examples
```

## Running Tests

```bash
cd src/dotnet
dotnet test
```

## Usage Example

```csharp
using AAF.Core;

// Create a new AAF file
var result = AAFFactory.OpenNewModify("example.aaf", AAFFileKind.Aaf4KBinary, out var file);
if (result != AAFResult.Success)
    throw new AAFException(result);

using (file)
{
    // Get the header
    file.GetHeader(out var header);
    
    // Create a mob
    AAFFactory.CreateMob(out var mob);
    mob.SetName("My Mob");
    
    // Add mob to file
    header.AddMob(mob);
    
    // Save file
    file.Save();
}
```

## Implementation Notes

### What's Implemented

- Basic file I/O operations (create, open, save)
- Mob creation and management
- Header operations (add/lookup mobs)
- Core data types (MobID, Rational, ProductVersion)
- Factory methods for object creation
- Comprehensive unit tests

### What's Not Yet Implemented

- **File Format Parsing**: Currently creates placeholder files, not actual AAF binary format
- **Essence Data**: No support for audio/video essence handling
- **Advanced Objects**: Only basic Mob support, no SourceMobs, CompositionMobs, etc.
- **Metadata**: Limited metadata support
- **Plugins**: No plugin architecture yet
- **Performance**: Not optimized for large files

### Next Steps

1. **File Format**: Implement actual AAF binary file format reading/writing
2. **Essence Support**: Add essence data handling
3. **Extended Objects**: Implement full AAF object model
4. **Metadata Dictionary**: Complete metadata support
5. **Performance**: Optimize for production use
6. **Documentation**: Generate API documentation

## Compatibility

This implementation aims to provide the same logical API as the C++ version while using C# conventions:

- **Interfaces**: C++ COM interfaces become C# interfaces
- **Result Codes**: HRESULT codes become AAFResult enum
- **Memory Management**: Manual COM reference counting becomes IDisposable
- **Strings**: Fixed-length C strings become C# strings
- **Arrays**: C arrays with length parameters become C# collections

## License

This C# implementation follows the same license as the original AAF SDK. See the LEGAL directory in the repository root for details.