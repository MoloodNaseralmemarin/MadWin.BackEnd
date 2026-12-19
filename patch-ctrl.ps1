$path = 'F:\16-MadWin\MadWin.BackEnd\MadWin.Api\Controllers\ProductsController.cs'
$c = Get-Content -Raw -LiteralPath $path

$old = @'
            .Select(pc => new ProductColorDto(pc.Color.Id, pc.Color.Title, pc.Color.HexCode, pc.DisplayOrder))
            .ToList());

    private static ProductDetailDto MapToDetail(Product p) => new(
'@
$new = @'
            .Select(pc => new ProductColorDto(pc.Color.Id, pc.Color.Title, pc.Color.HexCode, pc.DisplayOrder))
            .ToList(),
        p.ProductGalleries
            .Where(g => !g.IsDelete)
            .OrderBy(g => g.DisplayOrder)
            .Select(MapToGallery)
            .ToList());

    private static ProductDetailDto MapToDetail(Product p) => new(
'@

if ($c -eq $c.Replace($old, $new)) { Write-Output "NOT FOUND" } else { Write-Output "REPLACED=OK" }
[System.IO.File]::WriteAllText($path, $c.Replace($old, $new))
