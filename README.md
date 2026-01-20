# .NET 10 Mapping Solutions Comparison

This project compares three popular .NET object mapping libraries:
- **AutoMapper** (v13.0.1)
- **Mapster** (v7.4.0)
- **Facet** (v5.4.1)

## Overview

The application demonstrates how each library handles object-to-object mapping with:
- Simple property mapping
- Complex property transformations (e.g., combining FirstName + LastName → FullName)
- Calculated properties (e.g., Age from BirthDate)
- Nested object mapping (Address → AddressDto)
- Collection mapping (List<string> phone numbers)

## Getting Started

### Prerequisites
- .NET 10 SDK

### Running the Application

```bash
cd MappingCompare
dotnet run
```

This will execute basic mapping demonstrations for all three libraries.

### Running Performance Benchmarks

To run detailed performance benchmarks using BenchmarkDotNet:

```bash
cd MappingCompare
dotnet run --configuration Release -- --benchmark
```

## Mapping Approaches

### AutoMapper
- Configuration-based approach
- Explicit mapping configuration using `MapperConfiguration`
- Custom transformations with `ForMember` and `MapFrom`
- Runtime configuration validation

### Mapster
- Convention-based with optional configuration
- Fast, compile-time code generation
- Simple API using `.Adapt<TDestination>()`
- Minimal configuration required

### Facet
- Source generator approach (compile-time)
- Constructor-based manual mapping for this demo
- Zero runtime overhead
- Full control over mapping logic

## Project Structure

```
MappingCompare/
├── Models/
│   ├── Person.cs          # Source domain model
│   └── PersonDto.cs       # Target DTO model
├── Benchmarks/
│   └── MappingBenchmarks.cs  # Performance benchmarks
└── Program.cs            # Main application entry point
```

## Comparison Summary

| Feature | AutoMapper | Mapster | Facet |
|---------|-----------|---------|-------|
| Configuration | Explicit | Minimal | Constructor-based |
| Performance | Good | Excellent | Excellent |
| Learning Curve | Moderate | Low | Low |
| Flexibility | High | High | Highest |
| Compile-time Safety | Partial | Yes | Yes |

## License

This project is for educational and comparison purposes.