using System.Diagnostics;

namespace ElectronNET.IntegrationTests.Tests;

/// <summary>
/// Tests for the publish targets.
/// Covers GitHub issue #979: the publish output must not contain duplicates, neither files
/// of a previous publish nor staged files next to the final packages.
/// </summary>
public class ElectronPublishTargetsTests
{
    private const string PublishUrl = "output/packages/";

    private static readonly string BuildDir = FindBuildDir();

    [Fact]
    public async Task PreviousPublishOutput_ShouldNotBecomeContent()
    {
        await RunInTempProjectAsync(async tempDir =>
        {
            await WriteFileAsync(tempDir, "appsettings.json");
            await WriteFileAsync(tempDir, "publish/Release/net10.0/win-x64/win-unpacked/resources/bin/previous1.json");
            await WriteFileAsync(tempDir, PublishUrl + "win-unpacked/resources/bin/previous2.json");

            var output = await RunTargetAsync(tempDir, "DumpContent", $"-p:PublishUrl={PublishUrl}");

            output.Should().Contain("appsettings.json", "regular content must still be picked up");
            output.Should().NotContain("previous1.json", "the conventional publish folder must be excluded");
            output.Should().NotContain("previous2.json", "the PublishUrl must be excluded");
        });
    }

    [Fact]
    public async Task WebPublish_ShouldStageInIntermediateDirectory()
    {
        await RunInTempProjectAsync(async tempDir =>
        {
            const string stagingDir = "obj/Release/net10.0/publish/";
            await WriteFileAsync(tempDir, stagingDir + "bin/stale.dll");
            await WriteFileAsync(tempDir, stagingDir + "app/stale.js");
            await WriteFileAsync(tempDir, stagingDir + "node_modules/tool.js");

            var output = await RunTargetAsync(tempDir, "DumpPublishDirs");

            output.Should().Contain($"STAGING=[{stagingDir}bin/]");
            output.Should().Contain("OUTPUT=[bin/Release/net10.0/publish/]", "the packages belong into the publish directory");

            File.Exists(Path.Combine(tempDir, stagingDir, "bin/stale.dll")).Should().BeFalse("leftovers would be packaged");
            File.Exists(Path.Combine(tempDir, stagingDir, "app/stale.js")).Should().BeFalse("leftovers would be packaged");
            File.Exists(Path.Combine(tempDir, stagingDir, "node_modules/tool.js")).Should().BeTrue("electron-builder should be reused");
        });
    }

    [Fact]
    public async Task WebPublish_WithOutputOption_ShouldWriteToThatDirectory()
    {
        await RunInTempProjectAsync(async tempDir =>
        {
            // This is what 'dotnet publish -o custom' passes to MSBuild
            var output = await RunTargetAsync(tempDir, "DumpPublishDirs", "-p:PublishDir=custom -p:_CommandLineDefinedOutputPath=true");

            output.Should().Contain("STAGING=[obj/Release/net10.0/publish/bin/]");
            output.Should().Contain("OUTPUT=[custom]");
        });
    }

    [Theory]
    [InlineData("Microsoft.NET.Sdk.Web")]
    [InlineData("Microsoft.NET.Sdk")]
    public async Task Publish_WithOutputOption_ShouldStageApplicationBinaries(string sdk)
    {
        await RunInTempProjectAsync(async tempDir =>
        {
            await File.WriteAllTextAsync(Path.Combine(tempDir, "Program.cs"), "System.Console.WriteLine();");

            // '-o' makes PublishDir a global property, which must not prevent the targets from redirecting it.
            // The npm/npx commands are skipped, so the explicit staging directory is left as electron-builder would see it.
            await RunDotNetAsync(tempDir, "publish TestApp.csproj -c Release -o custom -p:ElectronSkipExecCommands=true -p:ElectronIntermediatePublishDir=obj/staging/");

            File.Exists(Path.Combine(tempDir, "obj/staging/bin/TestApp.dll")).Should().BeTrue("electron-builder packages 'bin/**/*'");
            File.Exists(Path.Combine(tempDir, "obj/staging/app/main.js")).Should().BeTrue("electron-builder creates the asar from 'app'");
            Directory.EnumerateFiles(tempDir, "TestApp.dll", SearchOption.AllDirectories)
                .Should().NotContain(file => file.StartsWith(Path.Combine(tempDir, "custom")), "only the packages belong there");
        }, sdk);
    }

