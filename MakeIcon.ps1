Add-Type -AssemblyName System.Drawing
$size = 64
$bitmap = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.Clear([System.Drawing.Color]::Transparent)
$background = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
    (New-Object System.Drawing.Rectangle(1, 1, 62, 62)),
    ([System.Drawing.Color]::FromArgb(115, 73, 205)),
    ([System.Drawing.Color]::FromArgb(31, 24, 57)),
    45
)
$path = New-Object System.Drawing.Drawing2D.GraphicsPath
$path.AddArc(2, 2, 16, 16, 180, 90)
$path.AddArc(46, 2, 16, 16, 270, 90)
$path.AddArc(46, 46, 16, 16, 0, 90)
$path.AddArc(2, 46, 16, 16, 90, 90)
$path.CloseFigure()
$graphics.FillPath($background, $path)
$screenPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(245, 246, 250), 4)
$graphics.DrawRectangle($screenPen, 13, 13, 38, 27)
$graphics.DrawLine($screenPen, 32, 41, 32, 49)
$graphics.DrawLine($screenPen, 23, 51, 41, 51)
$sun = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 215, 105))
$graphics.FillEllipse($sun, 26, 21, 13, 13)
$graphics.Dispose(); $background.Dispose(); $path.Dispose(); $screenPen.Dispose(); $sun.Dispose()

$maskBytes = [byte[]]::new($size * 4)
$pixelBytes = [byte[]]::new($size * $size * 4)
$offset = 0
for ($y = $size - 1; $y -ge 0; $y--) {
    for ($x = 0; $x -lt $size; $x++) {
        $pixel = $bitmap.GetPixel($x, $y)
        $pixelBytes[$offset++] = $pixel.B
        $pixelBytes[$offset++] = $pixel.G
        $pixelBytes[$offset++] = $pixel.R
        $pixelBytes[$offset++] = $pixel.A
    }
}
$bitmap.Dispose()

$output = Join-Path $PSScriptRoot 'Kral-Parlaklik.ico'
$stream = [System.IO.File]::Open($output, [System.IO.FileMode]::Create, [System.IO.FileAccess]::Write)
$writer = New-Object System.IO.BinaryWriter($stream)
$imageBytes = 40 + $pixelBytes.Length + $maskBytes.Length
$writer.Write([uint16]0); $writer.Write([uint16]1); $writer.Write([uint16]1)
$writer.Write([byte]$size); $writer.Write([byte]$size); $writer.Write([byte]0); $writer.Write([byte]0)
$writer.Write([uint16]1); $writer.Write([uint16]32); $writer.Write([uint32]$imageBytes); $writer.Write([uint32]22)
$writer.Write([uint32]40); $writer.Write([int32]$size); $writer.Write([int32]($size * 2))
$writer.Write([uint16]1); $writer.Write([uint16]32); $writer.Write([uint32]0); $writer.Write([uint32]$pixelBytes.Length)
$writer.Write([int32]0); $writer.Write([int32]0); $writer.Write([uint32]0); $writer.Write([uint32]0)
$writer.Write($pixelBytes); $writer.Write($maskBytes); $writer.Dispose(); $stream.Dispose()
