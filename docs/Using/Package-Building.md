# Package Building

ElectronNET.Core integrates with Visual Studio's publishing system to create distributable Electron packages using electron-builder. The process leverages .NET's build system while automatically generating the necessary Electron configuration files.

## 🎯 Publishing Overview

The publishing process differs slightly between ASP.NET and console applications:

- **ASP.NET Apps** - Use folder publishing with SelfContained=true
- **Console Apps** - Use folder publishing with SelfContained=false


## 🚀 Publishing Process

### Step 1: Create Publish Profiles

Add publish profiles to `Properties/PublishProfiles/`:

#### ASP.NET Application Profile (Windows)

**win-x64.pubxml:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <Configuration>Release</Configuration>
    <Platform>Any CPU</Platform>
    <DeleteExistingFiles>true</DeleteExistingFiles>
    <PublishProvider>FileSystem</PublishProvider>
    <WebPublishMethod>FileSystem</WebPublishMethod>
    <_TargetId>Folder</_TargetId>
    <TargetFramework>net10.0</TargetFramework>
    <RuntimeIdentifier>win-x64</RuntimeIdentifier>
    <PublishUrl>publish\$(Configuration)\$(TargetFramework)\$(RuntimeIdentifier)\</PublishUrl>
    <ProjectGuid>48eff821-2f4d-60cc-aa44-be0f1d6e5f35</ProjectGuid>
    <SelfContained>true</SelfContained>
  </PropertyGroup>
</Project>
```

#### ASP.NET Application Profile (Linux)

**linux-x64.pubxml:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <Configuration>Release</Configuration>
    <Platform>Any CPU</Platform>
    <DeleteExistingFiles>true</DeleteExistingFiles>
    <PublishProvider>FileSystem</PublishProvider>
    <WebPublishMethod>FileSystem</WebPublishMethod>
    <_TargetId>Folder</_TargetId>
    <TargetFramework>net10.0</TargetFramework>
    <RuntimeIdentifier>linux-x64</RuntimeIdentifier>
    <PublishUrl>publish\$(Configuration)\$(TargetFramework)\$(RuntimeIdentifier)\</PublishUrl>
    <ProjectGuid>48eff821-2f4d-60cc-aa44-be0f1d6e5f35</ProjectGuid>
    <SelfContained>true</SelfContained>
  </PropertyGroup>
</Project>
```

#### ASP.NET Application Profile (macOS Apple Silicon ARM64)

**osx-arm64.pubxml:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <Configuration>Release</Configuration>
    <Platform>Any CPU</Platform>
    <DeleteExistingFiles>true</DeleteExistingFiles>
    <PublishProvider>FileSystem</PublishProvider>
    <WebPublishMethod>FileSystem</WebPublishMethod>
    <_TargetId>Folder</_TargetId>
    <TargetFramework>net10.0</TargetFramework>
    <RuntimeIdentifier>osx-arm64</RuntimeIdentifier>
    <PublishUrl>publish\$(Configuration)\$(TargetFramework)\$(RuntimeIdentifier)\</PublishUrl>
    <ProjectGuid>48eff821-2f4d-60cc-aa44-be0f1d6e5f35</ProjectGuid>
    <SelfContained>true</SelfContained>
  </PropertyGroup>
</Project>
```

#### ASP.NET Application Profile (macOS Intel x64)

**osx-x64.pubxml:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <Configuration>Release</Configuration>
    <Platform>Any CPU</Platform>
    <DeleteExistingFiles>true</DeleteExistingFiles>
    <PublishProvider>FileSystem</PublishProvider>
    <WebPublishMethod>FileSystem</WebPublishMethod>
    <_TargetId>Folder</_TargetId>
    <TargetFramework>net10.0</TargetFramework>
    <RuntimeIdentifier>osx-x64</RuntimeIdentifier>
    <PublishUrl>publish\$(Configuration)\$(TargetFramework)\$(RuntimeIdentifier)\</PublishUrl>
    <ProjectGuid>48eff821-2f4d-60cc-aa44-be0f1d6e5f35</ProjectGuid>
    <SelfContained>true</SelfContained>
  </PropertyGroup>
</Project>
```

#### Console Application Profile (Windows)

**win-x64.pubxml:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <Configuration>Release</Configuration>
    <Platform>Any CPU</Platform>
    <PublishProtocol>FileSystem</PublishProtocol>
    <TargetFramework>net10.0</TargetFramework>
    <RuntimeIdentifier>win-x64</RuntimeIdentifier>
    <PublishDir>publish\$(Configuration)\$(TargetFramework)\$(RuntimeIdentifier)\</PublishDir>
    <SelfContained>false</SelfContained>
    <PublishSingleFile>false</PublishSingleFile>
    <PublishReadyToRun>false</PublishReadyToRun>
  </PropertyGroup>
</Project>
```

#### Console Application Profile (Linux)

**linux-x64.pubxml:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <Configuration>Release</Configuration>
    <Platform>Any CPU</Platform>
    <PublishProtocol>FileSystem</PublishProtocol>
    <TargetFramework>net10.0</TargetFramework>
    <RuntimeIdentifier>linux-x64</RuntimeIdentifier>
    <PublishDir>publish\$(Configuration)\$(TargetFramework)\$(RuntimeIdentifier)\</PublishDir>
    <SelfContained>false</SelfContained>
    <PublishSingleFile>false</PublishSingleFile>
  </PropertyGroup>
</Project>
```

