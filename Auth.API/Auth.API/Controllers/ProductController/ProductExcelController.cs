using Application.Commands.ProductCommands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Auth.API.Controllers.Product;

[ApiController]
[Route("api/products/excel")]
[Authorize]
public sealed class ProductExcelController : ControllerBase
{
 private readonly IMediator _mediator;
 public ProductExcelController(IMediator mediator) => _mediator = mediator;

 [HttpPost("import")]
 [Consumes("multipart/form-data")]
 public async Task<IActionResult> Import(IFormFile file, CancellationToken cancellationToken)
 {
 if (file is null || file.Length ==0) return BadRequest("Empty file");
 using var stream = file.OpenReadStream();
 var cmd = new ImportProductsFromExcelCommand(stream, file.FileName);
 var result = await _mediator.Send(cmd, cancellationToken);
 return Ok(result);
 }

 [HttpGet("export")]
 public async Task<IActionResult> Export(CancellationToken cancellationToken)
 {
 var query = new ExportProductsToExcelQuery();
 var result = await _mediator.Send(query, cancellationToken);
 return File(result.Content, result.ContentType, result.FileName);
 }
}
