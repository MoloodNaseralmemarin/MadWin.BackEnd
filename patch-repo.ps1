$path = 'F:\16-MadWin\MadWin.BackEnd\MadWin.Infrastructure\Repositories\ProductRepository.cs'
$c = Get-Content -Raw -LiteralPath $path

$old1 = @'
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .OrderByDescending(p => p.CreateDate)
                .ToListAsync();
        }

        /// <summary>یک محصول با کل جزئیات (گالری، رنگ‌ها، برند، دسته).</summary>
'@
$new1 = @'
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Include(p => p.ProductGalleries)
                .OrderByDescending(p => p.CreateDate)
                .ToListAsync();
        }

        /// <summary>یک محصول با کل جزئیات (گالری، رنگ‌ها، برند، دسته).</summary>
'@

$old2 = @'
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Where(p => !p.IsDelete && p.IsAvailable)
                .Where(p => categoryId == null || p.CategoryId == categoryId.Value)
'@
$new2 = @'
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Include(p => p.ProductGalleries)
                .Where(p => !p.IsDelete && p.IsAvailable)
                .Where(p => categoryId == null || p.CategoryId == categoryId.Value)
'@

$old3 = @'
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Where(p => !p.IsDelete && p.IsAvailable && p.DiscountedPrice != null && p.DiscountedPrice < p.Price)
'@
$new3 = @'
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Include(p => p.ProductGalleries)
                .Where(p => !p.IsDelete && p.IsAvailable && p.DiscountedPrice != null && p.DiscountedPrice < p.Price)
'@

$count = 0
foreach ($pair in @(@($old1,$new1), @($old2,$new2), @($old3,$new3))) {
    if ($c -eq $c.Replace($pair[0], $pair[1])) { Write-Output "NOT FOUND: $($pair[0].Substring(0,60))..." } else { $count++ }
    $c = $c.Replace($pair[0], $pair[1])
}
[System.IO.File]::WriteAllText($path, $c)
Write-Output "REPLACED=$count"
