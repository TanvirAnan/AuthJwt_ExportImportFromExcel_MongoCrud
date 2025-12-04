using Domain.Interfaces.ICart;
using MediatR;

namespace Application.Commands.CartCommands;

public sealed class RemoveAllItemsFromCartCommandHandler : IRequestHandler<RemoveAllItemsFromCartCommand, RemoveAllItemsFromCartCommandResult>
{
 private readonly ICartRepository _repo;
 public RemoveAllItemsFromCartCommandHandler(ICartRepository repo)
 {
 _repo = repo;
 }

 public async Task<RemoveAllItemsFromCartCommandResult> Handle(RemoveAllItemsFromCartCommand request, CancellationToken cancellationToken)
 {
 await _repo.RemoveAllAsync(request.UserId, cancellationToken);
 return new RemoveAllItemsFromCartCommandResult(true);
 }
}
