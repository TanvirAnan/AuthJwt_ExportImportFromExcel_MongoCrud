using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuildingBlocks.CQRS;
using BuildingBlocks.Exceptions;
using Domain.Entites;
using Domain.Interfaces;
using Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Application.Commands
{
    public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, CreateUserResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<CreateUserCommandHandler> _logger;

        public CreateUserCommandHandler(IUserRepository userRepository, ILogger<CreateUserCommandHandler> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<CreateUserResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            if (await _userRepository.ExistsByUserNameAsync(request.UserName))
            {
                throw new BadRequestException($"Username '{request.UserName}' already exists.");
            }

            var hashed = HashPassword(request.Password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                UserName = request.UserName.Trim(),
                Email = new Email(request.Email),
                Password = hashed
            };

            await _userRepository.AddAsync(user, cancellationToken);
            await _userRepository.SaveChangesAsync();
            await _userRepository.SetCacheAsync(user);

            _logger.LogInformation("User created with id {UserId}", user.Id);

            return new CreateUserResult(user);
        }

        private static string HashPassword(string password)
        {
            // Simple SHA256 hash (NOTE: Not recommended for production; use a slow salted hash like PBKDF2/Argon2)
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes); // store as hex
        }
    }
}
