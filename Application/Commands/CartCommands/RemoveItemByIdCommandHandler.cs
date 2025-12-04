using Domain.Interfaces.ICart;
using MediatR;

namespace Application.Commands.CartCommands;

public sealed class RemoveItemByIdCommandHandler : IRequestHandler<RemoveItemByIdCommand, RemoveItemByIdCommandResult>
{
 private readonly ICartRepository _repo;
 public RemoveItemByIdCommandHandler(ICartRepository repo)
 {
 _repo = repo;
 }

 public async Task<RemoveItemByIdCommandResult> Handle(RemoveItemByIdCommand request, CancellationToken cancellationToken)
 {
 await _repo.RemoveItemAsync(request.UserId, request.CartItemId, cancellationToken);
 return new RemoveItemByIdCommandResult(true);
 }
}
