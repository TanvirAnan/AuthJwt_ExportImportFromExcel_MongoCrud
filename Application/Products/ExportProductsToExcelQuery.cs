using BuildingBlocks.CQRS;

namespace Application.Products;

public sealed record ExportProductsToExcelQuery() : IQuery<ExportProductsToExcelResult>;
public sealed record ExportProductsToExcelResult(string FileName, byte[] Content, string ContentType);
