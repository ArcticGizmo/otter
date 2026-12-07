# Regenerates src/emoji-standard.json, the bundled catalogue of Slack's built-in emoji.
#
# Slack's emoji.list API only returns a workspace's custom uploads, so the standard set has to ship with
# Otter. Slack's own names come from iamcal/emoji-data, so that dataset is the source of truth here. The
# output maps every short name (aliases included) to the image file stem shared by emoji-data's image
# packages, which EmojiStore uses to build a thumbnail URL.
#
# Usage:
#   ./tools/generate-standard-emoji.ps1                      # fetch the pinned release
#   ./tools/generate-standard-emoji.ps1 -Source emoji.json   # use an already-downloaded copy
#
# Keep $Version in step with EmojiStore.StandardImageBase so names and images come from one release.

param(
    [string]$Version = "16.0.0",
    [string]$Source
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$outPath  = Join-Path $repoRoot "src/emoji-standard.json"

if ($Source) {
    $json = Get-Content -Raw -Path $Source
} else {
    $url  = "https://raw.githubusercontent.com/iamcal/emoji-data/v$Version/emoji.json"
    $json = (Invoke-WebRequest -Uri $url -UseBasicParsing).Content
}

$entries = $json | ConvertFrom-Json
$map = [ordered]@{}
foreach ($e in ($entries | Sort-Object sort_order)) {
    $stem = [IO.Path]::GetFileNameWithoutExtension($e.image)
    foreach ($name in $e.short_names) {
        if (-not $map.Contains($name)) { $map[$name] = $stem }
    }
}

$map | ConvertTo-Json -Compress | Set-Content -Path $outPath -Encoding utf8NoBOM
Write-Host "Wrote $($map.Count) emoji names to $outPath"
