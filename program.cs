<Project Sdk="Microsoft.NET.Sdk.WindowsDesktop">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="PeNet" Version="2.3.0" />
    <PackageReference Include="Vestris.ResourceLib" Version="1.5.0" />
    <PackageReference Include="dnlib" Version="4.0.0" />
  </ItemGroup>
</Project>