#### Console Application Profile (macOS Apple Silicon ARM64)

**osx-arm64.pubxml:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <Configuration>Release</Configuration>
    <Platform>Any CPU</Platform>
    <PublishProtocol>FileSystem</PublishProtocol>
    <TargetFramework>net10.0</TargetFramework>
    <RuntimeIdentifier>osx-arm64</RuntimeIdentifier>
    <PublishDir>publish\$(Configuration)\$(TargetFramework)\$(RuntimeIdentifier)\</PublishDir>
    <SelfContained>false</SelfContained>
    <PublishSingleFile>false</PublishSingleFile>
  </PropertyGroup>
</Project>
```

#### Console Application Profile (macOS Intel x64)

**osx-x64.pubxml:**

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <Configuration>Release</Configuration>
    <Platform>Any CPU</Platform>
    <PublishProtocol>FileSystem</PublishProtocol>
    <TargetFramework>net10.0</TargetFramework>
    <RuntimeIdentifier>osx-x64</RuntimeIdentifier>
    <PublishDir>publish\$(Configuration)\$(TargetFramework)\$(RuntimeIdentifier)\</PublishDir>
    <SelfContained>false</SelfContained>
    <PublishSingleFile>false</PublishSingleFile>
  </PropertyGroup>
</Project>
```

### Step 2: Configure Electron Builder

ElectronNET.Core automatically adds a default `electron-builder.json` file under `Properties\electron-builder.json`.  
Please see here for details of the available configuration options: https://www.electron.build/.


### Step 3: Publish from Visual Studio

1. **Right-click your project** in Solution Explorer
2. **Select "Publish"**
4. **Select your publish profile** (Windows/Linux)
5. **Click "Publish"**

The publish process will:
- Build your .NET application
- Copy all files as needed
- Install npm dependencies
- Run electron-builder

> [!NOTE]  
> When running publish for a Linux configuration on Windows, Electron.NET will automatically use WSL for the platform-specific steps.

**After publishing**, the final results will be in 

`publish\Release\netx.0\xxx-xxx\`

The .NET app and the Electron host are staged in the `obj` directory while packaging, so the publish directory only contains the output of electron-builder.

> [!NOTE]
> `PublishUrl` / `PublishDir` must be placed *after* `RuntimeIdentifier` in the publish profile. Otherwise `$(RuntimeIdentifier)` is still empty and all targets share the same directory.


## 📦 Package Size and Build Time

The defaults avoid redundant files, but some choices depend on your app:

| Setting | Where | Effect |
| --- | --- | --- |
| `"electronLanguages": [ "en-US" ]` | `electron-builder.json` | Only ships the listed Chromium locales. This also affects texts provided by Chromium, e.g. in form validation messages. |
| `<SatelliteResourceLanguages>en</SatelliteResourceLanguages>` | `.csproj` | Only ships the listed languages of referenced .NET libraries. |
| `<SelfContained>false</SelfContained>` | publish profile | Leaves out the .NET runtime, which then has to be installed on the target machine. |
| `"compression"` | `electron-builder.json` | `normal` is the default. `maximum` takes several times longer for a barely smaller package, `store` is the fastest and useful for test builds. |
| `"target"` | `electron-builder.json` | Each target creates another package. On Windows, `nsis` (an installer) is the default and recommended. `portable` creates a single executable without installation, but extracts the whole app on *every* start, which makes it slow to launch. |

Don't set `arch` for a target in `electron-builder.json`. Electron.NET passes the architecture of the `RuntimeIdentifier`; a different `arch` in the file creates a second package.

The `*-unpacked` (Windows, Linux) or `mac*` directory next to the packages is the unpacked app, which electron-builder creates the packages from. It does not need to be distributed.


## MacOS

> [!NOTE]
> macOS builds can't be created on Windows machines because they require symlinks that aren't supported on Windows (per [this Electron issue](https://github.com/electron-userland/electron-packager/issues/71)). macOS builds can be produced on either Linux or macOS machines.


## Custom Packaging Pipelines

The default layout is Electron-First: electron-builder produces the Electron package and the .NET app is placed in `resources/bin`. If you assemble the package yourself and put the .NET executable at the package root with Electron in a subdirectory, set `ElectronRootDir` so the .NET app can locate the Electron binary at runtime.

For pipelines that provide the npm dependencies themselves, `ElectronSkipExecCommands` suppresses all `npm`/`npx` invocations, and `ElectronIntermediatePublishDir` redirects the intermediate publish output.

See [Configuration](Configuration.md#custom-packaging-layout) for details.


## 🚀 Next Steps

- **[Startup Methods](Startup-Methods.md)** - Understanding different launch modes for packaged apps
- **[Debugging](Debugging.md)** - Debug packaged applications
- **[Migration Guide](../Core/Migration-Guide.md)** - Update existing projects for new publishing

## 💡 Benefits

✅ **Native VS Integration** - Use familiar publish workflows  
✅ **Cross-Platform Building** - Build Linux packages from Windows  
✅ **Automatic Configuration** - No manual electron-builder setup  
✅ **Multiple Package Types** - NSIS, AppImage, DMG, etc.  
✅ **CI/CD Ready** - Easy integration with build pipelines  
