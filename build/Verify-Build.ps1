param(
    [ValidateSet('Debug', 'Release')]
    [string[]] $Configuration = @('Debug', 'Release'),
    [ValidateSet('x86', 'x64', 'Any CPU', 'Mixed Platforms')]
    [string[]] $Platform = @('x86', 'x64', 'Any CPU', 'Mixed Platforms'),
    [switch] $Startup
)

$ErrorActionPreference = 'Stop'
$repository = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
$msbuild = Join-Path $framework 'MSBuild.exe'
$compiler = Join-Path $framework 'csc.exe'
$references = Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.0\Profile\Client'
if (-not (Test-Path -LiteralPath $msbuild) -or -not (Test-Path -LiteralPath $references)) {
    throw 'Install the .NET Framework 4 build tools and reference assemblies before validation.'
}

# Keep every run for diagnosis. Never clean or overwrite the user's existing outputs.
$runRoot = Join-Path ([IO.Path]::GetTempPath()) ('MAXForge-build-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $runRoot | Out-Null
Write-Host ('Validation artifacts: ' + $runRoot)
Write-Host ('MSBuild: ' + (Get-Item -LiteralPath $msbuild).VersionInfo.FileVersion)
Write-Host ('C# compiler: ' + (Get-Item -LiteralPath $compiler).VersionInfo.FileVersion)
Write-Host 'Language option: omitted for VS 2010 compatibility; the installed compiler uses its default.'

foreach ($config in $Configuration) {
    foreach ($target in $Platform) {
        $stage = Join-Path $runRoot ($config + '-' + $target.Replace(' ', ''))
        New-Item -ItemType Directory -Path $stage | Out-Null
        Copy-Item -LiteralPath (Join-Path $repository 'MAXForge.sln') -Destination $stage
        Copy-Item -LiteralPath (Join-Path $repository 'packages') -Destination $stage -Recurse
        foreach ($project in @('MAXForge', 'MAXForge.Core', 'MAXForge.Compiler')) {
            $sourceRoot = Join-Path $repository $project
            foreach ($file in Get-ChildItem -LiteralPath $sourceRoot -Recurse | Where-Object { -not $_.PSIsContainer }) {
                $relative = $file.FullName.Substring($sourceRoot.Length + 1)
                if ($relative -match '(^|\\)(bin|obj|\.git)(\\|$)' -or $relative -match '\.(user|suo)$') { continue }
                $destination = Join-Path (Join-Path $stage $project) $relative
                $directory = Split-Path -Parent $destination
                if (-not (Test-Path -LiteralPath $directory)) { New-Item -ItemType Directory -Path $directory | Out-Null }
                Copy-Item -LiteralPath $file.FullName -Destination $destination
            }
        }
        $log = Join-Path $stage 'build.log'
        & $msbuild (Join-Path $stage 'MAXForge.sln') /t:Build "/p:Configuration=$config" "/p:Platform=$target" /nologo /verbosity:minimal /fileLogger "/fileLoggerParameters:LogFile=$log;Verbosity=normal"
        if ($LASTEXITCODE -ne 0) { throw "Build failed: $config / $target. See $log" }

        $architecture = 'x64'
        $output = Join-Path $stage ('MAXForge\bin\x64\' + $config)
        if ($target -eq 'x86') {
            $architecture = 'x86'
            $output = Join-Path $stage ('MAXForge\bin\' + $config)
        }
        foreach ($name in @('MAXForge.exe', 'MAXForge.Core.dll', 'MAXForge.Compiler.dll')) {
            if (-not (Test-Path -LiteralPath (Join-Path $output $name))) { throw "Missing build output: $name" }
        }
        $testExe = Join-Path $output 'BuildSmokeTests.exe'
        $arguments = @('/nologo', '/noconfig', '/nostdlib+', '/target:exe', "/platform:$architecture", "/out:$testExe")
        foreach ($name in @('mscorlib.dll', 'System.dll', 'System.Core.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll')) {
            $arguments += '/reference:' + (Join-Path $references $name)
        }
        foreach ($name in @('MAXForge.exe', 'MAXForge.Core.dll', 'MAXForge.Compiler.dll')) {
            $arguments += '/reference:' + (Join-Path $output $name)
        }
        $arguments += Join-Path $repository 'tests\BuildSmokeTests.cs'
        $arguments += Join-Path $repository 'tests\ApiRegistryTests.cs'
        $arguments += Join-Path $repository 'tests\ApiBrowserTests.cs'
        & $compiler $arguments
        if ($LASTEXITCODE -ne 0) { throw 'Smoke test compilation failed.' }
        $startOptions = @{
            FilePath = $testExe
            PassThru = $true
            WindowStyle = 'Hidden'
            RedirectStandardOutput = (Join-Path $stage 'tests.log')
            RedirectStandardError = (Join-Path $stage 'tests-errors.log')
        }
        if ($Startup) { $startOptions.ArgumentList = '--startup' }
        $process = Start-Process @startOptions
        $processHandle = $process.Handle # Retain the handle so Windows PowerShell can retrieve ExitCode.
        if (-not $process.WaitForExit(30000)) {
            $process.Kill()
            throw "Smoke tests timed out: $config / $target"
        }
        $process.WaitForExit()
        Get-Content -LiteralPath (Join-Path $stage 'tests.log')
        if ($process.ExitCode -ne 0) {
            Get-Content -LiteralPath (Join-Path $stage 'tests-errors.log')
            throw "Smoke tests failed: $config / $target"
        }
        $editorExe = Join-Path $output 'CodeEditorTests.exe'
        $editorArguments = @('/nologo', '/noconfig', '/nostdlib+', '/target:exe', "/platform:$architecture", "/out:$editorExe")
        foreach ($name in @('mscorlib.dll', 'System.dll', 'System.Core.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll', 'System.Xml.dll')) {
            $editorArguments += '/reference:' + (Join-Path $references $name)
        }
        foreach ($name in @('MAXForge.exe', 'MAXForge.Core.dll', 'ScintillaNET.dll')) {
            $editorArguments += '/reference:' + (Join-Path $output $name)
        }
        $editorArguments += Join-Path $repository 'tests\CodeEditorTests.cs'
        & $compiler $editorArguments
        if ($LASTEXITCODE -ne 0) { throw 'Editor test compilation failed.' }
        $editorProcess = Start-Process -FilePath $editorExe -PassThru -WindowStyle Hidden -RedirectStandardOutput (Join-Path $stage 'editor-tests.log') -RedirectStandardError (Join-Path $stage 'editor-errors.log')
        $editorProcessHandle = $editorProcess.Handle
        if (-not $editorProcess.WaitForExit(60000)) { $editorProcess.Kill(); throw "Editor tests timed out: $config / $target" }
        $editorProcess.WaitForExit()
        Get-Content -LiteralPath (Join-Path $stage 'editor-tests.log')
        if ($editorProcess.ExitCode -ne 0) { Get-Content -LiteralPath (Join-Path $stage 'editor-errors.log'); throw 'Editor tests failed.' }
        $featureExe = Join-Path $output 'NWMaxFeatureTests.exe'
        $featureArguments = @('/nologo', '/noconfig', '/nostdlib+', '/target:exe', "/platform:$architecture", "/out:$featureExe")
        foreach ($name in @('mscorlib.dll', 'System.dll', 'System.Core.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll', 'System.Xml.dll')) {
            $featureArguments += '/reference:' + (Join-Path $references $name)
        }
        foreach ($name in @('MAXForge.exe', 'MAXForge.Core.dll', 'MAXForge.Compiler.dll', 'ScintillaNET.dll')) {
            $featureArguments += '/reference:' + (Join-Path $output $name)
        }
        $featureArguments += Join-Path $repository 'tests\NWMaxFeatureTests.cs'
        & $compiler $featureArguments
        if ($LASTEXITCODE -ne 0) { throw 'NWMax feature test compilation failed.' }
        $featureProcess = Start-Process -FilePath $featureExe -PassThru -WindowStyle Hidden -RedirectStandardOutput (Join-Path $stage 'feature-tests.log') -RedirectStandardError (Join-Path $stage 'feature-errors.log')
        $featureProcessHandle = $featureProcess.Handle
        if (-not $featureProcess.WaitForExit(60000)) { $featureProcess.Kill(); throw 'NWMax feature tests timed out.' }
        $featureProcess.WaitForExit()
        Get-Content -LiteralPath (Join-Path $stage 'feature-tests.log')
        if ($featureProcess.ExitCode -ne 0) { Get-Content -LiteralPath (Join-Path $stage 'feature-errors.log'); throw 'NWMax feature tests failed.' }
        $eventExe = Join-Path $output 'EventHandlerTests.exe'
        $eventArguments = @('/nologo', '/noconfig', '/nostdlib+', '/target:exe', "/platform:$architecture", "/out:$eventExe")
        foreach ($name in @('mscorlib.dll', 'System.dll', 'System.Core.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll')) {
            $eventArguments += '/reference:' + (Join-Path $references $name)
        }
        foreach ($name in @('MAXForge.exe', 'MAXForge.Core.dll', 'MAXForge.Compiler.dll')) {
            $eventArguments += '/reference:' + (Join-Path $output $name)
        }
        $eventArguments += Join-Path $repository 'tests\EventHandlerTests.cs'
        & $compiler $eventArguments
        if ($LASTEXITCODE -ne 0) { throw 'Event handler test compilation failed.' }
        $eventProcess = Start-Process -FilePath $eventExe -PassThru -WindowStyle Hidden -RedirectStandardOutput (Join-Path $stage 'event-tests.log') -RedirectStandardError (Join-Path $stage 'event-errors.log')
        $eventProcessHandle = $eventProcess.Handle
        if (-not $eventProcess.WaitForExit(60000)) { $eventProcess.Kill(); throw 'Event handler tests timed out.' }
        $eventProcess.WaitForExit()
        Get-Content -LiteralPath (Join-Path $stage 'event-tests.log')
        if ($eventProcess.ExitCode -ne 0) { Get-Content -LiteralPath (Join-Path $stage 'event-errors.log'); throw 'Event handler tests failed.' }
        $assetExe = Join-Path $output 'AssetPreviewTests.exe'
        $assetArguments = @('/nologo', '/noconfig', '/nostdlib+', '/target:exe', "/platform:$architecture", "/out:$assetExe")
        foreach ($name in @('mscorlib.dll', 'System.dll', 'System.Core.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll')) {
            $assetArguments += '/reference:' + (Join-Path $references $name)
        }
        foreach ($name in @('MAXForge.exe', 'MAXForge.Core.dll', 'MAXForge.Compiler.dll')) {
            $assetArguments += '/reference:' + (Join-Path $output $name)
        }
        $assetArguments += Join-Path $repository 'tests\AssetPreviewTests.cs'
        & $compiler $assetArguments
        if ($LASTEXITCODE -ne 0) { throw 'Asset preview test compilation failed.' }
        & $assetExe
        if ($LASTEXITCODE -ne 0) { throw 'Asset preview tests failed.' }
        Write-Host "PASS: $config / $target"
    }
}
Write-Host ('Validation completed. Logs: ' + $runRoot)
