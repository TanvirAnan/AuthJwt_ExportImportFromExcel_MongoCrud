using BuildingBlocks.CQRS;

namespace Application.Products;

public sealed record ImportProductsFromExcelCommand(Stream ExcelStream, string FileName) : ICommand<ImportProductsFromExcelResult>;
public sealed record ImportProductsFromExcelResult(int TotalRows, int Inserted, int Failed);
