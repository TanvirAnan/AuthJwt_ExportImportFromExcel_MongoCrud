using BuildingBlocks.CQRS;

namespace Application.Commands.ProductCommands;

public record ImportProductsFromExcelCommand(System.IO.Stream ExcelStream, string FileName) : ICommand<ImportProductsFromExcelResult>;

public record ImportProductsFromExcelResult(int TotalRead, int Inserted, int Failed, long EfCoreElapsedMs = 0, long BulkExtensionsElapsedMs = 0);
