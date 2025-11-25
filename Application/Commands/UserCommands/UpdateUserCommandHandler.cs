using BuildingBlocks.CQRS;
using BuildingBlocks.Exceptions;
using Domain.Interfaces.IUser;
using Domain.ValueObjects.UserValueObject;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Application.Commands.UserCommands;

public class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, UpdateUserResult>
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UpdateUserCommandHandler> _logger;

    public UpdateUserCommandHandler(IUserRepository userRepository, ILogger<UpdateUserCommandHandler> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<UpdateUserResult> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var existing = await _userRepository.GetAsync(request.UserName, HashPassword(request.Password));
        if (existing is null)
        {
            throw new NotFoundException("User", request.UserName);
        }

        existing.FirstName = request.FirstName.Trim();
        existing.LastName = request.LastName.Trim();
        existing.Email = new Email(request.Email);

        _userRepository.Update(existing);
        await _userRepository.SaveChangesAsync();
        await _userRepository.SetCacheAsync(existing);

        _logger.LogInformation("User {UserId} updated", existing.Id);

        return new UpdateUserResult(existing.Id);
    }

    private static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
