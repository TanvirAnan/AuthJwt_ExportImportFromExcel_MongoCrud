using Application.Commands.CartCommands;
using Application.Queries.CartQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Auth.API.Controllers.CartController;

[ApiController]
[Route("api/cart")] // base route
[Authorize]
public sealed class CartController : ControllerBase
{
    private readonly IMediator _mediator;
    public CartController(IMediator mediator) => _mediator = mediator;

    private Guid? GetUserIdFromToken()
    {

        var uid = User.FindFirst("uid")?.Value;
        if (Guid.TryParse(uid, out var uidGuid)) return uidGuid;

        var sub = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
        ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(sub, out var g) ? g : null;
    }

    [HttpGet]
    public async Task<IActionResult> GetOwnCart(CancellationToken cancellationToken)
    {
        var userId = GetUserIdFromToken();
        if (userId is null) return Unauthorized();
        var query = new GetCartByUserIdQuery(userId.Value);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result.Cart);
    }

    [HttpGet("{userId:guid}")]

    public async Task<IActionResult> GetCartByUserId(Guid userId, CancellationToken cancellationToken)
    {
        var query = new GetCartByUserIdQuery(userId);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result.Cart);
    }

    public sealed record AddCartItemRequest(Guid ProductId, int Quantity);



    [HttpPost("items")] // add item to current user's cart

    public async Task<IActionResult> AddItem([FromBody] AddCartItemRequest request, CancellationToken cancellationToken)

    {

        var userId = GetUserIdFromToken();

        if (userId is null) return Unauthorized();

        var cmd = new AddCartItemCommand(userId.Value, request.ProductId, request.Quantity);

        var result = await _mediator.Send(cmd, cancellationToken);

        return Ok(result);

    }

    [HttpDelete("items")]
    public async Task<IActionResult> RemoveAll(CancellationToken cancellationToken)
    {
        var userId = GetUserIdFromToken();
        if (userId is null) return Unauthorized();
        var cmd = new RemoveAllItemsFromCartCommand(userId.Value);
        var result = await _mediator.Send(cmd, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("items/{itemId:guid}")] // remove single item
    public async Task<IActionResult> RemoveItem(Guid itemId, CancellationToken cancellationToken)
    {
        var userId = GetUserIdFromToken();
        if (userId is null) return Unauthorized();
        var cmd = new RemoveItemByIdCommand(userId.Value, itemId);
        var result = await _mediator.Send(cmd, cancellationToken);
        return Ok(result);
    }
}
