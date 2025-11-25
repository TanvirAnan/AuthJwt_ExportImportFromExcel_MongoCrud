using BuildingBlocks.CQRS;

namespace Application.Commands.ProductCommands;

public sealed record ExportProductsToExcelQuery() : IQuery<ExportProductsToExcelResult>;
public sealed record ExportProductsToExcelResult(string FileName, byte[] Content, string ContentType);