    [Fact]
    public async Task WebPublish_WithoutExecCommands_ShouldStageInPublishDirectory()
    {
        await RunInTempProjectAsync(async tempDir =>
        {
            await WriteFileAsync(tempDir, "custom/bin/existing.txt");

            var output = await RunTargetAsync(tempDir, "DumpPublishDirs", "-p:ElectronSkipExecCommands=true -p:PublishDir=custom");

            output.Should().Contain("STAGING=[custom/bin/]", "the staged files are the result in this case");
            File.Exists(Path.Combine(tempDir, "custom/bin/existing.txt")).Should().BeTrue("a user's directory must not be cleared");
        });
    }

    [Fact]
    public async Task DefaultElectronBuilderJson_ShouldNotPinArchitecture()
    {
        var json = await File.ReadAllTextAsync(Path.Combine(BuildDir, "electron-builder.json"));

        json.Should().NotContain("\"arch\"", "an arch differing from the RuntimeIdentifier creates a second package");
    }

    private static async Task RunInTempProjectAsync(Func<string, Task> test, string sdk = "Microsoft.NET.Sdk.Web")
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"electron-net-publish-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(tempDir, "Properties"));

        try
        {
            await File.WriteAllTextAsync(
                Path.Combine(tempDir, "TestApp.csproj"),
                $$"""
                <Project Sdk="{{sdk}}">
                  <PropertyGroup>
                    <TargetFramework>net10.0</TargetFramework>
                    <OutputType>Exe</OutputType>
                  </PropertyGroup>
                  <Import Project="{{BuildDir}}/ElectronNET.Core.props" />
                  <Import Project="{{BuildDir}}/ElectronNET.Core.targets" />
                  <Target Name="DumpContent">
                    <Message Importance="High" Text="CONTENT=[@(Content)]" />
                  </Target>
                  <Target Name="DumpPublishDirs" DependsOnTargets="BeforePublishElectronApp">
                    <Message Importance="High" Text="STAGING=[$(PublishDir)]" />
                    <Message Importance="High" Text="OUTPUT=[$(PublishUrl)]" />
                  </Target>
                </Project>
                """);

            await test(tempDir);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    private static async Task WriteFileAsync(string tempDir, string relativePath)
    {
        var path = Path.Combine(tempDir, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, "{}");
    }

    private static Task<string> RunTargetAsync(string tempDir, string target, string arguments = "")
        => RunDotNetAsync(tempDir, $"msbuild TestApp.csproj --nologo -v:minimal -t:{target} -p:Configuration=Release {arguments}");

    private static async Task<string> RunDotNetAsync(string tempDir, string arguments)
    {
        var psi = new ProcessStartInfo("dotnet", arguments)
        {
            WorkingDirectory = tempDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };

        using var process = Process.Start(psi)!;
        var stdOut = process.StandardOutput.ReadToEndAsync();
        var stdErr = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        var output = await stdOut + await stdErr;

        process.ExitCode.Should().Be(0, $"the command must succeed. Full output:\n{output}");

        return output.Replace('\\', '/');
    }

    private static string FindBuildDir()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "src", "ElectronNET", "build");
            if (File.Exists(Path.Combine(candidate, "ElectronNET.Core.props")))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException($"Could not locate 'src/ElectronNET/build' by walking up from '{AppContext.BaseDirectory}'.");
    }
}
