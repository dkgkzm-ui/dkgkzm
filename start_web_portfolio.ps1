param(
    [int]$Port = 8080,
    [string]$Root = $PSScriptRoot,
    [switch]$NoBrowser
)

$ErrorActionPreference = "Stop"

$mimeTypes = @{
    ".html" = "text/html; charset=utf-8"
    ".htm"  = "text/html; charset=utf-8"
    ".js"   = "application/javascript; charset=utf-8"
    ".css"  = "text/css; charset=utf-8"
    ".json" = "application/json; charset=utf-8"
    ".wasm" = "application/wasm"
    ".data" = "application/octet-stream"
    ".png"  = "image/png"
    ".jpg"  = "image/jpeg"
    ".jpeg" = "image/jpeg"
    ".gif"  = "image/gif"
    ".svg"  = "image/svg+xml"
    ".ico"  = "image/x-icon"
    ".mp4"  = "video/mp4"
    ".txt"  = "text/plain; charset=utf-8"
}

$listener = $null
$selectedPort = $Port
for ($p = $Port; $p -le ($Port + 10); $p++) {
    try {
        $tryListener = New-Object System.Net.HttpListener
        $tryListener.Prefixes.Add("http://127.0.0.1:$p/")
        $tryListener.Start()
        $listener = $tryListener
        $selectedPort = $p
        break
    } catch {
        if ($tryListener) { $tryListener.Close() }
    }
}

if (-not $listener) {
    Write-Host "ERROR: Could not bind to any port from $Port to $($Port + 10)." -ForegroundColor Red
    exit 1
}

$prefix = "http://127.0.0.1:$selectedPort/"
Write-Host "Portfolio web server running at: $prefix" -ForegroundColor Cyan
Write-Host "Root: $Root" -ForegroundColor Gray
Write-Host "Press Ctrl+C or close this window to stop." -ForegroundColor Gray

if (-not $NoBrowser) {
    Start-Process "${prefix}index.html"
}

try {
    while ($listener.IsListening) {
        $context = $listener.GetContext()
        $request = $context.Request
        $response = $context.Response

        $relPath = [System.Uri]::UnescapeDataString($request.Url.AbsolutePath.TrimStart('/'))
        if ([string]::IsNullOrEmpty($relPath)) { $relPath = "index.html" }

        $fullPath = [System.IO.Path]::GetFullPath((Join-Path $Root $relPath))
        $rootFull = [System.IO.Path]::GetFullPath($Root)

        if (-not $fullPath.StartsWith($rootFull, [System.StringComparison]::OrdinalIgnoreCase)) {
            $response.StatusCode = 403
            $response.Close()
            continue
        }

        if (Test-Path -LiteralPath $fullPath -PathType Container) {
            $fullPath = Join-Path $fullPath "index.html"
        }

        if (Test-Path -LiteralPath $fullPath -PathType Leaf) {
            $ext = [System.IO.Path]::GetExtension($fullPath).ToLowerInvariant()
            $response.ContentType = if ($mimeTypes.ContainsKey($ext)) { $mimeTypes[$ext] } else { "application/octet-stream" }
            $bytes = [System.IO.File]::ReadAllBytes($fullPath)
            $response.ContentLength64 = $bytes.Length
            $response.OutputStream.Write($bytes, 0, $bytes.Length)
        } else {
            $response.StatusCode = 404
        }
        $response.Close()
    }
} finally {
    $listener.Stop()
    $listener.Close()
}
