# export-csharp.ps1
# Extracts C# project structure and content without comments

$output = "output_csharp.txt"

# Start with an empty UTF‑8 file
"" | Out-File $output -Encoding utf8

# --- Gather relevant files ---
$files = Get-ChildItem -Path . -Recurse -File | Where-Object {
    # Only these extensions (add or remove as needed)
    $_.Extension -in ".cs", ".csproj", ".sln", ".resx", ".xaml", ".config" -and
    # Exclude common build / package / IDE folders
    $_.FullName -notmatch '\\bin\\|\\obj\\|\\packages\\|\.vs\\|\\node_modules\\|\\dist\\|\\build\\' -and
    # Exclude user‑specific and lock files
    $_.Name -notmatch '\.user$|\.suo$|packages\.lock\.json$' -and
    # Exclude files that contain "copy" in the name (from your original rule)
    $_.Name -notmatch 'copy'
}

# --- Build filtered tree ---
"=== FILTERED TREE ===" | Out-File $output -Append -Encoding utf8

$files | Group-Object DirectoryName | Sort-Object Name | ForEach-Object {
    "`n[DIR] $($_.Name)" | Out-File $output -Append -Encoding utf8
    $_.Group | Sort-Object Name | ForEach-Object {
        "  |-- $($_.Name)" | Out-File $output -Append -Encoding utf8
    }
}

# --- Output file contents without comments ---
"`n=== FILE CONTENT ===" | Out-File $output -Append -Encoding utf8

$files | ForEach-Object {
    "`n===== $($_.FullName) =====" | Out-File $output -Append -Encoding utf8

    Get-Content $_.FullName | ForEach-Object {
        # Remove C# line comments: //
        $line = $_ -replace '//.*', ''
        # Remove C# block comments: /* ... */
        $line = $line -replace '/\*.*?\*/', ''
        # Remove XML comments (for .xaml / .config)
        $line = $line -replace '<!--.*?-->', ''
        $line
    } | Where-Object { $_.Trim() -ne "" } |
    Out-File $output -Append -Encoding utf8
}

Write-Host "Done! Output written to $output"