using MediatR;
using FluentValidation;

namespace Application.Commands.CartCommands;

public sealed record RemoveItemByIdCommand(Guid UserId, Guid CartItemId) : IRequest<RemoveItemByIdCommandResult>;
public sealed record RemoveItemByIdCommandResult(bool Success);

public sealed class RemoveItemByIdCommandValidator : AbstractValidator<RemoveItemByIdCommand>
{
    public RemoveItemByIdCommandValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();
        RuleFor(c => c.CartItemId).NotEmpty();
    }
}
