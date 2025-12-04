//using MediatR;
//using FluentValidation;
//using Domain.Entities.CartEntity;

//namespace Application.Commands.CartCommands;

//public sealed record AddCartItemCommand(Guid UserId, Guid ProductId, string ProductName, decimal UnitPrice, int Quantity) : IRequest<AddCartItemCommandResult>;
//public sealed record AddCartItemCommandResult(Guid CartItemId);

//public sealed class AddCartItemCommandValidator : AbstractValidator<AddCartItemCommand>
//{
//    public AddCartItemCommandValidator()
//    {
//        RuleFor(c => c.UserId).NotEmpty();
//        RuleFor(c => c.ProductId).NotEmpty();
//        RuleFor(c => c.ProductName).NotEmpty().MaximumLength(200);
//        RuleFor(c => c.UnitPrice).GreaterThanOrEqualTo(0);
//        RuleFor(c => c.Quantity).GreaterThan(0);
//    }
//}


using MediatR;
using FluentValidation;

namespace Application.Commands.CartCommands;

public sealed record AddCartItemCommand(Guid UserId, Guid ProductId, int Quantity) : IRequest<AddCartItemCommandResult>;
public sealed record AddCartItemCommandResult(Guid CartItemId);

public sealed class AddCartItemCommandValidator : AbstractValidator<AddCartItemCommand>
{
    public AddCartItemCommandValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();
        RuleFor(c => c.ProductId).NotEmpty();
        RuleFor(c => c.Quantity).GreaterThan(0);
    }
}