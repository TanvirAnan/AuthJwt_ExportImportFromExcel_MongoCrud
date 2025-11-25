using BuildingBlocks.CQRS;
using ClosedXML.Excel;
using Domain.Entities.ProductEntity;
using Domain.Interfaces.IProduct;

namespace Application.Commands.ProductCommands;

public sealed class ExportProductsToExcelQueryHandler : IQueryHandler<ExportProductsToExcelQuery, ExportProductsToExcelResult>
{
 private readonly IProductRepository _repository;
 public ExportProductsToExcelQueryHandler(IProductRepository repository) => _repository = repository;

 public async Task<ExportProductsToExcelResult> Handle(ExportProductsToExcelQuery request, CancellationToken cancellationToken)
 {
     using var workbook = new XLWorkbook();
     var ws = workbook.AddWorksheet("Products");

     // Headers matching expected input Excel format
     string[] headers = new[]
     {
         "ProductId","SellerId","ShopSKU","ShopName","Slug","CategoryId","CategoryPath","VariantName","ApprovalStatusId","Product attributes","Name (English)","Name (Bengali)",
         "Product Image1","Product Image2","Product Image3","Product Image4","Product Image5","Product Image6","Product Image7","Product Image8",
         "VideoUrl","Brand","Unit","Tags","HighlightEn","HighlightBn","DescriptionEn","DescriptionBn","What's in the box","Warranty Policy(English)","Warranty Policy(Bangla)",
         "WarrantyType","Warranty Period","Package Weight (kg)","Package Length(cm)","Package Width (cm)","Package Height(cm)","Seller SKU","Parent Sku","Variant Image1","Variant Image2",
         "Current Stock Qty","Price(MRP)","Special Price","Special Start Date","Special End Date","FreeItems"
     };
     for (int i =0; i < headers.Length; i++) ws.Cell(1,i+1).Value = headers[i];

     int row =2;
     await foreach (Product p in _repository.GetAllAsync(cancellationToken))
     {
         int col =1;
         ws.Cell(row,col++).Value = p.Id.ToString(); // ProductId
         ws.Cell(row,col++).Value = p.SellerId; // SellerId
         ws.Cell(row,col++).Value = p.ShopSKU; // ShopSKU
         ws.Cell(row,col++).Value = string.Empty; // ShopName (not stored)
         ws.Cell(row,col++).Value = p.Slug; // Slug
         ws.Cell(row,col++).Value = p.CategoryId; // CategoryId
         ws.Cell(row,col++).Value = string.Empty; // CategoryPath (not stored)
         ws.Cell(row,col++).Value = p.VariantName; // VariantName
         ws.Cell(row,col++).Value = p.ApprovalStatusId; // ApprovalStatusId
         ws.Cell(row,col++).Value = p.ProductAttributes; // Product attributes
         ws.Cell(row,col++).Value = p.NameEn; // Name (English)
         ws.Cell(row,col++).Value = p.NameBn; // Name (Bengali)

     // Product Image1..8
         var imgs = p.Images ?? new List<string>();
         for (int imgIndex=0; imgIndex<8; imgIndex++)
         {
            ws.Cell(row,col++).Value = imgIndex < imgs.Count ? imgs[imgIndex] : string.Empty;
         }

         ws.Cell(row,col++).Value = p.VideoUrl; // VideoUrl
         ws.Cell(row,col++).Value = p.Brand; // Brand
         ws.Cell(row,col++).Value = p.Unit; // Unit
         ws.Cell(row,col++).Value = p.Tags is null ? string.Empty : string.Join(',', p.Tags); // Tags
         ws.Cell(row,col++).Value = p.HighlightEn; // HighlightEn
         ws.Cell(row,col++).Value = p.HighlightBn; // HighlightBn
         ws.Cell(row,col++).Value = p.DescriptionEn; // DescriptionEn
         ws.Cell(row,col++).Value = p.DescriptionBn; // DescriptionBn
         ws.Cell(row,col++).Value = p.BoxItems; // What's in the box
         ws.Cell(row,col++).Value = p.WarrantyPolicyEn; // Warranty Policy(English)
         ws.Cell(row,col++).Value = p.WarrantyPolicyBn; // Warranty Policy(Bangla)
         ws.Cell(row,col++).Value = p.WarrantyType; // WarrantyType
         ws.Cell(row,col++).Value = p.WarrantyPeriod; // Warranty Period
         ws.Cell(row,col++).Value = p.PackageWeightInKg; // Package Weight (kg)
         ws.Cell(row,col++).Value = p.PackageLengthInCm; // Package Length(cm)
         ws.Cell(row,col++).Value = p.PackageWidthInCm; // Package Width (cm)
         ws.Cell(row,col++).Value = p.PackageHeightInCm; // Package Height(cm)
         ws.Cell(row,col++).Value = p.SellerSKU; // Seller SKU
         ws.Cell(row,col++).Value = p.ParentSku; // Parent Sku
         var vImgs = p.VariantImages ?? new List<string>();
         ws.Cell(row,col++).Value = vImgs.Count >0 ? vImgs[0] : string.Empty; // Variant Image1
         ws.Cell(row,col++).Value = vImgs.Count >1 ? vImgs[1] : string.Empty; // Variant Image2
         ws.Cell(row,col++).Value = p.CurrentStockQty; // Current Stock Qty
         ws.Cell(row,col++).Value = p.PriceMRP; // Price(MRP)
         ws.Cell(row,col++).Value = p.SpecialPrice; // Special Price
         ws.Cell(row,col++).Value = p.SpecialStartDate?.UtcDateTime; // Special Start Date
         ws.Cell(row,col++).Value = p.SpecialEndDate?.UtcDateTime; // Special End Date
         ws.Cell(row,col++).Value = p.FreeItems; // FreeItems
         row++;
     }

     ws.Columns(1, headers.Length).AdjustToContents();
     using var ms = new MemoryStream();
     workbook.SaveAs(ms);
     var bytes = ms.ToArray();
     return new ExportProductsToExcelResult("products.xlsx", bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
     }
}
