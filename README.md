# Seedrcc-cs

Seedrcc is a client library for interacting with the Seedr service. This repository contains a C# implementation.

Repository status
- Language: C# (primary).
- Supported: .NET 8.0+ for the C# projects.

Repository layout
- `src/Seedrcc/` — C# client library source.
- `src/Seedrcc.Integration/` — Minimal integration/sample project demonstrating usage.


Prerequisites
- .NET 8.0 SDK or later for building and running the C# projects.


Quick C# build and run

1. Build the library:

```bash
dotnet build src/Seedrcc/Seedrcc.csproj -c Release
```

2. Run the integration sample:

```bash
dotnet run --project src/Seedrcc.Integration/Seedrcc.Integration.csproj
```

Using the C# library in your project

- Add a project reference to `src/Seedrcc/Seedrcc.csproj` or publish a NuGet package and reference it from your project.

Example (project reference):

```xml
<ItemGroup>
	<ProjectReference Include="..\Seedrcc\Seedrcc.csproj" />
</ItemGroup>
```

### Disclaimer
This repository is a quick work-in-progress for another project. It was ported from the original python implementation [seedrcc](https://github.com/hemantapkh/seedrcc.git) using AI tools. Bugs and issues are expected.


### Acknowledgements
- Original Python implementation: [seedrcc](https://github.com/hemantapkh/seedrcc.git)