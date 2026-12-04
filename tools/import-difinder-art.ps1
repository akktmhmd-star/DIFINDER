[CmdletBinding()]
param([switch]$Force)

$ErrorActionPreference = "Stop"
$projectRoot = (Get-Location).Path
if (-not (Test-Path (Join-Path $projectRoot "ProjectSettings/ProjectVersion.txt"))) {
    throw "Run this script from the DIFINDER Unity project root."
}

# Immutable upstream revision: the manifest and every GLB are read from this exact commit.
$sourceRepo = "Touhid-HZ/shooter-asset-library"
$sourceCommit = "1009454e3be1490de7e25a14191a3f3248b06a6d"
$manifestUrl = "https://raw.githubusercontent.com/$sourceRepo/$sourceCommit/assets/manifest.json"
$rawRoot = "https://raw.githubusercontent.com/$sourceRepo/$sourceCommit/"
$targetRoot = Join-Path $projectRoot "Assets/Art/ThirdParty/TouhidKenneyQuaternius"
$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("DIFINDER-GLB-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Force -Path $tempRoot | Out-Null
New-Item -ItemType Directory -Force -Path $targetRoot | Out-Null

$selectedAssets = @(
    @{ Name="k-blocky-characters-character-a"; Path="assets/characters/k-blocky-characters-character-a.glb"; Category="characters"; Pack="Kenney blocky-characters" },
    @{ Name="k-blocky-characters-character-b"; Path="assets/characters/k-blocky-characters-character-b.glb"; Category="characters"; Pack="Kenney blocky-characters" },
    @{ Name="k-blocky-characters-character-c"; Path="assets/characters/k-blocky-characters-character-c.glb"; Category="characters"; Pack="Kenney blocky-characters" },
    @{ Name="k-blocky-characters-character-d"; Path="assets/characters/k-blocky-characters-character-d.glb"; Category="characters"; Pack="Kenney blocky-characters" },
    @{ Name="k-blocky-characters-character-e"; Path="assets/characters/k-blocky-characters-character-e.glb"; Category="characters"; Pack="Kenney blocky-characters" },
    @{ Name="k-blocky-characters-character-f"; Path="assets/characters/k-blocky-characters-character-f.glb"; Category="characters"; Pack="Kenney blocky-characters" },
    @{ Name="k-blocky-characters-character-g"; Path="assets/characters/k-blocky-characters-character-g.glb"; Category="characters"; Pack="Kenney blocky-characters" },
    @{ Name="k-blocky-characters-character-h"; Path="assets/characters/k-blocky-characters-character-h.glb"; Category="characters"; Pack="Kenney blocky-characters" },
    @{ Name="q-monsters-bat"; Path="assets/enemies/q-monsters-bat.glb"; Category="enemies"; Pack="Quaternius lowpoly-animated-monsters" },
    @{ Name="q-monsters-dragon"; Path="assets/enemies/q-monsters-dragon.glb"; Category="enemies"; Pack="Quaternius lowpoly-animated-monsters" },
    @{ Name="q-monsters-skeleton"; Path="assets/enemies/q-monsters-skeleton.glb"; Category="enemies"; Pack="Quaternius lowpoly-animated-monsters" },
    @{ Name="q-monsters-slime"; Path="assets/enemies/q-monsters-slime.glb"; Category="enemies"; Pack="Quaternius lowpoly-animated-monsters" },
    @{ Name="q-toonshooter-b-alien.glb"; Path="assets/enemies/q-toonshooter-b-alien.glb"; Category="enemies"; Pack="Quaternius Toon Shooter Game Kit" },
    @{ Name="k-weapon-machinegun"; Path="assets/weapons/k-weapon-machinegun.glb"; Category="weapons"; Pack="Kenney weapon" },
    @{ Name="k-weapon-rocketlauncher"; Path="assets/weapons/k-weapon-rocketlauncher.glb"; Category="weapons"; Pack="Kenney weapon" },
    @{ Name="k-weapon-rocketlaunchermodern"; Path="assets/weapons/k-weapon-rocketlaunchermodern.glb"; Category="weapons"; Pack="Kenney weapon" },
    @{ Name="k-weapon-shotgun"; Path="assets/weapons/k-weapon-shotgun.glb"; Category="weapons"; Pack="Kenney weapon" },
    @{ Name="k-building-barricade-doorway-a"; Path="assets/buildings/k-building-barricade-doorway-a.glb"; Category="buildings"; Pack="Kenney building" },
    @{ Name="k-building-barricade-window-a"; Path="assets/buildings/k-building-barricade-window-a.glb"; Category="buildings"; Pack="Kenney building" },
    @{ Name="k-building-column"; Path="assets/buildings/k-building-column.glb"; Category="buildings"; Pack="Kenney building" },
    @{ Name="k-building-floor"; Path="assets/buildings/k-building-floor.glb"; Category="buildings"; Pack="Kenney building" },
    @{ Name="k-building-wall"; Path="assets/buildings/k-building-wall.glb"; Category="buildings"; Pack="Kenney building" },
    @{ Name="k-building-wall-corner"; Path="assets/buildings/k-building-wall-corner.glb"; Category="buildings"; Pack="Kenney building" },
    @{ Name="k-building-wall-doorway-round"; Path="assets/buildings/k-building-wall-doorway-round.glb"; Category="buildings"; Pack="Kenney building" },
    @{ Name="k-building-wall-doorway-square"; Path="assets/buildings/k-building-wall-doorway-square.glb"; Category="buildings"; Pack="Kenney building" },
    @{ Name="k-mini-forest-patch-grass"; Path="assets/nature/k-mini-forest-patch-grass.glb"; Category="nature"; Pack="Kenney mini-forest" },
    @{ Name="k-mini-forest-rocks-high"; Path="assets/nature/k-mini-forest-rocks-high.glb"; Category="nature"; Pack="Kenney mini-forest" },
    @{ Name="k-mini-forest-rocks-low"; Path="assets/nature/k-mini-forest-rocks-low.glb"; Category="nature"; Pack="Kenney mini-forest" },
    @{ Name="k-mini-forest-tree"; Path="assets/nature/k-mini-forest-tree.glb"; Category="nature"; Pack="Kenney mini-forest" },
    @{ Name="k-mini-forest-tree-high"; Path="assets/nature/k-mini-forest-tree-high.glb"; Category="nature"; Pack="Kenney mini-forest" },
    @{ Name="k-nature-tree-blocks"; Path="assets/nature/k-nature-tree-blocks.glb"; Category="nature"; Pack="Kenney nature" },
    @{ Name="k-nature-tree-blocks-dark"; Path="assets/nature/k-nature-tree-blocks-dark.glb"; Category="nature"; Pack="Kenney nature" },
    @{ Name="k-nature-tree-blocks-fall"; Path="assets/nature/k-nature-tree-blocks-fall.glb"; Category="nature"; Pack="Kenney nature" }
)

function Assert-GlbFile {
    param([string]$Path, [string]$AssetName)
    $stream = [System.IO.File]::OpenRead($Path)
    try {
        if ($stream.Length -lt 20) { throw "$AssetName is too small to be a GLB file ($($stream.Length) bytes)." }
        $header = New-Object byte[] 12
        [void]$stream.Read($header, 0, 12)
        $magic = [System.Text.Encoding]::ASCII.GetString($header, 0, 4)
        $version = [BitConverter]::ToUInt32($header, 4)
        $declaredLength = [BitConverter]::ToUInt32($header, 8)
        if ($magic -ne "glTF" -or $version -ne 2 -or $declaredLength -ne $stream.Length) {
            throw "$AssetName is not a structurally valid GLB 2.0 file. magic=$magic version=$version declared=$declaredLength actual=$($stream.Length)"
        }
    }
    finally { $stream.Dispose() }
}

try {
    $manifestPath = Join-Path $tempRoot "manifest.json"
    Write-Host "Downloading pinned asset manifest from $manifestUrl"
    Invoke-WebRequest -Uri $manifestUrl -OutFile $manifestPath -MaximumRedirection 5
    $manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
    if (@($manifest).Count -lt 3000) { throw "Pinned source manifest is unexpectedly small; refusing import." }

    # Expand the curated starter selection with additional CC0 models from the same
    # pinned catalog. Keep a balanced art mix and cap each category to control repo size.
    $alreadySelected = @($selectedAssets | ForEach-Object { $_.Name })
    $categoryLimits = [ordered]@{
        "sci fi" = 14
        "vehicles" = 10
        "buildings" = 12
        "nature" = 10
        "props" = 8
        "weapons" = 6
        "characters" = 4
        "enemies" = 4
    }
    foreach ($categoryName in $categoryLimits.Keys) {
        $remaining = @(
            $manifest |
                Where-Object {
                    $_.license -eq "CC0" -and
                    $_.category -eq $categoryName -and
                    $_.name -notin $alreadySelected
                } |
                Sort-Object name |
                Select-Object -First $categoryLimits[$categoryName]
        )
        foreach ($asset in $remaining) {
            $safeCategory = if ($categoryName -eq "sci fi") { "sci-fi" } else { $categoryName }
            $selectedAssets += @{
                Name = [string]$asset.name
                Path = [string]$asset.src
                Category = $safeCategory
                Pack = [string]$asset.pack
            }
            $alreadySelected += [string]$asset.name
        }
    }
    Write-Host "Curated selection contains $($selectedAssets.Count) CC0 models after expansion."

    $report = @(
        "# DIFINDER third-party GLB import report",
        "",
        "Source repository: https://github.com/$sourceRepo",
        "Pinned source commit: $sourceCommit",
        "Manifest entries: $(@($manifest).Count)",
        "Imported on: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss K')",
        "",
        "Only assets whose upstream manifest explicitly declares CC0 were accepted.",
        "",
        "| Asset | Category | Upstream pack | License | SHA-256 |",
        "|---|---|---|---|---|"
    )

    foreach ($item in $selectedAssets) {
        $entry = @($manifest | Where-Object { $_.name -eq $item.Name -and $_.src -eq $item.Path })
        if ($entry.Count -ne 1) { throw "Expected exactly one pinned manifest entry for $($item.Name); found $($entry.Count)." }
        if ($entry[0].license -ne "CC0") { throw "License gate rejected $($item.Name): $($entry[0].license)." }

        $relativePath = [string]$entry[0].src
        if ($relativePath.StartsWith("/") -or $relativePath.Contains("..")) { throw "Unsafe source path rejected: $relativePath" }
        $downloadUrl = $rawRoot + $relativePath
        $outputName = [System.IO.Path]::GetFileNameWithoutExtension($item.Name)
        $destination = Join-Path $targetRoot ($item.Category + "/" + $outputName + ".glb")
        $destinationFolder = Split-Path -Parent $destination
        New-Item -ItemType Directory -Force -Path $destinationFolder | Out-Null
        $temporaryFile = Join-Path $tempRoot ($item.Name + ".glb")

        Write-Host "Downloading $($item.Name) from pinned upstream commit..."
        Invoke-WebRequest -Uri $downloadUrl -OutFile $temporaryFile -MaximumRedirection 5
        Assert-GlbFile -Path $temporaryFile -AssetName $item.Name
        $hash = (Get-FileHash -LiteralPath $temporaryFile -Algorithm SHA256).Hash.ToLowerInvariant()

        if ((Test-Path $destination) -and -not $Force) {
            $existingHash = (Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash.ToLowerInvariant()
            if ($existingHash -ne $hash) { throw "Existing asset differs from pinned source: $destination. Re-run with -Force after review." }
        } else {
            Copy-Item -LiteralPath $temporaryFile -Destination $destination -Force
        }

        $report += "| $($item.Name) | $($item.Category) | $($entry[0].pack) | CC0 | $hash |"
        Write-Host "Verified GLB: $($item.Name) ($((Get-Item $destination).Length) bytes)"
    }


    # Additional animated enemy models from Gobkit, pinned to an immutable upstream commit.
    # The upstream repository LICENSE is CC0 1.0; only the minion enemy pack is imported here.
    $gobkitRepo = "Ariescar/gobkit-free-assets"
    $gobkitCommit = "4e73c68fa6e8ca9d948fcc0ce7215c830a022c3b"
    $gobkitFiles = @(
        "minion/minion-a01.glb",
        "minion/minion-a02.glb",
        "minion/minion-b01.glb",
        "minion/minion-b02.glb",
        "minion/minion-c01.glb",
        "minion/minion-c02.glb",
        "minion/minion-d01.glb",
        "minion/minion-d02.glb"
    )
    $gobkitLicenseUrl = "https://github.com/$gobkitRepo/blob/$gobkitCommit/LICENSE"
    foreach ($relativePath in $gobkitFiles) {
        $assetName = [System.IO.Path]::GetFileNameWithoutExtension($relativePath)
        $downloadUrl = "https://raw.githubusercontent.com/$gobkitRepo/$gobkitCommit/$relativePath"
        $destination = Join-Path $targetRoot ("enemies/Gobkit-" + $assetName + ".glb")
        $temporaryFile = Join-Path $tempRoot ("Gobkit-" + $assetName + ".glb")
        Write-Host "Downloading pinned Gobkit enemy $assetName..."
        Invoke-WebRequest -Uri $downloadUrl -OutFile $temporaryFile -MaximumRedirection 5
        Assert-GlbFile -Path $temporaryFile -AssetName ("Gobkit-" + $assetName)
        $hash = (Get-FileHash -LiteralPath $temporaryFile -Algorithm SHA256).Hash.ToLowerInvariant()
        if ((Test-Path $destination) -and -not $Force) {
            $existingHash = (Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash.ToLowerInvariant()
            if ($existingHash -ne $hash) { throw "Existing Gobkit asset differs from pinned source: $destination. Re-run with -Force after review." }
        } else {
            Copy-Item -LiteralPath $temporaryFile -Destination $destination -Force
        }
        $report += "| Gobkit-$assetName | enemies | Gobkit Minion Pack | CC0 1.0 (repository LICENSE) | $hash |"
        Write-Host "Verified Gobkit GLB: $assetName"
    }

    $modelFiles = @(Get-ChildItem -LiteralPath $targetRoot -Recurse -File -Filter "*.glb")
    if ($modelFiles.Count -lt $selectedAssets.Count) {
        throw "Imported GLB inventory incomplete: expected $($selectedAssets.Count), found $($modelFiles.Count)."
    }

    $report += @(
        "",
        "## Inventory summary",
        "",
        "- Verified GLB files: $($modelFiles.Count)",
        "- Characters: $(@($modelFiles | Where-Object { $_.Directory.Name -eq 'characters' }).Count)",
        "- Enemies: $(@($modelFiles | Where-Object { $_.Directory.Name -eq 'enemies' }).Count)",
        "- Weapons: $(@($modelFiles | Where-Object { $_.Directory.Name -eq 'weapons' }).Count)",
        "- Buildings: $(@($modelFiles | Where-Object { $_.Directory.Name -eq 'buildings' }).Count)",
        "- Nature: $(@($modelFiles | Where-Object { $_.Directory.Name -eq 'nature' }).Count)",
        "",
        "## Integration boundary",
        "",
        "These are verified source GLB files, not yet gameplay-connected prefabs. Unity glTFast editor import, visual inspection, collider setup, rig/animation compatibility, prefab wiring, Play Mode and WebGL validation are separate required steps.",
        "",
        "## Licenses and attribution",
        "",
        "- Upstream repository: https://github.com/Touhid-HZ/shooter-asset-library",
        "- Upstream license metadata for every selected model: CC0.",
        "- The manifest identifies individual source packs and authors; retain this report with the imported files."
    )
    Set-Content -LiteralPath (Join-Path $projectRoot "THIRD_PARTY_ASSET_IMPORT_REPORT.md") -Value $report -Encoding UTF8
    Write-Host "Import succeeded: $($modelFiles.Count) structurally verified GLB models."
}
finally {
    if (Test-Path $tempRoot) { Remove-Item -LiteralPath $tempRoot -Recurse -Force }
}
