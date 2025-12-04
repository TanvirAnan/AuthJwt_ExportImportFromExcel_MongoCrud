using Application.Queries.CartQueries;
using Domain.Interfaces.ICart;
using MediatR;

namespace Application.Queries.CartQueries;

public sealed class GetCartByUserIdQueryHandler : IRequestHandler<GetCartByUserIdQuery, GetCartByUserIdQueryResult>
{
 private readonly ICartRepository _repo;
 public GetCartByUserIdQueryHandler(ICartRepository repo)
 {
 _repo = repo;
 }

 public async Task<GetCartByUserIdQueryResult> Handle(GetCartByUserIdQuery request, CancellationToken cancellationToken)
 {
 var cart = await _repo.GetByUserIdAsync(request.UserId, cancellationToken);
 return new GetCartByUserIdQueryResult(cart);
 }
}
