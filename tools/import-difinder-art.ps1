[CmdletBinding()]
param(
    [switch]$SkipAnimations,
    [switch]$Force
)

$ErrorActionPreference = "Stop"
$projectRoot = (Get-Location).Path
if (-not (Test-Path (Join-Path $projectRoot "ProjectSettings/ProjectVersion.txt"))) {
    throw "Run this script from the DIFINDER Unity project root."
}

$targetRoot = Join-Path $projectRoot "Assets/Art/ThirdParty"
$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("DIFINDER-Art-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Force -Path $tempRoot | Out-Null
New-Item -ItemType Directory -Force -Path $targetRoot | Out-Null

$packs = @(
    @{ Name="Tower Defense Kit"; Folder="Kenney/TowerDefenseKit"; Url="https://kenney.nl/media/pages/assets/tower-defense-kit/a402493eaa-1726471567/kenney_tower-defense-kit.zip"; Sha256="70ba6c4bee1417d7ceb77ad0d1a2e562d07d352e2e4e6a60ebef7715c968caaf"; Source="https://kenney.nl/assets/tower-defense-kit" },
    @{ Name="Castle Kit"; Folder="Kenney/CastleKit"; Url="https://kenney.nl/media/pages/assets/castle-kit/a395102d20-1711543616/kenney_castle-kit.zip"; Sha256="921f3f73927bb23106cae34bc21d5ab4b033a9fc120475e96f714a406e3169df"; Source="https://kenney.nl/assets/castle-kit" },
    @{ Name="Nature Kit"; Folder="Kenney/NatureKit"; Url="https://kenney.nl/media/pages/assets/nature-kit/37ac38a37b-1677698939/kenney_nature-kit.zip"; Sha256="fa7974a0d342bfe63c38664ba9f8ec1a4aab8ea25f099bdc56870e33588c4d9d"; Source="https://kenney.nl/assets/nature-kit" },
    @{ Name="Medieval RTS"; Folder="Kenney/MedievalRTS"; Url="https://kenney.nl/media/pages/assets/medieval-rts/0863f2c62a-1677693589/kenney_medieval-rts.zip"; Sha256="f8217b5e8688dbb248736284678b8d4f31cfe43b399df4a7d0cf5f7c534764e8"; Source="https://kenney.nl/assets/medieval-rts" },
    @{ Name="Toon Characters"; Folder="Kenney/ToonCharacters"; Url="https://kenney.nl/media/pages/assets/toon-characters/4e8a6e4e53-1774770819/kenney_toon-characters.zip"; Sha256="d4c0eb31f9d9af074315af251a53e8c74925dec84fbd53703c91c9ed4a4cace9"; Source="https://kenney.nl/assets/toon-characters" },
    @{ Name="Fantasy Town Kit"; Folder="Kenney/FantasyTownKit"; Url="https://kenney.nl/media/pages/assets/fantasy-town-kit/efe948d309-1754222374/kenney_fantasy-town-kit_2.0.zip"; Sha256="1a7530c09f4d2fa2cdee259876f089334f8b1f27fa86a0c4f54ef86cdd8676ef"; Source="https://kenney.nl/assets/fantasy-town-kit" }
)

if (-not $SkipAnimations) {
    $packs += @{
        Name="KinemIQ 35 Humanoid Animations (Quaternius motion)";
        Folder="Animations/KinemIQ_CC0";
        Url="https://github.com/Kinemiq/free-game-animations/releases/download/v1.0/KinemIQ_Free_Animations_CC0_FBX.zip";
        Sha256="4ecea37e2117a762c8d2be10c7e0f06d9c7c9005af0f9caa64c8ce5d424efb0e";
        Source="https://github.com/Kinemiq/free-game-animations"
    }
}

function Expand-VerifiedArchive {
    param(
        [Parameter(Mandatory=$true)][string]$Archive,
        [Parameter(Mandatory=$true)][string]$Destination,
        [Parameter(Mandatory=$true)][string]$PackName
    )

    New-Item -ItemType Directory -Force -Path $Destination | Out-Null
    $extracted = $false
    $tarCommand = Get-Command tar.exe -ErrorAction SilentlyContinue

    # Windows hosted runners include bsdtar. Prefer it for long paths and
    # Unicode archive entries; fall back to PowerShell's ZIP implementation.
    if ($null -ne $tarCommand) {
        & $tarCommand.Source -xf $Archive -C $Destination
        if ($LASTEXITCODE -eq 0) {
            $extracted = $true
        } else {
            Write-Warning "tar.exe could not extract $PackName (exit $LASTEXITCODE); retrying with Expand-Archive."
            Get-ChildItem -LiteralPath $Destination -Force -ErrorAction SilentlyContinue |
                Remove-Item -Recurse -Force -ErrorAction Stop
        }
    }

    if (-not $extracted) {
        try {
            # Expand-Archive has failed on some Windows runner ZIP variants.
            # Python's stdlib zipfile supports ZIP64, Deflate64-compatible
            # handling through the runtime's bundled zlib and reports bad ZIPs.
            $python = Get-Command python -ErrorAction Stop
            & $python.Source -c "import sys,zipfile; z=zipfile.ZipFile(sys.argv[1]); bad=z.testzip(); raise SystemExit('Corrupt ZIP member: '+str(bad) if bad else 0) ; z.extractall(sys.argv[2])" $Archive $Destination
            if ($LASTEXITCODE -ne 0) {
                throw "Python zipfile validation/extraction returned exit code $LASTEXITCODE."
            }
            $extracted = $true
        } catch {
            $pythonError = $_.Exception.Message
            try {
                Expand-Archive -LiteralPath $Archive -DestinationPath $Destination -Force -ErrorAction Stop
                $extracted = $true
            } catch {
                throw "Extraction failed for $PackName using tar.exe, Python zipfile, and Expand-Archive. Archive: $Archive. Python: $pythonError. PowerShell: $($_.Exception.Message)"
            }
        }
    }

    $files = @(Get-ChildItem -LiteralPath $Destination -Recurse -File -ErrorAction Stop)
    if ($files.Count -eq 0) {
        throw "Extraction produced no files for $PackName. The verified ZIP may have an unexpected layout."
    }
    Write-Host "Extracted $($files.Count) files from $PackName."
}

$report = @(
    "# DIFINDER third-party art import report",
    "",
    "Imported by tools/import-difinder-art.ps1 on $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss K').",
    "All Kenney packs are CC0 1.0. KinemIQ animation archive is CC0 1.0 and credits Quaternius Universal Animation Library motion.",
    "",
    "| Pack | Source | License | SHA-256 |",
    "|---|---|---|---|"
)

try {
    foreach ($pack in $packs) {
        $archive = Join-Path $tempRoot (([guid]::NewGuid().ToString("N")) + ".zip")
        Write-Host "Downloading $($pack.Name) ..."
        Invoke-WebRequest -Uri $pack.Url -OutFile $archive -UseBasicParsing
        $actual = (Get-FileHash -Path $archive -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($actual -ne $pack.Sha256) {
            throw "SHA-256 mismatch for $($pack.Name). Expected $($pack.Sha256), received $actual. Archive was not imported."
        }

        $destination = Join-Path $targetRoot $pack.Folder
        if ((Test-Path $destination) -and $Force) {
            Remove-Item -Recurse -Force $destination
        }
        Expand-VerifiedArchive -Archive $archive -Destination $destination -PackName $pack.Name
        $report += "| $($pack.Name) | [$($pack.Source)]($($pack.Source)) | CC0 1.0 | $actual |"
        Write-Host "Verified and extracted $($pack.Name) -> Assets/Art/ThirdParty/$($pack.Folder)"
    }

    $report += @(
        "",
        "## Integration boundary",
        "",
        "These are source assets, not yet gameplay-connected prefabs. Inspect scale, pivots, materials, colliders, LODs and animation rigs in Unity before replacing existing prefab references. Do not delete the generated fallback prefabs until each replacement passes Play Mode.",
        "",
        "## Attribution",
        "",
        "- Kenney: https://kenney.nl — CC0 1.0 Universal.",
        "- KinemIQ: https://github.com/Kinemiq/free-game-animations — CC0 1.0; animation motion credited to Quaternius Universal Animation Library."
    )
    $reportPath = Join-Path $projectRoot "THIRD_PARTY_ASSET_IMPORT_REPORT.md"
    Set-Content -Path $reportPath -Value $report -Encoding UTF8
    Write-Host "Import complete. Open Unity and allow AssetDatabase to finish importing. Report: $reportPath"
}
finally {
    if (Test-Path $tempRoot) { Remove-Item -Recurse -Force $tempRoot }
}
