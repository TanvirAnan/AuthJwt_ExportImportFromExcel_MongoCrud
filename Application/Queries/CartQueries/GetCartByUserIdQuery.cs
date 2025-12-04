using Domain.Entities.CartEntity;
using MediatR;
using FluentValidation;

namespace Application.Queries.CartQueries;

public sealed record GetCartByUserIdQuery(Guid UserId) : IRequest<GetCartByUserIdQueryResult>;
public sealed record GetCartByUserIdQueryResult(Cart? Cart);

public sealed class GetCartByUserIdQueryValidator : AbstractValidator<GetCartByUserIdQuery>
{
 public GetCartByUserIdQueryValidator()
 {
 RuleFor(q => q.UserId).NotEmpty();
 }
}
