using MediatR;
using FluentValidation;

namespace Application.Commands.CartCommands;

public sealed record RemoveAllItemsFromCartCommand(Guid UserId) : IRequest<RemoveAllItemsFromCartCommandResult>;
public sealed record RemoveAllItemsFromCartCommandResult(bool Success);

public sealed class RemoveAllItemsFromCartCommandValidator : AbstractValidator<RemoveAllItemsFromCartCommand>
{
    public RemoveAllItemsFromCartCommandValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();
    }
}
