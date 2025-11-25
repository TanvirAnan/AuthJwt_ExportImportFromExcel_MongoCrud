using BuildingBlocks.CQRS;
using ClosedXML.Excel;
using Domain.Entities.ProductEntity;
using Domain.Interfaces.IProduct;
using System.Diagnostics;

namespace Application.Commands.ProductCommands;

public sealed class ImportProductsFromExcelCommandHandler : ICommandHandler<ImportProductsFromExcelCommand, ImportProductsFromExcelResult>
{
    private readonly IProductRepository _repository;
    public ImportProductsFromExcelCommandHandler(IProductRepository repository) => _repository = repository;

    public async Task<ImportProductsFromExcelResult> Handle(ImportProductsFromExcelCommand request, CancellationToken cancellationToken)
    {
        using var workbook = new XLWorkbook(request.ExcelStream);
        var ws = workbook.Worksheets.First();
        int rows = ws.LastRowUsed()?.RowNumber() ?? 0;
        if (rows <= 1) return new ImportProductsFromExcelResult(0, 0, 0);
        var products = new List<Product>();

        for (int r = 2; r <= rows; r++)
        {
            try
            {
                var row = ws.Row(r);
                Guid id = Guid.NewGuid();
                int sellerId = TryInt(row.Cell(2).GetString()) ?? 0;
                var shopSku = row.Cell(3).GetString();
                var slug = row.Cell(5).GetString();
                int categoryId = TryInt(row.Cell(6).GetString()) ?? 0;
                var variantName = row.Cell(8).GetString();
                int approvalStatusId = TryInt(row.Cell(9).GetString()) ?? 0;
                var productAttributes = row.Cell(10).GetString();
                var nameEn = row.Cell(11).GetString();
                var nameBn = row.Cell(12).GetString();
                var images = new List<string>();
                for (int c = 13; c <= 20; c++)
                {
                    var img = row.Cell(c).GetString();
                    if (!string.IsNullOrWhiteSpace(img)) images.Add(img);
                }
                var videoUrl = row.Cell(21).GetString();
                var brand = row.Cell(22).GetString();
                var unit = row.Cell(23).GetString();
                var tagsRaw = row.Cell(24).GetString();
                List<string>? tags = string.IsNullOrWhiteSpace(tagsRaw) ? null : tagsRaw.Split(new[] { ',', '|' }, StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();
                var highlightEn = row.Cell(25).GetString();
                var highlightBn = row.Cell(26).GetString();
                var descriptionEn = row.Cell(27).GetString();
                var descriptionBn = row.Cell(28).GetString();
                var boxItems = row.Cell(29).GetString();
                var warrantyPolicyEn = row.Cell(30).GetString();
                var warrantyPolicyBn = row.Cell(31).GetString();
                int? warrantyType = TryInt(row.Cell(32).GetString());
                int? warrantyPeriod = TryInt(row.Cell(33).GetString());
                decimal? weightKg = TryDecimal(row.Cell(34).GetString());
                decimal? lengthCm = TryDecimal(row.Cell(35).GetString());
                decimal? widthCm = TryDecimal(row.Cell(36).GetString());
                decimal? heightCm = TryDecimal(row.Cell(37).GetString());
                var sellerSku = row.Cell(38).GetString();
                var parentSku = row.Cell(39).GetString();
                var variantImage1 = row.Cell(40).GetString();
                var variantImage2 = row.Cell(41).GetString();
                List<string>? variantImages = new[] { variantImage1, variantImage2 }.Where(v => !string.IsNullOrWhiteSpace(v)).ToList();
                if (variantImages.Count == 0) variantImages = null;
                int? currentStockQty = TryInt(row.Cell(42).GetString());
                decimal? priceMrp = TryDecimal(row.Cell(43).GetString());
                decimal? specialPrice = TryDecimal(row.Cell(44).GetString());
                DateTimeOffset? specialStartDate = TryUtcDate(row.Cell(45).GetString());
                DateTimeOffset? specialEndDate = TryUtcDate(row.Cell(46).GetString());
                var freeItems = row.Cell(47).GetString();

                var p = new Product
                {
                    Id = id,
                    SellerId = sellerId,
                    ShopSKU = shopSku,
                    Slug = slug,
                    CategoryId = categoryId,
                    VariantName = variantName,
                    ApprovalStatusId = approvalStatusId,
                    ProductAttributes = productAttributes,
                    NameEn = nameEn,
                    NameBn = nameBn,
                    Images = images.Count == 0 ? null : images,
                    VideoUrl = videoUrl,
                    Brand = brand,
                    Unit = unit,
                    Tags = tags,
                    HighlightEn = highlightEn,
                    HighlightBn = highlightBn,
                    DescriptionEn = descriptionEn,
                    DescriptionBn = descriptionBn,
                    BoxItems = boxItems,
                    WarrantyPolicyEn = warrantyPolicyEn,
                    WarrantyPolicyBn = warrantyPolicyBn,
                    WarrantyType = warrantyType,
                    WarrantyPeriod = warrantyPeriod,
                    PackageWeightInKg = weightKg,
                    PackageLengthInCm = lengthCm,
                    PackageWidthInCm = widthCm,
                    PackageHeightInCm = heightCm,
                    SellerSKU = sellerSku,
                    ParentSku = parentSku,
                    VariantImages = variantImages,
                    CurrentStockQty = currentStockQty,
                    PriceMRP = priceMrp,
                    SpecialPrice = specialPrice,
                    SpecialStartDate = specialStartDate,
                    SpecialEndDate = specialEndDate,
                    FreeItems = freeItems,
                    CreatedAt = DateTimeOffset.UtcNow,
                    LastUpdatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = Guid.Empty,
                    LastUpdatedBy = Guid.Empty
                };
                products.Add(p);
            }
            catch { }
        }

        long efCoreMs = 0;
        long bulkMs = 0;
        int batchSize = 1000;
        //try { efCoreMs = await _repository.BulkInsertUsingEfCoreAndRollbackAsync(products, cancellationToken); } catch { }
        //for (int i = 0; i < products.Count; i += batchSize)
        //{
        //    var batch = products.Skip(i).Take(batchSize).ToList();
        //    try
        //    {
        //        efCoreMs += await _repository.BulkInsertUsingEfCoreAndRollbackAsync(batch, cancellationToken);

        //    }
        //    catch { }
        //}


        int inserted = 0, failed = 0;
        var sw = Stopwatch.StartNew();
        try
        {
            await _repository.BulkInsertAsync(products, cancellationToken); // actual single bulk insert
            inserted = products.Count;
        }
        catch
        {
            failed = 1; // no partial retry logic; either all succeed or fail
        }
        sw.Stop();
        bulkMs = sw.ElapsedMilliseconds;

        return new ImportProductsFromExcelResult(products.Count, inserted, failed, efCoreMs, bulkMs);
    }

    private static int? TryInt(string? v) => int.TryParse(v, out var i) ? i : null;
    private static decimal? TryDecimal(string? v) => decimal.TryParse(v, out var d) ? d : null;
    private static DateTimeOffset? TryUtcDate(string? v) { if (DateTimeOffset.TryParse(v, out var dt)) return dt.ToUniversalTime(); return null; }
}
