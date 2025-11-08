# ECommerceG03Solution

This folder contains a multi-project .NET net8.0 solution skeleton resembling the Visual Studio solution shown in your screenshot.

Projects:
- ECommerceG03.Core
- ECommerceG03.Persistence
- ECommerceG03.Services
- ECommerceG03.Presentation
- ECommerceG03.Web

To open in Visual Studio:
1. Open `ECommerceG03Solution.sln` in Visual Studio 2022/2023.
2. Restore NuGet packages and build.
3. Run `ECommerceG03.Web` as the startup project.

Or using dotnet CLI:
- `dotnet restore`
- `dotnet build`
- `dotnet run --project ECommerceG03.Web`

Note: If your environment doesn't support .NET net8.0, change TargetFramework in the .csproj files accordingly.
